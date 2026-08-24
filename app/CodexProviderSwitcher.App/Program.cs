namespace CodexProviderSwitcher;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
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
}
