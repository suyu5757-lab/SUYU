using System.Diagnostics;

namespace CodexProviderSwitcher;

public sealed class PluginBridgeService
{
    private readonly DiagnosticService _diagnostics;

    public string BundleRoot => Path.Combine(AppContext.BaseDirectory, "Resources", "PluginBundle");

    public PluginBridgeService(DiagnosticService diagnostics)
    {
        _diagnostics = diagnostics;
    }

    public string? FindCodex()
    {
        var path = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        foreach (var directory in path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            foreach (var name in new[] { "codex.exe", "codex.cmd", "codex.bat" })
            {
                var candidate = Path.Combine(directory.Trim(), name);
                if (File.Exists(candidate)) return candidate;
            }
        }
        return null;
    }

    public async Task<OperationResult> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        var codex = FindCodex();
        if (codex is null) return OperationResult.Fail("未找到 Codex CLI。", "可先使用独立应用，之后再安装 Codex 集成。");
        if (!Directory.Exists(BundleRoot)) return OperationResult.Fail("应用内的插件兼容资源缺失。");
        var result = await RunCodexAsync(codex, new[] { "plugin", "list" }, cancellationToken);
        if (!result.Success) return OperationResult.Fail("Codex CLI 无法读取插件列表。", result.Detail);
        var installed = result.Detail.Contains("codex-provider-switcher", StringComparison.OrdinalIgnoreCase);
        return OperationResult.Ok(installed ? "Codex 集成已安装。" : "Codex CLI 可用，集成尚未安装。");
    }

    public async Task<OperationResult> InstallAsync(CancellationToken cancellationToken = default)
    {
        var codex = FindCodex();
        if (codex is null) return OperationResult.Fail("未找到 Codex CLI。请安装 Codex CLI 后重试。");
        if (!File.Exists(Path.Combine(BundleRoot, ".agents", "plugins", "marketplace.json")))
        {
            return OperationResult.Fail("应用内插件 marketplace 资源不完整。");
        }

        var marketplace = await RunCodexAsync(codex, new[] { "plugin", "marketplace", "add", BundleRoot }, cancellationToken);
        if (!marketplace.Success && !marketplace.Detail.Contains("already", StringComparison.OrdinalIgnoreCase))
        {
            return OperationResult.Fail("注册 Codex marketplace 失败。", marketplace.Detail);
        }

        var list = await RunCodexAsync(codex, new[] { "plugin", "list" }, cancellationToken);
        if (list.Success && list.Detail.Contains("codex-provider-switcher", StringComparison.OrdinalIgnoreCase))
        {
            return OperationResult.Ok("Codex 集成已安装，无需重复操作。");
        }

        var install = await RunCodexAsync(codex, new[] { "plugin", "add", "codex-provider-switcher", "--marketplace", "provider-switcher-local" }, cancellationToken);
        return install.Success
            ? OperationResult.Ok("Codex 集成安装成功。")
            : OperationResult.Fail("安装 Codex 集成失败。", install.Detail);
    }

    public async Task<OperationResult> RemoveAsync(CancellationToken cancellationToken = default)
    {
        var codex = FindCodex();
        if (codex is null) return OperationResult.Fail("未找到 Codex CLI。");
        var result = await RunCodexAsync(codex, new[] { "plugin", "remove", "codex-provider-switcher" }, cancellationToken);
        return result.Success ? OperationResult.Ok("Codex 集成已移除，独立应用不受影响。") : OperationResult.Fail("移除 Codex 集成失败。", result.Detail);
    }

    private async Task<OperationResult> RunCodexAsync(string executable, IReadOnlyList<string> arguments, CancellationToken cancellationToken)
    {
        try
        {
            using var process = new Process { StartInfo = CreateStartInfo(executable, arguments) };
            process.Start();
            var stdout = process.StandardOutput.ReadToEndAsync(cancellationToken);
            var stderr = process.StandardError.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);
            var output = (await stdout) + Environment.NewLine + (await stderr);
            return process.ExitCode == 0
                ? OperationResult.Ok("Codex 命令执行成功。", output)
                : OperationResult.Fail("Codex 命令执行失败。", output);
        }
        catch (Exception ex)
        {
            _diagnostics.Error("Codex CLI bridge failed.", ex);
            return OperationResult.Fail("无法启动 Codex CLI。", ex.Message);
        }
    }

    private ProcessStartInfo CreateStartInfo(string executable, IReadOnlyList<string> arguments)
    {
        var info = new ProcessStartInfo
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = Directory.Exists(BundleRoot) ? BundleRoot : AppContext.BaseDirectory
        };

        if (executable.EndsWith(".cmd", StringComparison.OrdinalIgnoreCase) || executable.EndsWith(".bat", StringComparison.OrdinalIgnoreCase))
        {
            info.FileName = Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe";
            var command = Quote(executable) + " " + string.Join(" ", arguments.Select(Quote));
            info.ArgumentList.Add("/d");
            info.ArgumentList.Add("/c");
            info.ArgumentList.Add(command);
        }
        else
        {
            info.FileName = executable;
            foreach (var argument in arguments) info.ArgumentList.Add(argument);
        }
        return info;
    }

    private static string Quote(string value) => $"\"{value.Replace("\"", "\\\"")}\"";
}
