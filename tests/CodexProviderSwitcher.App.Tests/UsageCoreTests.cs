using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Xunit;

namespace CodexProviderSwitcher.Tests;

public sealed class UsageCoreTests
{
    [Fact]
    public void GetPercentAcceptsNestedAliases()
    {
        using var document = JsonDocument.Parse("{\"quota\":{\"used\":25,\"limit\":100}}");
        var percent = CodexProviderSwitcher.OpenCodeUsageClient.GetPercent(document.RootElement);
        Assert.Equal(25, percent);
    }

    [Fact]
    public void FindQuotaContainerFindsNestedPeriods()
    {
        using var document = JsonDocument.Parse("{\"data\":{\"periods\":{\"weekly\":{\"percent\":42}}}}");
        var container = CodexProviderSwitcher.OpenCodeUsageClient.FindQuotaContainer(document.RootElement);
        Assert.True(container.HasValue);
        Assert.Equal(42, CodexProviderSwitcher.OpenCodeUsageClient.ParseQuota(container!.Value, "Weekly", "weekly").UsagePercent);
    }

    [Fact]
    public void UpsertDailyRollupIsIdempotent()
    {
        var directory = Path.Combine(Path.GetTempPath(), "CodexProviderSwitcher-tests-" + Guid.NewGuid().ToString("N"));
        var diagnostics = new CodexProviderSwitcher.DiagnosticService();
        var db = new CodexProviderSwitcher.UsageDb(directory, diagnostics);
        db.EnsureCreated();
        db.UpsertDailyRollup("2026-08-24", "opencode_go", "gpt-5.6-luna", 10, 20, 3, 4, 1.25M, 2);
        db.UpsertDailyRollup("2026-08-24", "opencode_go", "gpt-5.6-luna", 11, 21, 4, 5, 1.5M, 3);

        using var connection = new SqliteConnection($"Data Source={db.DatabasePath}");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*), input_tokens, request_count FROM usage_daily_rollups WHERE day='2026-08-24' AND provider_id='opencode_go' AND model_id='gpt-5.6-luna';";
        using var reader = command.ExecuteReader();
        Assert.True(reader.Read());
        Assert.Equal(1, reader.GetInt32(0));
        Assert.Equal(11, reader.GetInt64(1));
        Assert.Equal(3, reader.GetInt64(2));
    }

    [Fact]
    public async Task FourRetryableSyncFailuresOpenCircuit()
    {
        var root = Path.Combine(Path.GetTempPath(), "CodexProviderSwitcher-circuit-" + Guid.NewGuid().ToString("N"));
        var codexHome = Path.Combine(root, "codex");
        Directory.CreateDirectory(codexHome);
        File.WriteAllText(Path.Combine(codexHome, "config.toml"), "model_provider = \"opencode_go\"\n[model_providers.opencode_go]\nenv_key = \"CODEX_TEST_MISSING_KEY\"\n", Encoding.UTF8);
        var previousHome = Environment.GetEnvironmentVariable("CODEX_HOME", EnvironmentVariableTarget.Process);
        var previousKey = Environment.GetEnvironmentVariable("CODEX_TEST_MISSING_KEY", EnvironmentVariableTarget.Process);
        Environment.SetEnvironmentVariable("CODEX_HOME", codexHome, EnvironmentVariableTarget.Process);
        Environment.SetEnvironmentVariable("CODEX_TEST_MISSING_KEY", "test-key", EnvironmentVariableTarget.Process);
        try
        {
            var diagnostics = new CodexProviderSwitcher.DiagnosticService();
            var config = new CodexProviderSwitcher.ConfigService(diagnostics);
            var db = new CodexProviderSwitcher.UsageDb(Path.Combine(root, "data"), diagnostics);
            var calls = 0;
            using var http = new HttpClient(new FailingHandler(() => calls++));
            var service = new CodexProviderSwitcher.UsageSyncService(config, diagnostics, db, new CodexProviderSwitcher.OpenCodeUsageClient(http), new CodexProviderSwitcher.PricingService());
            for (var i = 0; i < 4; i++) await service.SyncAsync();
            var beforeCircuit = calls;
            var snapshot = await service.SyncAsync();
            Assert.Equal("network_error", snapshot.State);
            Assert.Contains(snapshot.Diagnostics, item => item.ErrorCode == "CB-004");
            Assert.Equal(beforeCircuit, calls);
        }
        finally
        {
            Environment.SetEnvironmentVariable("CODEX_HOME", previousHome, EnvironmentVariableTarget.Process);
            Environment.SetEnvironmentVariable("CODEX_TEST_MISSING_KEY", previousKey, EnvironmentVariableTarget.Process);
        }
    }

    private sealed class FailingHandler : HttpMessageHandler
    {
        private readonly Action _onCall;
        public FailingHandler(Action onCall) => _onCall = onCall;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            _onCall();
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError) { RequestMessage = request });
        }
    }
}
