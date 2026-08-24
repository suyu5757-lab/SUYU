namespace CodexProviderSwitcher;

internal static class Migrations
{
    public const int LatestVersion = 1;

    public const string InitialSchema = """
        CREATE TABLE IF NOT EXISTS model_pricing(
          model_id TEXT PRIMARY KEY,
          input_per_mtok REAL NOT NULL DEFAULT 0,
          output_per_mtok REAL NOT NULL DEFAULT 0,
          reasoning_per_mtok REAL NOT NULL DEFAULT 0,
          cached_per_mtok REAL NOT NULL DEFAULT 0,
          source TEXT NOT NULL DEFAULT 'builtin',
          updated_at TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS usage_snapshots(
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          fetched_at TEXT NOT NULL,
          state TEXT NOT NULL,
          rolling_pct REAL,
          weekly_pct REAL,
          monthly_pct REAL,
          rolling_reset_at TEXT,
          weekly_reset_at TEXT,
          monthly_reset_at TEXT,
          balance REAL,
          total_cost REAL,
          input_tokens INTEGER,
          output_tokens INTEGER,
          reasoning_tokens INTEGER,
          cache_tokens INTEGER,
          raw_json TEXT NOT NULL,
          latency_ms INTEGER,
          error_code TEXT
        );
        CREATE TABLE IF NOT EXISTS usage_daily_rollups(
          day TEXT NOT NULL,
          provider_id TEXT NOT NULL,
          model_id TEXT NOT NULL,
          input_tokens INTEGER NOT NULL DEFAULT 0,
          output_tokens INTEGER NOT NULL DEFAULT 0,
          reasoning_tokens INTEGER NOT NULL DEFAULT 0,
          cache_tokens INTEGER NOT NULL DEFAULT 0,
          cost_usd REAL NOT NULL DEFAULT 0,
          request_count INTEGER NOT NULL DEFAULT 0,
          PRIMARY KEY(day, provider_id, model_id)
        ) WITHOUT ROWID;
        CREATE TABLE IF NOT EXISTS sync_meta(k TEXT PRIMARY KEY, v TEXT);
        CREATE VIEW IF NOT EXISTS v_usage_daily AS
          SELECT day, provider_id, model_id, input_tokens, output_tokens, cost_usd
          FROM usage_daily_rollups ORDER BY day DESC;
        """;
}
