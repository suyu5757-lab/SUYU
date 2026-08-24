using System.Globalization;
using System.Text.Json;

namespace CodexProviderSwitcher;

public sealed class UsageSyncService
{
    public const string UsageEndpoint = "https://opencode.ai/zen/go/v1/usage";
    public static readonly string[] CreditsEndpoints =
    {
        "https://opencode.ai/v1/credits",
        "https://opencode.ai/zen/go/v1/credits"
    };
    public static readonly string[] ReportEndpoints =
    {
        "https://opencode.ai/v1/report",
        "https://opencode.ai/zen/go/v1/report"
    };

    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan CircuitDuration = TimeSpan.FromSeconds(60);
    private readonly ConfigService _config;
    private readonly DiagnosticService _diagnostics;
    private readonly OpenCodeUsageClient _client;
    private readonly PricingService _pricing;
    private readonly UsageDb _db;
    private readonly SemaphoreSlim _syncGate = new(1, 1);
    private readonly object _circuitGate = new();
    private int _consecutiveFailures;
    private DateTimeOffset? _circuitOpenUntil;
    private int _backgroundRefreshRunning;

    public UsageSyncService(ConfigService config, DiagnosticService diagnostics, UsageDb? database = null, OpenCodeUsageClient? client = null, PricingService? pricing = null)
    {
        _config = config;
        _diagnostics = diagnostics;
        _client = client ?? new OpenCodeUsageClient();
        _db = database ?? new UsageDb(diagnostics.DataDirectory, diagnostics);
        _db.EnsureCreated();
        _pricing = pricing ?? new PricingService();
        if (_pricing.Entries.Count > 0) _db.UpsertPricing(_pricing.Entries);
    }

    public UsageDb Database => _db;

    public async Task<UsageSnapshotV2> GetSnapshotAsync(CancellationToken cancellationToken = default, bool forceRefresh = false)
    {
        var config = _config.Load();
        if (!config.ActiveProvider.Equals("opencode_go", StringComparison.OrdinalIgnoreCase)) return StateSnapshot("inactive", "当前 Provider 不是 OpenCode Go。", "用量面板只在 opencode_go 激活时工作。", "config.toml", "inactive");

        var provider = config.Providers.FirstOrDefault(p => p.Id.Equals("opencode_go", StringComparison.OrdinalIgnoreCase));
        var environmentKey = provider?.EnvironmentKey ?? "OPENCODE_GO_API_KEY";
        if (string.IsNullOrWhiteSpace(ConfigService.GetEnvironmentValue(environmentKey)))
        {
            return StateSnapshot("auth_required", "缺少 OpenCode Go API Key。", $"请设置 {environmentKey} 用户环境变量。", "environment", "auth_required");
        }

        var cached = _db.GetLatestSnapshot(successfulOnly: true);
        if (!forceRefresh && cached is not null && DateTimeOffset.UtcNow - cached.UpdatedAt.ToUniversalTime() <= CacheTtl) return cached;
        if (!forceRefresh && cached is not null)
        {
            StartBackgroundRefresh(cancellationToken);
            return CreateStale(cached, "正在后台刷新 OpenCode 用量。", "缓存已超过 5 分钟，当前显示上次成功数据。", Array.Empty<DiagnosticEntry>());
        }

        return await SyncAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<UsageSnapshotV2> SyncAsync(CancellationToken cancellationToken = default)
    {
        await _syncGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var config = _config.Load();
            if (!config.ActiveProvider.Equals("opencode_go", StringComparison.OrdinalIgnoreCase)) return StateSnapshot("inactive", "当前 Provider 不是 OpenCode Go。", "用量面板只在 opencode_go 激活时工作。", "config.toml", "inactive");

            var provider = config.Providers.FirstOrDefault(p => p.Id.Equals("opencode_go", StringComparison.OrdinalIgnoreCase));
            var environmentKey = provider?.EnvironmentKey ?? "OPENCODE_GO_API_KEY";
            var key = ConfigService.GetEnvironmentValue(environmentKey);
            if (string.IsNullOrWhiteSpace(key)) return StateSnapshot("auth_required", "缺少 OpenCode Go API Key。", $"请设置 {environmentKey} 用户环境变量。", "environment", "auth_required");

            var cached = _db.GetLatestSnapshot(successfulOnly: true);
            if (IsCircuitOpen())
            {
                var diagnostic = new DiagnosticEntry
                {
                    Source = UsageEndpoint,
                    HttpStatus = 0,
                    ErrorCode = "CB-004",
                    Message = "Circuit open; requests are paused for 60 seconds.",
                    FetchedAt = DateTimeOffset.Now
                };
                _diagnostics.Warning("[CB-004] circuit open; returning stale usage.");
                var circuitSnapshot = cached is not null
                    ? CreateStale(cached, "OpenCode 请求暂时熔断。", "连续请求失败，60 秒内不再发起请求。", new[] { diagnostic })
                    : StateSnapshot("network_error", "OpenCode 请求暂时熔断。", "连续请求失败，60 秒内不再发起请求。", UsageEndpoint, "CB-004", diagnostic);
                TrySave(circuitSnapshot);
                return circuitSnapshot;
            }

            var diagnostics = new List<DiagnosticEntry>();
            var usageResponse = await _client.GetJsonWithRetryAsync(UsageEndpoint, key, 1, cancellationToken).ConfigureAwait(false);
            diagnostics.Add(ToDiagnostic(usageResponse));
            var quotaSet = new UsageQuotaSet();
            var quotaReady = false;
            var usageState = usageResponse.ErrorCode;
            if (usageResponse.IsSuccess)
            {
                var container = OpenCodeUsageClient.FindQuotaContainer(usageResponse.Data!.Value);
                if (container.HasValue)
                {
                    quotaSet = new UsageQuotaSet
                    {
                        Rolling = OpenCodeUsageClient.ParseQuota(container.Value, "5-hour", "rolling", "five_hour", "fiveHour", "5_hour"),
                        Weekly = OpenCodeUsageClient.ParseQuota(container.Value, "Weekly", "weekly", "week", "weekly_usage"),
                        Monthly = OpenCodeUsageClient.ParseQuota(container.Value, "Monthly", "monthly", "month", "monthly_usage")
                    };
                    quotaReady = quotaSet.Rolling.Available || quotaSet.Weekly.Available || quotaSet.Monthly.Available;
                }
                if (!quotaReady)
                {
                    var schemaDiagnostic = ToDiagnostic(usageResponse, "schema_error", "用量响应中没有可用额度数据。");
                    diagnostics[0] = schemaDiagnostic;
                    usageState = "schema_error";
                }
            }
            RecordPrimaryResult(usageResponse);

            decimal? balance = null;
            foreach (var endpoint in CreditsEndpoints)
            {
                var credits = await _client.GetJsonWithRetryAsync(endpoint, key, 1, cancellationToken).ConfigureAwait(false);
                diagnostics.Add(ToDiagnostic(credits));
                if (!credits.IsSuccess) continue;
                balance = FindDecimal(credits.Data!.Value, "balance", "credit_balance", "available_balance");
                break;
            }

            var reportRows = new List<ReportRow>();
            OpenCodeCallResult? reportResponse = null;
            var today = DateTimeOffset.Now;
            var startDate = new DateTime(today.Year, today.Month, 1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var endDate = today.Date.AddDays(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            foreach (var endpoint in ReportEndpoints)
            {
                var reportUri = $"{endpoint}?start_date={startDate}&end_date={endDate}&group_by=model";
                reportResponse = await _client.GetJsonWithRetryAsync(reportUri, key, 1, cancellationToken).ConfigureAwait(false);
                diagnostics.Add(ToDiagnostic(reportResponse));
                if (!reportResponse.IsSuccess) continue;
                reportRows = ParseReportRows(reportResponse.Data!.Value).ToList();
                break;
            }

            var summary = SummarizeReport(reportRows, today, _pricing, _diagnostics);
            if (reportResponse?.IsSuccess == true)
            {
                foreach (var row in summary.Rows)
                {
                    _db.UpsertDailyRollup(row.Day, "opencode_go", row.ModelId, row.InputTokens, row.OutputTokens, row.ReasoningTokens, row.CacheTokens, row.CostUsd, row.RequestCount);
                }
            }

            var state = quotaReady ? "ready" : MapErrorState(usageState);
            var message = state == "ready" ? "Live Go quota data." : diagnostics.LastOrDefault(d => d.ErrorCode is not null)?.Message ?? "OpenCode 用量暂不可用。";
            var detail = state == "ready"
                ? (diagnostics.Any(d => d.ErrorCode is not null && d.Source != UsageEndpoint) ? "Quota is live. Some account details are unavailable." : "Rolling, weekly, and monthly limits are live.")
                : StateDetail(state, environmentKey);
            var snapshot = new UsageSnapshotV2
            {
                State = state,
                Quotas = quotaSet,
                Balance = balance,
                TotalCost = reportResponse?.IsSuccess == true ? summary.TotalCost : null,
                Tokens = reportResponse?.IsSuccess == true ? new UsageTokenSnapshot
                {
                    Input = summary.InputTokens,
                    Output = summary.OutputTokens,
                    Reasoning = summary.ReasoningTokens,
                    Cache = summary.CacheTokens,
                    Total = summary.HasRows ? summary.InputTokens + summary.OutputTokens + summary.ReasoningTokens : null
                } : new UsageTokenSnapshot(),
                Diagnostics = diagnostics,
                RetrievedAt = DateTimeOffset.Now,
                UpdatedAt = state == "ready" ? DateTimeOffset.Now : cached?.UpdatedAt ?? DateTimeOffset.Now,
                IsStale = false,
                Message = message,
                Detail = detail
            };

            if (state == "ready")
            {
                _db.SetSyncMeta("last_sync_at", snapshot.UpdatedAt.ToString("O", CultureInfo.InvariantCulture));
                _db.SetSyncMeta("last_error", diagnostics.FirstOrDefault(d => d.ErrorCode is not null)?.ErrorCode);
                _db.SaveSnapshot(snapshot, UsageSnapshotJson.Serialize(snapshot));
                _diagnostics.Info($"[USG-003] sync ok; state={snapshot.State}; latency_ms={diagnostics.FirstOrDefault()?.LatencyMs ?? 0}");
                return snapshot;
            }

            _db.SetSyncMeta("last_error", diagnostics.LastOrDefault(d => d.ErrorCode is not null)?.ErrorCode ?? state);
            var finalSnapshot = cached is not null && state is not "auth_required" and not "inactive"
                ? CreateStale(cached, message, detail, diagnostics)
                : snapshot;
            TrySave(finalSnapshot);
            return finalSnapshot;
        }
        finally
        {
            _syncGate.Release();
        }
    }

    private void StartBackgroundRefresh(CancellationToken parentToken)
    {
        if (Interlocked.Exchange(ref _backgroundRefreshRunning, 1) != 0) return;
        _ = Task.Run(async () =>
        {
            try { await SyncAsync(parentToken).ConfigureAwait(false); }
            catch (OperationCanceledException) when (parentToken.IsCancellationRequested) { }
            catch (Exception ex) { _diagnostics.Warning($"[USG-004] background usage refresh failed: {ex.Message}"); }
            finally { Volatile.Write(ref _backgroundRefreshRunning, 0); }
        }, CancellationToken.None);
    }

    private bool IsCircuitOpen()
    {
        lock (_circuitGate)
        {
            if (_circuitOpenUntil is null) return false;
            if (_circuitOpenUntil > DateTimeOffset.Now) return true;
            _circuitOpenUntil = null;
            _consecutiveFailures = 0;
            return false;
        }
    }

    private void RecordPrimaryResult(OpenCodeCallResult result)
    {
        lock (_circuitGate)
        {
            if (result.IsSuccess)
            {
                _consecutiveFailures = 0;
                _circuitOpenUntil = null;
                return;
            }
            if (result.ErrorCode is "auth_required" or "endpoint_unavailable" or "invalid_json" or "schema_error") return;
            _consecutiveFailures++;
            if (_consecutiveFailures >= 4)
            {
                _circuitOpenUntil = DateTimeOffset.Now.Add(CircuitDuration);
                _diagnostics.Warning("[CB-004] circuit open after four consecutive usage failures.");
            }
        }
    }

    private static DiagnosticEntry ToDiagnostic(OpenCodeCallResult result, string? errorCode = null, string? message = null) => new()
    {
        Source = result.Source,
        HttpStatus = result.HttpStatus,
        ErrorCode = errorCode ?? result.ErrorCode,
        Message = message ?? result.Message,
        LatencyMs = result.LatencyMs,
        FetchedAt = DateTimeOffset.Now
    };

    private static UsageSnapshotV2 CreateStale(UsageSnapshotV2 cached, string message, string detail, IReadOnlyList<DiagnosticEntry> diagnostics) => new()
    {
        State = "stale",
        Quotas = cached.Quotas,
        Balance = cached.Balance,
        TotalCost = cached.TotalCost,
        Tokens = cached.Tokens,
        Diagnostics = diagnostics,
        RetrievedAt = DateTimeOffset.Now,
        UpdatedAt = cached.UpdatedAt,
        IsStale = true,
        Message = message,
        Detail = $"{detail} Last successful update: {cached.UpdatedAt:yyyy-MM-dd HH:mm:ss zzz}."
    };

    private UsageSnapshotV2 StateSnapshot(string state, string message, string detail, string source, string errorCode, DiagnosticEntry? existing = null) => new()
    {
        State = state,
        Diagnostics = new[] { existing ?? new DiagnosticEntry { Source = source, ErrorCode = errorCode, Message = message, FetchedAt = DateTimeOffset.Now } },
        RetrievedAt = DateTimeOffset.Now,
        UpdatedAt = DateTimeOffset.Now,
        Message = message,
        Detail = detail
    };

    private void TrySave(UsageSnapshotV2 snapshot)
    {
        try { _db.SaveSnapshot(snapshot, UsageSnapshotJson.Serialize(snapshot)); }
        catch (Exception ex) { _diagnostics.Warning($"[USG-005] unable to persist usage snapshot: {ex.Message}"); }
    }

    private static string MapErrorState(string? code) => code switch
    {
        "auth_required" => "auth_required",
        "endpoint_unavailable" => "endpoint_unavailable",
        "invalid_json" or "schema_error" => "schema_error",
        "tls_error" => "tls_error",
        _ => "network_error"
    };

    private static string StateDetail(string state, string environmentKey) => state switch
    {
        "auth_required" => $"请设置 {environmentKey} 或重新登录 OpenCode。",
        "endpoint_unavailable" => "官方用量端点返回 404，请打开 OpenCode 控制台。",
        "schema_error" => "响应格式无法识别，请打开 OpenCode 控制台核对用量。",
        "tls_error" => "请检查 Windows 证书、系统时间、代理或 VPN；不会绕过 TLS 校验。",
        _ => "请检查网络、代理和 TLS 设置，然后重试。"
    };

    private static decimal? FindDecimal(JsonElement root, params string[] names)
    {
        foreach (var value in FindProperties(root, names, 0))
        {
            if (value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var number)) return number;
            if (value.ValueKind == JsonValueKind.String && decimal.TryParse(value.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out number)) return number;
        }
        return null;
    }

    private static IEnumerable<JsonElement> FindProperties(JsonElement value, string[] names, int depth)
    {
        if (depth > 5) yield break;
        var direct = OpenCodeUsageClient.GetProperty(value, names);
        if (direct.HasValue) yield return direct.Value;
        if (value.ValueKind != JsonValueKind.Object) yield break;
        foreach (var property in value.EnumerateObject())
        {
            if (property.Value.ValueKind == JsonValueKind.Object)
            {
                foreach (var nested in FindProperties(property.Value, names, depth + 1)) yield return nested;
            }
        }
    }

    private static IEnumerable<ReportRow> ParseReportRows(JsonElement root)
    {
        foreach (var row in WalkReportRows(root, string.Empty, null, 0)) yield return row;
    }

    private static IEnumerable<ReportRow> WalkReportRows(JsonElement value, string fallbackModel, string? fallbackDay, int depth)
    {
        if (depth > 8) yield break;
        if (value.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in value.EnumerateArray())
            {
                foreach (var row in WalkReportRows(item, fallbackModel, fallbackDay, depth + 1)) yield return row;
            }
            yield break;
        }
        if (value.ValueKind != JsonValueKind.Object) yield break;

        var model = GetString(value, "model", "model_id", "modelId", "pricing_model", "pricingModel") ?? fallbackModel;
        var day = GetString(value, "day", "date", "usage_date", "usageDate") ?? fallbackDay;
        var usage = OpenCodeUsageClient.GetProperty(value, "usage", "tokens", "metrics");
        var tokenSource = usage is { ValueKind: JsonValueKind.Object } ? usage.Value : value;
        if (HasTokenFields(tokenSource))
        {
            yield return new ReportRow
            {
                ModelId = string.IsNullOrWhiteSpace(model) ? "unknown" : model,
                Day = day,
                InputTokens = GetLong(tokenSource, "input_tokens", "inputTokens", "prompt_tokens", "promptTokens", "input") ?? 0,
                OutputTokens = GetLong(tokenSource, "output_tokens", "outputTokens", "completion_tokens", "completionTokens", "output") ?? 0,
                ReasoningTokens = GetLong(tokenSource, "reasoning_tokens", "reasoningTokens", "reasoning") ?? 0,
                CacheTokens = GetLong(tokenSource, "cache_tokens", "cacheTokens", "cached_input_tokens", "cachedInputTokens", "cache_read_tokens", "cacheReadTokens", "cache_creation_input_tokens", "cacheCreationInputTokens", "cache") ?? 0,
                RequestCount = GetLong(value, "request_count", "requestCount", "requests", "count") ?? 1
            };
            yield break;
        }

        foreach (var property in value.EnumerateObject())
        {
            if (property.Value.ValueKind is JsonValueKind.Object or JsonValueKind.Array)
            {
                var childModel = string.IsNullOrWhiteSpace(model) ? property.Name : model;
                foreach (var row in WalkReportRows(property.Value, childModel, day, depth + 1)) yield return row;
            }
        }
    }

    private static bool HasTokenFields(JsonElement value) => OpenCodeUsageClient.GetProperty(value,
        "input_tokens", "inputTokens", "prompt_tokens", "promptTokens", "output_tokens", "outputTokens", "completion_tokens", "completionTokens", "reasoning_tokens", "reasoningTokens", "cache_tokens", "cacheTokens", "cached_input_tokens", "cachedInputTokens", "cache_read_tokens", "cacheReadTokens").HasValue;

    private static ReportSummary SummarizeReport(IEnumerable<ReportRow> rows, DateTimeOffset now, PricingService pricingService, DiagnosticService diagnostics)
    {
        var summary = new ReportSummary();
        foreach (var row in rows)
        {
            var day = NormalizeDay(row.Day, now);
            var pricing = pricingService.Find(row.ModelId);
            var cost = 0M;
            if (pricing is null)
            {
                diagnostics.Warning($"[USG-002] 模型定价未找到，成本将记录为 0: {row.ModelId}");
            }
            else cost = pricing.Calculate(row.InputTokens, row.OutputTokens, row.ReasoningTokens, row.CacheTokens);
            summary.Add(day, row, cost);
        }
        return summary;
    }

    private static string NormalizeDay(string? value, DateTimeOffset now)
    {
        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var parsed)) return parsed.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    private static string? GetString(JsonElement value, params string[] names)
    {
        var property = OpenCodeUsageClient.GetProperty(value, names);
        return property?.ValueKind == JsonValueKind.String ? property.Value.GetString() : null;
    }

    private static long? GetLong(JsonElement value, params string[] names)
    {
        var property = OpenCodeUsageClient.GetProperty(value, names);
        if (!property.HasValue) return null;
        if (property.Value.ValueKind == JsonValueKind.Number && property.Value.TryGetInt64(out var integer)) return Math.Max(0, integer);
        if (property.Value.ValueKind == JsonValueKind.String && long.TryParse(property.Value.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out integer)) return Math.Max(0, integer);
        return null;
    }

    private sealed class ReportRow
    {
        public string ModelId { get; init; } = "unknown";
        public string? Day { get; init; }
        public long InputTokens { get; init; }
        public long OutputTokens { get; init; }
        public long ReasoningTokens { get; init; }
        public long CacheTokens { get; init; }
        public long RequestCount { get; init; }
    }

    private sealed class ReportSummary
    {
        private readonly Dictionary<(string Day, string ModelId), RollupRow> _rows = new();
        public IReadOnlyCollection<RollupRow> Rows => _rows.Values;
        public bool HasRows => _rows.Count > 0;
        public long InputTokens => _rows.Values.Sum(row => row.InputTokens);
        public long OutputTokens => _rows.Values.Sum(row => row.OutputTokens);
        public long ReasoningTokens => _rows.Values.Sum(row => row.ReasoningTokens);
        public long CacheTokens => _rows.Values.Sum(row => row.CacheTokens);
        public decimal TotalCost => _rows.Values.Sum(row => row.CostUsd);

        public void Add(string day, ReportRow row, decimal cost)
        {
            var key = (day, row.ModelId);
            if (!_rows.TryGetValue(key, out var existing)) existing = new RollupRow { Day = day, ModelId = row.ModelId };
            _rows[key] = existing with
            {
                InputTokens = existing.InputTokens + row.InputTokens,
                OutputTokens = existing.OutputTokens + row.OutputTokens,
                ReasoningTokens = existing.ReasoningTokens + row.ReasoningTokens,
                CacheTokens = existing.CacheTokens + row.CacheTokens,
                CostUsd = existing.CostUsd + cost,
                RequestCount = existing.RequestCount + row.RequestCount
            };
        }
    }

    private sealed record RollupRow
    {
        public string Day { get; init; } = string.Empty;
        public string ModelId { get; init; } = string.Empty;
        public long InputTokens { get; init; }
        public long OutputTokens { get; init; }
        public long ReasoningTokens { get; init; }
        public long CacheTokens { get; init; }
        public decimal CostUsd { get; init; }
        public long RequestCount { get; init; }
    }
}
