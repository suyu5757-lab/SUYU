using System.Text.RegularExpressions;

namespace CodexProviderSwitcher;

public sealed class DiagnosticService
{
    private readonly object _gate = new();
    private readonly string _logPath;

    public string DataDirectory { get; }

    public DiagnosticService()
    {
        var localAppData = Environment.GetEnvironmentVariable("LOCALAPPDATA");
        if (string.IsNullOrWhiteSpace(localAppData)) localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        DataDirectory = Path.Combine(localAppData, "CodexProviderSwitcher");
        Directory.CreateDirectory(DataDirectory);
        _logPath = Path.Combine(DataDirectory, "app.log");
    }

    public void Info(string message) => Write("INFO", message);

    public void Warning(string message) => Write("WARN", message);

    public void Error(string message, Exception? exception = null)
    {
        var detail = exception is null ? message : $"{message} {exception.Message}";
        Write("ERROR", detail);
    }

    private void Write(string level, string message)
    {
        try
        {
            var safe = Redact(message);
            lock (_gate)
            {
                RotateIfNeeded();
                File.AppendAllText(
                    _logPath,
                    $"{DateTimeOffset.Now:O} [{level}] {safe}{Environment.NewLine}");
            }
        }
        catch
        {
            // Diagnostics must never prevent the application from working.
        }
    }

    private void RotateIfNeeded()
    {
        if (!File.Exists(_logPath) || new FileInfo(_logPath).Length < 1024 * 1024)
        {
            return;
        }

        var rotated = Path.Combine(DataDirectory, "app.log.1");
        try
        {
            File.Delete(rotated);
            File.Move(_logPath, rotated);
        }
        catch
        {
            // A locked log file should not break the current operation.
        }
    }

    private static string Redact(string value)
    {
        var safe = Regex.Replace(value, @"Bearer\s+[^\s""']+", "Bearer [redacted]", RegexOptions.IgnoreCase);
        safe = Regex.Replace(safe, @"(?i)(api[_-]?key|token|secret)\s*[:=]\s*[^\s,;]+", "$1=[redacted]");
        return safe;
    }
}
