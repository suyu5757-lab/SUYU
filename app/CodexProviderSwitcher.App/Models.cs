using System.Text.Json;
using System.Text.Json.Serialization;

namespace CodexProviderSwitcher;

public sealed class ProviderDefinition
{
    public string Id { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string ProviderType { get; init; } = "responses";
    public string BaseUrl { get; init; } = string.Empty;
    public string WireApi { get; init; } = "responses";
    public string? EnvironmentKey { get; init; }
    public string? EnvironmentInstructions { get; init; }
    public bool BuiltIn { get; init; }
}

public sealed class ProviderProfile
{
    public ProviderDefinition Definition { get; init; } = new();
    public string PrimaryModel { get; set; } = string.Empty;
    public string Id => Definition.Id;
    public string DisplayName => Definition.DisplayName;
}

public sealed class CodexConfigSnapshot
{
    public string Path { get; init; } = string.Empty;
    public string RawText { get; init; } = string.Empty;
    public string ActiveProvider { get; init; } = "openai";
    public string ActiveModel { get; init; } = "gpt-5.6-sol";
    public string ReasoningEffort { get; init; } = "max";
    public IReadOnlyList<ProviderDefinition> Providers { get; init; } = Array.Empty<ProviderDefinition>();
}

public sealed class CredentialStatus
{
    public bool EnvironmentAvailable { get; init; }
    public bool WindowsCredentialAvailable { get; init; }
}

public sealed class QuotaStatus
{
    [JsonIgnore]
    public string Name { get; init; } = string.Empty;
    public bool Available { get; init; }
    public double? UsagePercent { get; init; }
    public DateTimeOffset? ResetAt { get; init; }
}

public sealed class UsageSnapshot
{
    public string State { get; init; } = "inactive";
    public string Message { get; init; } = string.Empty;
    public string Detail { get; init; } = string.Empty;
    public DateTimeOffset RetrievedAt { get; init; } = DateTimeOffset.Now;
    public QuotaStatus Rolling { get; init; } = new() { Name = "5-hour" };
    public QuotaStatus Weekly { get; init; } = new() { Name = "Weekly" };
    public QuotaStatus Monthly { get; init; } = new() { Name = "Monthly" };
    public decimal? Balance { get; init; }
    public decimal? TotalUsed { get; init; }
}

public sealed class UsageQuotaSet
{
    public QuotaStatus Rolling { get; init; } = new() { Name = "5-hour" };
    public QuotaStatus Weekly { get; init; } = new() { Name = "Weekly" };
    public QuotaStatus Monthly { get; init; } = new() { Name = "Monthly" };
}

public sealed class UsageTokenSnapshot
{
    public long? Input { get; init; }
    public long? Output { get; init; }
    public long? Reasoning { get; init; }
    public long? Cache { get; init; }
    public long? Total { get; init; }
}

public sealed class DiagnosticEntry
{
    public string Source { get; init; } = string.Empty;
    public int HttpStatus { get; init; }
    public string? ErrorCode { get; init; }
    public string Message { get; init; } = string.Empty;
    public int LatencyMs { get; init; }
    public DateTimeOffset FetchedAt { get; init; } = DateTimeOffset.Now;
}

public sealed class UsageSnapshotV2
{
    public string State { get; init; } = "inactive";
    public UsageQuotaSet Quotas { get; init; } = new();
    public decimal? Balance { get; init; }
    public decimal? TotalCost { get; init; }
    public UsageTokenSnapshot Tokens { get; init; } = new();
    public IReadOnlyList<DiagnosticEntry> Diagnostics { get; init; } = Array.Empty<DiagnosticEntry>();
    public DateTimeOffset RetrievedAt { get; init; } = DateTimeOffset.Now;
    public DateTimeOffset UpdatedAt { get; init; } = DateTimeOffset.Now;
    public bool IsStale { get; init; }
    public string Message { get; init; } = string.Empty;
    public string Detail { get; init; } = string.Empty;

    [JsonIgnore]
    public QuotaStatus Rolling => Quotas.Rolling;

    [JsonIgnore]
    public QuotaStatus Weekly => Quotas.Weekly;

    [JsonIgnore]
    public QuotaStatus Monthly => Quotas.Monthly;

    [JsonIgnore]
    public long? InputTokens => Tokens.Input;

    [JsonIgnore]
    public long? OutputTokens => Tokens.Output;

    [JsonIgnore]
    public long? ReasoningTokens => Tokens.Reasoning;

    [JsonIgnore]
    public long? CacheTokens => Tokens.Cache;

    [JsonIgnore]
    public long? TotalTokens => Tokens.Total;
}

public static class UsageSnapshotJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    public static string Serialize(UsageSnapshotV2 snapshot) => JsonSerializer.Serialize(snapshot, Options);

    public static UsageSnapshotV2? Deserialize(string json) => JsonSerializer.Deserialize<UsageSnapshotV2>(json, Options);
}

public sealed class OperationResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public string Detail { get; init; } = string.Empty;

    public static OperationResult Ok(string message, string detail = "") => new() { Success = true, Message = message, Detail = detail };
    public static OperationResult Fail(string message, string detail = "") => new() { Success = false, Message = message, Detail = detail };
}
