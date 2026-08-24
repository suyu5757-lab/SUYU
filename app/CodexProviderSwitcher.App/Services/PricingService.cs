using System.Text.Json;

namespace CodexProviderSwitcher;

public sealed class PricingEntry
{
    public string ModelId { get; init; } = string.Empty;
    public decimal InputPerMtok { get; init; }
    public decimal OutputPerMtok { get; init; }
    public decimal ReasoningPerMtok { get; init; }
    public decimal CachedPerMtok { get; init; }
    public string Source { get; init; } = "builtin";
    public string UpdatedAt { get; init; } = DateTimeOffset.UtcNow.ToString("O");

    public decimal Calculate(long inputTokens, long outputTokens, long reasoningTokens, long cacheTokens) =>
        inputTokens * InputPerMtok / 1_000_000M
        + outputTokens * OutputPerMtok / 1_000_000M
        + reasoningTokens * ReasoningPerMtok / 1_000_000M
        + cacheTokens * CachedPerMtok / 1_000_000M;
}

public sealed class PricingService
{
    private readonly Dictionary<string, PricingEntry> _entries = new(StringComparer.OrdinalIgnoreCase);

    public PricingService(string? resourcePath = null)
    {
        var path = resourcePath ?? Path.Combine(AppContext.BaseDirectory, "Resources", "model-pricing.json");
        if (!File.Exists(path)) return;

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            var models = document.RootElement.ValueKind == JsonValueKind.Array
                ? document.RootElement
                : GetProperty(document.RootElement, "models", "data") ?? default;
            if (models.ValueKind != JsonValueKind.Array) return;

            foreach (var model in models.EnumerateArray())
            {
                var modelId = GetString(model, "model_id", "modelId", "id");
                if (string.IsNullOrWhiteSpace(modelId)) continue;
                _entries[modelId] = new PricingEntry
                {
                    ModelId = modelId,
                    InputPerMtok = GetDecimal(model, "input_per_mtok", "inputPerMtok", "input_cost_per_million"),
                    OutputPerMtok = GetDecimal(model, "output_per_mtok", "outputPerMtok", "output_cost_per_million"),
                    ReasoningPerMtok = GetDecimal(model, "reasoning_per_mtok", "reasoningPerMtok"),
                    CachedPerMtok = GetDecimal(model, "cached_per_mtok", "cachedPerMtok", "cache_read_cost_per_million"),
                    Source = GetString(model, "source") ?? "builtin",
                    UpdatedAt = GetString(model, "updated_at", "updatedAt") ?? DateTimeOffset.UtcNow.ToString("O")
                };
            }
        }
        catch
        {
            // A missing/corrupt optional pricing file is handled as pricing misses.
        }
    }

    public IReadOnlyCollection<PricingEntry> Entries => _entries.Values;

    public PricingEntry? Find(string modelId) =>
        _entries.TryGetValue(modelId ?? string.Empty, out var entry) ? entry : null;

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

    private static string? GetString(JsonElement value, params string[] names)
    {
        var property = GetProperty(value, names);
        return property?.ValueKind == JsonValueKind.String ? property.Value.GetString() : null;
    }

    private static decimal GetDecimal(JsonElement value, params string[] names)
    {
        var property = GetProperty(value, names);
        if (!property.HasValue) return 0;
        if (property.Value.ValueKind == JsonValueKind.Number && property.Value.TryGetDecimal(out var number)) return number;
        if (property.Value.ValueKind == JsonValueKind.String && decimal.TryParse(property.Value.GetString(), out number)) return number;
        return 0;
    }
}
