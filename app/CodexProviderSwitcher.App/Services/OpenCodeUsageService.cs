using System.Text.Json;

namespace CodexProviderSwitcher;

public sealed class OpenCodeUsageService
{
    private static readonly string[] FallbackModels =
    {
        "gpt-5.6-luna", "grok-4.5", "glm-5.3", "glm-5.2", "glm-5.1", "kimi-k3", "kimi-k2.7-code",
        "kimi-k2.6", "mimo-v2.5", "mimo-v2.5-pro", "minimax-m3", "minimax-m2.7", "minimax-m2.5",
        "muse-spark-1.2-contributor", "qwen3.8-max", "qwen3.7-max", "qwen3.7-plus", "qwen3.6-plus",
        "deepseek-v4-pro", "deepseek-v4-flash", "deepseek-v4-flash-vision-exp", "hy3", "ox-alpha-free",
        "claude-sonnet-4-5", "gpt-5.6", "qwen3-coder-plus", "kimi-k2.7-code-highspeed", "gemini-3-pro-preview",
        "minimax-m2.5-lightning", "glm-5-turbo", "deepseek-v3.2", "grok-4.6", "mimo-v2-flash"
    };

    private readonly ConfigService _config;
    private readonly DiagnosticService _diagnostics;
    private readonly OpenCodeUsageClient _client;
    private readonly UsageSyncService _sync;

    public OpenCodeUsageService(ConfigService config, DiagnosticService diagnostics)
    {
        _config = config;
        _diagnostics = diagnostics;
        _client = new OpenCodeUsageClient();
        _sync = new UsageSyncService(config, diagnostics, client: _client);
    }

    public UsageSyncService SyncService => _sync;

    public async Task<IReadOnlyList<string>> GetModelsAsync(string? environmentKey = null, CancellationToken cancellationToken = default)
    {
        var models = new List<string>(FallbackModels);
        var key = ConfigService.GetEnvironmentValue(string.IsNullOrWhiteSpace(environmentKey) ? "OPENCODE_GO_API_KEY" : environmentKey);
        if (string.IsNullOrWhiteSpace(key)) return models;

        try
        {
            var result = await _client.GetJsonAsync("https://opencode.ai/zen/go/v1/models", key, cancellationToken).ConfigureAwait(false);
            if (!result.IsSuccess) return models;
            var rows = OpenCodeUsageClient.GetProperty(result.Data!.Value, "data", "models");
            if (rows?.ValueKind == JsonValueKind.Array)
            {
                foreach (var row in rows.Value.EnumerateArray())
                {
                    var id = GetString(row, "id", "model");
                    if (!string.IsNullOrWhiteSpace(id) && !models.Contains(id, StringComparer.OrdinalIgnoreCase)) models.Add(id);
                }
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception ex)
        {
            _diagnostics.Warning($"OpenCode model catalog unavailable: {ex.Message}");
        }
        return models;
    }

    public Task<UsageSnapshotV2> GetUsageSnapshotAsync(CancellationToken cancellationToken = default, bool forceRefresh = false) =>
        _sync.GetSnapshotAsync(cancellationToken, forceRefresh);

    public async Task<UsageSnapshot> GetUsageAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = await GetUsageSnapshotAsync(cancellationToken).ConfigureAwait(false);
        return new UsageSnapshot
        {
            State = snapshot.State,
            Message = snapshot.Message,
            Detail = snapshot.Detail,
            RetrievedAt = snapshot.RetrievedAt,
            Rolling = snapshot.Rolling,
            Weekly = snapshot.Weekly,
            Monthly = snapshot.Monthly,
            Balance = snapshot.Balance,
            TotalUsed = snapshot.TotalCost
        };
    }

    private static string? GetString(JsonElement value, params string[] names)
    {
        var property = OpenCodeUsageClient.GetProperty(value, names);
        return property?.ValueKind == JsonValueKind.String ? property.Value.GetString() : null;
    }
}
