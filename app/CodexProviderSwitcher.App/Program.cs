using System.Text.Json;

namespace CodexProviderSwitcher;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            RunCommandLine(args);
            return;
        }

        ApplicationConfiguration.Initialize();
        var diagnostics = new DiagnosticService();
        Application.ThreadException += (_, args) =>
        {
            diagnostics.Error("Unhandled UI exception.", args.Exception);
            MessageBox.Show("应用遇到未处理的错误。详细信息已写入应用日志。", "Codex Provider Switcher", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception) diagnostics.Error("Unhandled application exception.", exception);
        };

        var config = new ConfigService(diagnostics);
        var credentials = new CredentialService(diagnostics);
        var providers = new ProviderService(config, credentials, diagnostics);
        var usage = new OpenCodeUsageService(config, diagnostics);
        var pluginBridge = new PluginBridgeService(diagnostics);

        using var form = new MainForm(providers, usage, pluginBridge, diagnostics);
        Application.Run(form);
    }

    private static void RunCommandLine(string[] args)
    {
        if (args.Any(arg => arg.Equals("--help", StringComparison.OrdinalIgnoreCase) || arg.Equals("-h", StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("CodexProviderSwitcher.exe --usage-json | --sync-usage | --help");
            return;
        }

        var initIndex = Array.FindIndex(args, arg => arg.Equals("--init-db-path", StringComparison.OrdinalIgnoreCase));
        if (args.Any(arg => arg.Equals("--init-db", StringComparison.OrdinalIgnoreCase)) || initIndex >= 0)
        {
            var diagnostics = new DiagnosticService();
            var path = initIndex >= 0 && initIndex + 1 < args.Length
                ? Path.GetFullPath(args[initIndex + 1])
                : Path.Combine(diagnostics.DataDirectory, "CodexProviderSwitcher.db");
            var db = new UsageDb(Path.GetDirectoryName(path) ?? diagnostics.DataDirectory, diagnostics, path);
            db.EnsureCreated();
            return;
        }

        if (!args.Any(arg => arg.Equals("--usage-json", StringComparison.OrdinalIgnoreCase) || arg.Equals("--sync-usage", StringComparison.OrdinalIgnoreCase)))
        {
            Console.Error.WriteLine("Unknown option. Use --help for supported commands.");
            return;
        }

        try
        {
            var diagnostics = new DiagnosticService();
            var config = new ConfigService(diagnostics);
            var usage = new OpenCodeUsageService(config, diagnostics);
            var forceRefresh = args.Any(arg => arg.Equals("--sync-usage", StringComparison.OrdinalIgnoreCase));
            var snapshot = usage.GetUsageSnapshotAsync(forceRefresh: forceRefresh).GetAwaiter().GetResult();
            Console.WriteLine(JsonSerializer.Serialize(snapshot, UsageSnapshotJson.Options));
        }
        catch
        {
            var fallback = new UsageSnapshotV2
            {
                State = "network_error",
                Diagnostics = new[] { new DiagnosticEntry { Source = "cli", ErrorCode = "network_error", Message = "Unable to read usage snapshot.", FetchedAt = DateTimeOffset.Now } },
                RetrievedAt = DateTimeOffset.Now,
                UpdatedAt = DateTimeOffset.Now,
                Message = "Unable to read usage snapshot.",
                Detail = "请检查应用日志中的诊断信息。"
            };
            Console.WriteLine(JsonSerializer.Serialize(fallback, UsageSnapshotJson.Options));
        }
    }
}
