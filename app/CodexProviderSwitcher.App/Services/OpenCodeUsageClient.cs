using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace CodexProviderSwitcher;

public sealed class OpenCodeCallResult
{
    public string Source { get; init; } = string.Empty;
    public int HttpStatus { get; init; }
    public int LatencyMs { get; init; }
    public JsonElement? Data { get; init; }
    public string? ErrorCode { get; init; }
    public string Message { get; init; } = string.Empty;
    public bool IsSuccess => ErrorCode is null && Data.HasValue;
}

public sealed class OpenCodeUsageClient
{
    private readonly HttpClient _http;

    public OpenCodeUsageClient(HttpClient? http = null)
    {
        _http = http ?? new HttpClient();
        if (http is null) _http.Timeout = TimeSpan.FromSeconds(8);
    }

    public async Task<HttpResponseMessage> SendAsync(string uri, string key, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
        return await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
    }

    public async Task<OpenCodeCallResult> GetJsonAsync(string uri, string key, CancellationToken cancellationToken = default)
    {
        var started = Stopwatch.GetTimestamp();
        try
        {
            using var response = await SendAsync(uri, key, cancellationToken).ConfigureAwait(false);
            var latency = ElapsedMilliseconds(started);
            var status = (int)response.StatusCode;
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                return Failure(uri, status, latency, "auth_required", "OpenCode rejected the current credentials.");
            }
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return Failure(uri, status, latency, "endpoint_unavailable", "The OpenCode endpoint returned 404.");
            }
            if (!response.IsSuccessStatusCode)
            {
                return Failure(uri, status, latency, $"http_{status}", $"OpenCode returned HTTP {status}.");
            }

            try
            {
                using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false), cancellationToken: cancellationToken).ConfigureAwait(false);
                return new OpenCodeCallResult
                {
                    Source = uri,
                    HttpStatus = status,
                    LatencyMs = latency,
                    Data = document.RootElement.Clone(),
                    Message = "Request completed."
                };
            }
            catch (JsonException)
            {
                return Failure(uri, status, latency, "invalid_json", "OpenCode returned invalid JSON.");
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (TaskCanceledException)
        {
            return Failure(uri, 0, ElapsedMilliseconds(started), "timeout", "OpenCode request timed out.");
        }
        catch (HttpRequestException ex)
        {
            var tls = ex.Message.Contains("ssl", StringComparison.OrdinalIgnoreCase)
                || ex.Message.Contains("tls", StringComparison.OrdinalIgnoreCase)
                || ex.Message.Contains("certificate", StringComparison.OrdinalIgnoreCase)
                || ex.Message.Contains("secure channel", StringComparison.OrdinalIgnoreCase);
            return Failure(uri, 0, ElapsedMilliseconds(started), tls ? "tls_error" : "network_error", tls
                ? "TLS connection to OpenCode could not be established."
                : "OpenCode usage request failed.");
        }
    }

    public async Task<OpenCodeCallResult> GetJsonWithRetryAsync(string uri, string key, int retryCount = 1, CancellationToken cancellationToken = default)
    {
        OpenCodeCallResult? result = null;
        for (var attempt = 0; attempt <= retryCount; attempt++)
        {
            result = await GetJsonAsync(uri, key, cancellationToken).ConfigureAwait(false);
            if (result.IsSuccess || result.ErrorCode is "auth_required" or "endpoint_unavailable" or "invalid_json") return result;
            if (attempt < retryCount) await Task.Delay(250, cancellationToken).ConfigureAwait(false);
        }
        return result!;
    }

    public static JsonElement? FindQuotaContainer(JsonElement root)
    {
        foreach (var candidate in EnumerateCandidates(root))
        {
            if (HasAny(candidate, "rolling", "five_hour", "fiveHour", "weekly", "monthly")) return candidate;
            foreach (var wrapper in new[] { "usage", "quotas", "periods", "limits", "data" })
            {
                var nested = GetProperty(candidate, wrapper);
                if (nested.HasValue && nested.Value.ValueKind == JsonValueKind.Object && HasAny(nested.Value, "rolling", "five_hour", "fiveHour", "weekly", "monthly")) return nested.Value;
            }
        }
        return null;
    }

    public static IEnumerable<JsonElement> EnumerateCandidates(JsonElement root)
    {
        foreach (var candidate in EnumerateCandidates(root, 0)) yield return candidate;
    }

    public static QuotaStatus ParseQuota(JsonElement container, string label, params string[] aliases)
    {
        var raw = aliases.Select(alias => GetProperty(container, alias)).FirstOrDefault(value => value.HasValue);
        if (!raw.HasValue) return new QuotaStatus { Name = label };
        var percent = GetPercent(raw.Value);
        return new QuotaStatus { Name = label, Available = percent.HasValue, UsagePercent = percent, ResetAt = GetReset(raw.Value) };
    }

    public static double? GetPercent(JsonElement value)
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

    public static DateTimeOffset? GetReset(JsonElement value)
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
            if (reset.Value.ValueKind == JsonValueKind.Number && reset.Value.TryGetInt64(out var unix)) return DateTimeOffset.FromUnixTimeSeconds(unix > 100000000000 ? unix / 1000 : unix).ToLocalTime();
            if (reset.Value.ValueKind == JsonValueKind.String && DateTimeOffset.TryParse(reset.Value.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed)) return parsed.ToLocalTime();
        }
        return null;
    }

    public static JsonElement? GetProperty(JsonElement value, params string[] names)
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

    private static IEnumerable<JsonElement> EnumerateCandidates(JsonElement value, int depth)
    {
        if (depth > 6) yield break;
        yield return value;
        if (value.ValueKind != JsonValueKind.Object) yield break;
        foreach (var name in new[] { "data", "result", "usage", "quotas", "limits", "periods" })
        {
            var child = GetProperty(value, name);
            if (!child.HasValue || child.Value.ValueKind != JsonValueKind.Object) continue;
            foreach (var nested in EnumerateCandidates(child.Value, depth + 1)) yield return nested;
        }
    }

    private static double? GetNumber(JsonElement value, params string[] names)
    {
        var property = GetProperty(value, names);
        if (!property.HasValue) return null;
        if (property.Value.ValueKind == JsonValueKind.Number && property.Value.TryGetDouble(out var number)) return number;
        if (property.Value.ValueKind == JsonValueKind.String && double.TryParse(property.Value.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out number)) return number;
        return null;
    }

    private static bool HasAny(JsonElement value, params string[] names) => names.Any(name => GetProperty(value, name).HasValue);

    private static double Clamp(double value) => Math.Max(0, Math.Min(100, value));

    private static OpenCodeCallResult Failure(string uri, int status, int latency, string code, string message) => new()
    {
        Source = uri,
        HttpStatus = status,
        LatencyMs = latency,
        ErrorCode = code,
        Message = message
    };

    private static int ElapsedMilliseconds(long started) => (int)Math.Min(int.MaxValue, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
}
