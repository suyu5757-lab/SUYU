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

public sealed class OperationResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public string Detail { get; init; } = string.Empty;

    public static OperationResult Ok(string message, string detail = "") => new() { Success = true, Message = message, Detail = detail };
    public static OperationResult Fail(string message, string detail = "") => new() { Success = false, Message = message, Detail = detail };
}
