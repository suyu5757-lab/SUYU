using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace CodexProviderSwitcher;

public sealed class OpenCodeUsageService
{
    // Keep the selector useful before authentication and when the catalog endpoint
    // is unavailable. The live endpoint can add newly released models at runtime.
    private static readonly string[] FallbackModels =
    {
        "gpt-5.6-luna",
        "grok-4.5",
        "glm-5.3",
        "glm-5.2",
        "glm-5.1",
        "kimi-k3",
        "kimi-k2.7-code",
        "kimi-k2.6",
        "mimo-v2.5",
        "mimo-v2.5-pro",
        "minimax-m3",
        "minimax-m2.7",
        "minimax-m2.5",
        "muse-spark-1.2-contributor",
        "qwen3.8-max",
        "qwen3.7-max",
        "qwen3.7-plus",
        "qwen3.6-plus",
        "deepseek-v4-pro",
        "deepseek-v4-flash",
        "deepseek-v4-flash-vision-exp",
        "hy3",
        "ox-alpha-free"
    };
    private readonly HttpClient _http;
    private readonly ConfigService _config;
    private readonly DiagnosticService _diagnostics;

    public OpenCodeUsageService(ConfigService config, DiagnosticService diagnostics)
    {
        _config = config;
        _diagnostics = diagnostics;
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
    }

    public async Task<IReadOnlyList<string>> GetModelsAsync(string? environmentKey = null, CancellationToken cancellationToken = default)
    {
        var models = new List<string>(FallbackModels);
        var key = ConfigService.GetEnvironmentValue(string.IsNullOrWhiteSpace(environmentKey) ? "OPENCODE_GO_API_KEY" : environmentKey);
        if (string.IsNullOrWhiteSpace(key)) return models;

        try
        {
            using var response = await SendAsync("https://opencode.ai/zen/go/v1/models", key, cancellationToken);
            if (!response.IsSuccessStatusCode) return models;
            using var document = JsonDocument.Parse(await response.Content.ReadAsStreamAsync(cancellationToken));
            var rows = GetProperty(document.RootElement, "data", "models");
            if (rows?.ValueKind == JsonValueKind.Array)
            {
                foreach (var row in rows.Value.EnumerateArray())
                {
                    var id = GetString(row, "id");
                    if (!string.IsNullOrWhiteSpace(id) && !models.Contains(id, StringComparer.OrdinalIgnoreCase)) models.Add(id);
                }
            }
        }
        catch (Exception ex)
        {
            _diagnostics.Warning($"OpenCode model catalog unavailable: {ex.Message}");
        }
        return models;
    }

    public async Task<UsageSnapshot> GetUsageAsync(CancellationToken cancellationToken = default)
    {
        var config = _config.Load();
        if (!config.ActiveProvider.Equals("opencode_go", StringComparison.OrdinalIgnoreCase))
        {
            return new UsageSnapshot { State = "inactive", Message = "当前 Provider 不是 OpenCode Go。", Detail = "用量面板只在 opencode_go 激活时工作。" };
        }

        var provider = config.Providers.FirstOrDefault(p => p.Id.Equals("opencode_go", StringComparison.OrdinalIgnoreCase));
        var envKey = provider?.EnvironmentKey ?? "OPENCODE_GO_API_KEY";
        var key = ConfigService.GetEnvironmentValue(envKey);
        if (string.IsNullOrWhiteSpace(key))
        {
            return new UsageSnapshot { State = "auth_required", Message = "缺少 OpenCode Go API Key。", Detail = $"请设置 {envKey} 用户环境变量。" };
        }

        try
        {
            using var response = await SendAsync("https://opencode.ai/zen/go/v1/usage", key, cancellationToken);
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                return new UsageSnapshot { State = "auth_required", Message = "OpenCode Go 凭据无效或已过期。" };
            }
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return new UsageSnapshot
                {
                    State = "endpoint_unavailable",
                    Message = "OpenCode 当前未提供可用的公开用量接口。",
                    Detail = "请点击“打开 OpenCode 控制台”查看 5 小时、每周和每月实际用量。"
                };
            }
            if (!response.IsSuccessStatusCode)
            {
                return new UsageSnapshot { State = "network_error", Message = $"OpenCode 返回 HTTP {(int)response.StatusCode}。" };
            }

            using var document = JsonDocument.Parse(await response.Content.ReadAsStreamAsync(cancellationToken));
            var container = FindQuotaContainer(document.RootElement);
            if (container is null)
            {
                return new UsageSnapshot { State = "schema_error", Message = "用量响应格式无法识别。" };
            }

            var rolling = ParseQuota(container.Value, "5-hour", "rolling", "five_hour", "fiveHour", "5_hour");
            var weekly = ParseQuota(container.Value, "Weekly", "weekly", "week", "weekly_usage");
            var monthly = ParseQuota(container.Value, "Monthly", "monthly", "month", "monthly_usage");
            if (!rolling.Available && !weekly.Available && !monthly.Available)
            {
                return new UsageSnapshot { State = "schema_error", Message = "用量响应中没有可用额度数据。" };
            }

            return new UsageSnapshot
            {
                State = "ready",
                Message = "用量已更新。",
                Rolling = rolling,
                Weekly = weekly,
                Monthly = monthly,
                RetrievedAt = DateTimeOffset.Now
            };
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return new UsageSnapshot { State = "cancelled", Message = "用量请求已取消。" };
        }
        catch (TaskCanceledException)
        {
            return new UsageSnapshot { State = "network_error", Message = "OpenCode 用量请求超时。" };
        }
        catch (HttpRequestException ex)
        {
            _diagnostics.Warning($"OpenCode usage request failed: {ex.Message}");
            return new UsageSnapshot { State = "network_error", Message = "无法连接 OpenCode 用量接口。", Detail = "请检查网络、代理和 TLS 设置。" };
        }
        catch (JsonException ex)
        {
            _diagnostics.Warning($"OpenCode usage JSON invalid: {ex.Message}");
            return new UsageSnapshot { State = "schema_error", Message = "OpenCode 用量响应不是有效 JSON。" };
        }
    }

    private async Task<HttpResponseMessage> SendAsync(string uri, string key, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
        return await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
    }

    private static JsonElement? FindQuotaContainer(JsonElement root)
    {
        foreach (var candidate in EnumerateCandidates(root))
        {
            if (HasAny(candidate, "rolling", "five_hour", "fiveHour", "weekly", "monthly", "usage", "quotas", "periods")) return candidate;
        }
        return null;
    }

    private static IEnumerable<JsonElement> EnumerateCandidates(JsonElement root)
    {
        yield return root;
        foreach (var name in new[] { "data", "result", "usage", "quotas", "limits", "periods" })
        {
            var value = GetProperty(root, name);
            if (value.HasValue && value.Value.ValueKind == JsonValueKind.Object)
            {
                yield return value.Value;
                foreach (var nested in EnumerateCandidates(value.Value)) yield return nested;
            }
        }
    }

    private static QuotaStatus ParseQuota(JsonElement container, string label, params string[] aliases)
    {
        var raw = aliases.Select(alias => GetProperty(container, alias)).FirstOrDefault(value => value.HasValue);
        if (!raw.HasValue) return new QuotaStatus { Name = label };
        var percent = GetPercent(raw.Value);
        return new QuotaStatus { Name = label, Available = percent.HasValue, UsagePercent = percent, ResetAt = GetReset(raw.Value) };
    }

    private static double? GetPercent(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var direct)) return Clamp(direct);
        if (value.ValueKind == JsonValueKind.String && double.TryParse(value.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out direct)) return Clamp(direct);
        if (value.ValueKind != JsonValueKind.Object) return null;

        var fraction = GetNumber(value, "ratio", "fraction", "usage_ratio", "usageRatio");
        if (fraction.HasValue) return Clamp(fraction.Value is >= 0 and <= 1 ? fraction.Value * 100 : fraction.Value);
        var percent = GetNumber(value, "percent", "percentage", "usage_percent", "usagePercent", "used_percent", "usedPercentage");
        if (percent.HasValue) return Clamp(percent.Value);
        var used = GetNumber(value, "used", "usage", "used_amount");
        var limit = GetNumber(value, "limit", "max", "quota", "total");
        if (used.HasValue && limit is > 0) return Clamp(used.Value / limit.Value * 100);
        var remaining = GetNumber(value, "remaining", "remaining_amount");
        if (remaining.HasValue && limit is > 0) return Clamp((1 - remaining.Value / limit.Value) * 100);
        foreach (var nestedName in new[] { "usage", "quota", "limit", "data" })
        {
            var nested = GetProperty(value, nestedName);
            if (nested.HasValue)
            {
                var nestedPercent = GetPercent(nested.Value);
                if (nestedPercent.HasValue) return nestedPercent;
            }
        }
        return null;
    }

    private static DateTimeOffset? GetReset(JsonElement value)
    {
        foreach (var name in new[] { "resetsAt", "resetAt", "reset_at", "resets_at", "resetTime", "reset_time", "reset" })
        {
            var reset = GetProperty(value, name);
            if (!reset.HasValue) continue;
            if (reset.Value.ValueKind == JsonValueKind.Object)
            {
                reset = GetProperty(reset.Value, "at", "time", "timestamp", "value");
                if (!reset.HasValue) continue;
            }
            if (reset.Value.ValueKind == JsonValueKind.Number && reset.Value.TryGetInt64(out var unix)) return DateTimeOffset.FromUnixTimeSeconds(unix > 100000000000 ? unix / 1000 : unix);
            if (reset.Value.ValueKind == JsonValueKind.String && DateTimeOffset.TryParse(reset.Value.GetString(), out var parsed)) return parsed.ToLocalTime();
        }
        return null;
    }

    private static double? GetNumber(JsonElement value, params string[] names)
    {
        var property = GetProperty(value, names);
        if (!property.HasValue) return null;
        if (property.Value.ValueKind == JsonValueKind.Number && property.Value.TryGetDouble(out var number)) return number;
        if (property.Value.ValueKind == JsonValueKind.String && double.TryParse(property.Value.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out number)) return number;
        return null;
    }

    private static string? GetString(JsonElement value, string name)
    {
        var property = GetProperty(value, name);
        return property?.ValueKind == JsonValueKind.String ? property.Value.GetString() : null;
    }

    private static JsonElement? GetProperty(JsonElement value, params string[] names)
    {
        if (value.ValueKind != JsonValueKind.Object) return null;
        foreach (var name in names)
        {
            if (value.TryGetProperty(name, out var exact)) return exact;
            foreach (var property in value.EnumerateObject())
            {
                if (property.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return property.Value;
            }
        }
        return null;
    }

    private static bool HasAny(JsonElement value, params string[] names) => names.Any(name => GetProperty(value, name).HasValue);

    private static double Clamp(double value) => Math.Max(0, Math.Min(100, value));
}
