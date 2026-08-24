using Microsoft.Data.Sqlite;
using System.Globalization;

namespace CodexProviderSwitcher;

public sealed class UsageDb
{
    private readonly object _gate = new();
    private readonly DiagnosticService _diagnostics;

    public string DataDirectory { get; }
    public string DatabasePath { get; }

    public UsageDb(string dataDirectory, DiagnosticService diagnostics, string? databasePath = null)
    {
        DataDirectory = dataDirectory;
        DatabasePath = databasePath ?? Path.Combine(dataDirectory, "CodexProviderSwitcher.db");
        _diagnostics = diagnostics;
        Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath) ?? dataDirectory);
    }

    public void EnsureCreated() => Migrate();

    public void Migrate()
    {
        lock (_gate)
        {
            using var connection = OpenConnection();
            Execute(connection, "BEGIN IMMEDIATE;");
            try
            {
                var version = Convert.ToInt32(Scalar(connection, "PRAGMA user_version;"), CultureInfo.InvariantCulture);
                if (version < 1)
                {
                    Execute(connection, Migrations.InitialSchema);
                    Execute(connection, $"PRAGMA user_version = {Migrations.LatestVersion};");
                }
                Execute(connection, "COMMIT;");
            }
            catch
            {
                TryRollback(connection);
                throw;
            }
        }
    }

    public void Vacuum()
    {
        lock (_gate)
        {
            using var connection = OpenConnection();
            Execute(connection, "VACUUM;");
        }
    }

    public void UpsertPricing(IEnumerable<PricingEntry> entries)
    {
        lock (_gate)
        {
            using var connection = OpenConnection();
            Execute(connection, "BEGIN IMMEDIATE;");
            try
            {
                foreach (var entry in entries)
                {
                    using var command = connection.CreateCommand();
                    command.CommandText = """
                        INSERT INTO model_pricing(model_id, input_per_mtok, output_per_mtok, reasoning_per_mtok, cached_per_mtok, source, updated_at)
                        VALUES ($model_id, $input, $output, $reasoning, $cached, $source, $updated_at)
                        ON CONFLICT(model_id) DO UPDATE SET
                          input_per_mtok = excluded.input_per_mtok,
                          output_per_mtok = excluded.output_per_mtok,
                          reasoning_per_mtok = excluded.reasoning_per_mtok,
                          cached_per_mtok = excluded.cached_per_mtok,
                          source = excluded.source,
                          updated_at = excluded.updated_at;
                        """;
                    command.Parameters.AddWithValue("$model_id", entry.ModelId);
                    command.Parameters.AddWithValue("$input", entry.InputPerMtok);
                    command.Parameters.AddWithValue("$output", entry.OutputPerMtok);
                    command.Parameters.AddWithValue("$reasoning", entry.ReasoningPerMtok);
                    command.Parameters.AddWithValue("$cached", entry.CachedPerMtok);
                    command.Parameters.AddWithValue("$source", entry.Source);
                    command.Parameters.AddWithValue("$updated_at", entry.UpdatedAt);
                    command.ExecuteNonQuery();
                }
                Execute(connection, "COMMIT;");
            }
            catch
            {
                TryRollback(connection);
                throw;
            }
        }
    }

    public void SaveSnapshot(UsageSnapshotV2 snapshot, string rawJson)
    {
        lock (_gate)
        {
            if (File.Exists(DatabasePath))
            {
                try { CreateBackup(); }
                catch (Exception ex) { _diagnostics.Warning($"[USG-006] unable to back up usage database: {ex.Message}"); }
            }
            using var connection = OpenConnection();
            Execute(connection, "BEGIN IMMEDIATE;");
            try
            {
                using var command = connection.CreateCommand();
                command.CommandText = """
                    INSERT INTO usage_snapshots(
                      fetched_at, state, rolling_pct, weekly_pct, monthly_pct,
                      rolling_reset_at, weekly_reset_at, monthly_reset_at,
                      balance, total_cost, input_tokens, output_tokens, reasoning_tokens,
                      cache_tokens, raw_json, latency_ms, error_code)
                    VALUES(
                      $fetched_at, $state, $rolling_pct, $weekly_pct, $monthly_pct,
                      $rolling_reset_at, $weekly_reset_at, $monthly_reset_at,
                      $balance, $total_cost, $input_tokens, $output_tokens, $reasoning_tokens,
                      $cache_tokens, $raw_json, $latency_ms, $error_code);
                    """;
                command.Parameters.AddWithValue("$fetched_at", snapshot.RetrievedAt.ToString("O", CultureInfo.InvariantCulture));
                command.Parameters.AddWithValue("$state", snapshot.State);
                AddNullable(command, "$rolling_pct", snapshot.Rolling.UsagePercent);
                AddNullable(command, "$weekly_pct", snapshot.Weekly.UsagePercent);
                AddNullable(command, "$monthly_pct", snapshot.Monthly.UsagePercent);
                AddNullable(command, "$rolling_reset_at", snapshot.Rolling.ResetAt?.ToString("O", CultureInfo.InvariantCulture));
                AddNullable(command, "$weekly_reset_at", snapshot.Weekly.ResetAt?.ToString("O", CultureInfo.InvariantCulture));
                AddNullable(command, "$monthly_reset_at", snapshot.Monthly.ResetAt?.ToString("O", CultureInfo.InvariantCulture));
                AddNullable(command, "$balance", snapshot.Balance);
                AddNullable(command, "$total_cost", snapshot.TotalCost);
                AddNullable(command, "$input_tokens", snapshot.InputTokens);
                AddNullable(command, "$output_tokens", snapshot.OutputTokens);
                AddNullable(command, "$reasoning_tokens", snapshot.ReasoningTokens);
                AddNullable(command, "$cache_tokens", snapshot.CacheTokens);
                command.Parameters.AddWithValue("$raw_json", rawJson);
                AddNullable(command, "$latency_ms", snapshot.Diagnostics.Count == 0 ? null : snapshot.Diagnostics.Max(d => d.LatencyMs));
                AddNullable(command, "$error_code", snapshot.Diagnostics.FirstOrDefault(d => d.ErrorCode is not null)?.ErrorCode);
                command.ExecuteNonQuery();
                Execute(connection, "COMMIT;");
            }
            catch
            {
                TryRollback(connection);
                throw;
            }
        }
    }

    public void UpsertDailyRollup(string day, string providerId, string modelId, long inputTokens, long outputTokens, long reasoningTokens, long cacheTokens, decimal costUsd, long requestCount)
    {
        lock (_gate)
        {
            using var connection = OpenConnection();
            Execute(connection, "BEGIN IMMEDIATE;");
            try
            {
                using var command = connection.CreateCommand();
                command.CommandText = """
                    INSERT INTO usage_daily_rollups(day, provider_id, model_id, input_tokens, output_tokens, reasoning_tokens, cache_tokens, cost_usd, request_count)
                    VALUES($day, $provider, $model, $input, $output, $reasoning, $cache, $cost, $request_count)
                    ON CONFLICT(day, provider_id, model_id) DO UPDATE SET
                      input_tokens = excluded.input_tokens,
                      output_tokens = excluded.output_tokens,
                      reasoning_tokens = excluded.reasoning_tokens,
                      cache_tokens = excluded.cache_tokens,
                      cost_usd = excluded.cost_usd,
                      request_count = excluded.request_count;
                    """;
                command.Parameters.AddWithValue("$day", day);
                command.Parameters.AddWithValue("$provider", providerId);
                command.Parameters.AddWithValue("$model", modelId);
                command.Parameters.AddWithValue("$input", inputTokens);
                command.Parameters.AddWithValue("$output", outputTokens);
                command.Parameters.AddWithValue("$reasoning", reasoningTokens);
                command.Parameters.AddWithValue("$cache", cacheTokens);
                command.Parameters.AddWithValue("$cost", costUsd);
                command.Parameters.AddWithValue("$request_count", requestCount);
                command.ExecuteNonQuery();
                Execute(connection, "COMMIT;");
            }
            catch
            {
                TryRollback(connection);
                throw;
            }
        }
    }

    public void SetSyncMeta(string key, string? value)
    {
        lock (_gate)
        {
            using var connection = OpenConnection();
            Execute(connection, "BEGIN IMMEDIATE;");
            try
            {
                using var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO sync_meta(k, v) VALUES($key, $value) ON CONFLICT(k) DO UPDATE SET v = excluded.v;";
                command.Parameters.AddWithValue("$key", key);
                AddNullable(command, "$value", value);
                command.ExecuteNonQuery();
                Execute(connection, "COMMIT;");
            }
            catch
            {
                TryRollback(connection);
                throw;
            }
        }
    }

    public string? GetSyncMeta(string key)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT v FROM sync_meta WHERE k = $key LIMIT 1;";
        command.Parameters.AddWithValue("$key", key);
        return command.ExecuteScalar() as string;
    }

    public UsageSnapshotV2? GetLatestSnapshot(bool successfulOnly = false)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = successfulOnly
            ? "SELECT raw_json FROM usage_snapshots WHERE state = 'ready' ORDER BY id DESC LIMIT 1;"
            : "SELECT raw_json FROM usage_snapshots ORDER BY id DESC LIMIT 1;";
        var raw = command.ExecuteScalar() as string;
        if (string.IsNullOrWhiteSpace(raw)) return null;
        try { return UsageSnapshotJson.Deserialize(raw); }
        catch (Exception ex)
        {
            _diagnostics.Warning($"[USG-001] Unable to read cached usage snapshot: {ex.Message}");
            return null;
        }
    }

    public string CreateBackup()
    {
        lock (_gate)
        {
            if (!File.Exists(DatabasePath)) EnsureCreated();
            var basePath = Path.Combine(DataDirectory, "CodexProviderSwitcher.db.backup-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture));
            var candidate = basePath;
            var counter = 1;
            while (File.Exists(candidate)) candidate = $"{basePath}-{counter++}";
            using (var connection = OpenConnection()) Execute(connection, "PRAGMA wal_checkpoint(TRUNCATE);");
            File.Copy(DatabasePath, candidate);
            return candidate;
        }
    }

    private SqliteConnection OpenConnection()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath) ?? DataDirectory);
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared
        }.ToString());
        connection.Open();
        Execute(connection, "PRAGMA busy_timeout = 5000;");
        Execute(connection, "PRAGMA journal_mode = WAL;");
        Execute(connection, "PRAGMA synchronous = NORMAL;");
        return connection;
    }

    private static object? Scalar(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return command.ExecuteScalar();
    }

    private static void Execute(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    private static void AddNullable(SqliteCommand command, string name, object? value) => command.Parameters.AddWithValue(name, value ?? DBNull.Value);

    private static void TryRollback(SqliteConnection connection)
    {
        try { Execute(connection, "ROLLBACK;"); } catch { }
    }
}
