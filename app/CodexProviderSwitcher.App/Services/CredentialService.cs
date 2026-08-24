using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

namespace CodexProviderSwitcher;

public sealed class CredentialService
{
    private const uint GenericCredentialType = 1;
    private const uint CredentialPersistLocalMachine = 2;

    private readonly DiagnosticService _diagnostics;

    public CredentialService(DiagnosticService diagnostics)
    {
        _diagnostics = diagnostics;
    }

    public CredentialStatus GetStatus(string? environmentKey)
    {
        if (string.IsNullOrWhiteSpace(environmentKey)) return new CredentialStatus();
        var target = GetTarget(environmentKey);
        var environmentAvailable = !string.IsNullOrWhiteSpace(ConfigService.GetEnvironmentValue(environmentKey));
        var credentialAvailable = false;
        try
        {
            credentialAvailable = CredRead(target, GenericCredentialType, 0, out var pointer);
            if (pointer != IntPtr.Zero) CredFree(pointer);
        }
        catch (Exception ex)
        {
            _diagnostics.Warning($"Credential status unavailable: {ex.Message}");
        }
        return new CredentialStatus { EnvironmentAvailable = environmentAvailable, WindowsCredentialAvailable = credentialAvailable };
    }

    public OperationResult SaveWindowsCredential(string environmentKey, string secret)
    {
        if (!IsEnvironmentKey(environmentKey)) return OperationResult.Fail("环境变量名称无效。");
        if (string.IsNullOrEmpty(secret)) return OperationResult.Fail("凭据不能为空。");
        var bytes = Encoding.UTF8.GetBytes(secret);
        var blob = IntPtr.Zero;
        try
        {
            blob = Marshal.AllocHGlobal(bytes.Length);
            Marshal.Copy(bytes, 0, blob, bytes.Length);
            var credential = new NativeCredential
            {
                Type = GenericCredentialType,
                TargetName = GetTarget(environmentKey),
                UserName = "Codex Provider Switcher",
                CredentialBlobSize = (uint)bytes.Length,
                CredentialBlob = blob,
                Persist = CredentialPersistLocalMachine
            };
            if (!CredWrite(ref credential, 0)) throw LastError("保存 Windows 凭据失败");
            return OperationResult.Ok("凭据已保存到 Windows Credential Manager。");
        }
        catch (Exception ex)
        {
            _diagnostics.Error("Unable to save Windows credential.", ex);
            return OperationResult.Fail("保存系统凭据失败。", ex.Message);
        }
        finally
        {
            if (blob != IntPtr.Zero) Marshal.FreeHGlobal(blob);
        }
    }

    public OperationResult RemoveWindowsCredential(string environmentKey)
    {
        if (!IsEnvironmentKey(environmentKey)) return OperationResult.Fail("环境变量名称无效。");
        try
        {
            if (!CredDelete(GetTarget(environmentKey), GenericCredentialType, 0))
            {
                var error = Marshal.GetLastWin32Error();
                if (error != 1168) throw new Win32Exception(error, "删除 Windows 凭据失败");
            }
            return OperationResult.Ok("系统凭据已清除。");
        }
        catch (Exception ex)
        {
            _diagnostics.Error("Unable to remove Windows credential.", ex);
            return OperationResult.Fail("清除系统凭据失败。", ex.Message);
        }
    }

    public OperationResult WriteUserEnvironment(string environmentKey, string secret)
    {
        if (!IsEnvironmentKey(environmentKey)) return OperationResult.Fail("环境变量名称无效。");
        if (string.IsNullOrEmpty(secret)) return OperationResult.Fail("凭据不能为空。");
        try
        {
            Environment.SetEnvironmentVariable(environmentKey, secret, EnvironmentVariableTarget.User);
            Environment.SetEnvironmentVariable(environmentKey, secret, EnvironmentVariableTarget.Process);
            return OperationResult.Ok("凭据已写入用户环境变量，新启动的程序会读取它。");
        }
        catch (Exception ex)
        {
            _diagnostics.Error("Unable to write user environment variable.", ex);
            return OperationResult.Fail("写入用户环境变量失败。", ex.Message);
        }
    }

    public OperationResult RemoveUserEnvironment(string environmentKey)
    {
        if (!IsEnvironmentKey(environmentKey)) return OperationResult.Fail("环境变量名称无效。");
        try
        {
            Environment.SetEnvironmentVariable(environmentKey, null, EnvironmentVariableTarget.User);
            Environment.SetEnvironmentVariable(environmentKey, null, EnvironmentVariableTarget.Process);
            return OperationResult.Ok("用户环境变量已清除。已有进程可能仍保留旧值。");
        }
        catch (Exception ex)
        {
            _diagnostics.Error("Unable to clear user environment variable.", ex);
            return OperationResult.Fail("清除用户环境变量失败。", ex.Message);
        }
    }

    public static string GetTarget(string environmentKey) => $"CodexProviderSwitcher/{environmentKey}";

    private static bool IsEnvironmentKey(string value) => System.Text.RegularExpressions.Regex.IsMatch(value ?? string.Empty, "^[A-Za-z_][A-Za-z0-9_]*$");

    private static Exception LastError(string operation) => new Win32Exception(Marshal.GetLastWin32Error(), operation);

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CredRead(string target, uint type, uint flags, out IntPtr credential);

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CredWrite(ref NativeCredential credential, uint flags);

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CredDelete(string target, uint type, uint flags);

    [DllImport("advapi32.dll")]
    private static extern void CredFree(IntPtr credential);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct NativeCredential
    {
        public uint Flags;
        public uint Type;
        public string? TargetName;
        public string? Comment;
        public long LastWritten;
        public uint CredentialBlobSize;
        public IntPtr CredentialBlob;
        public uint Persist;
        public uint AttributeCount;
        public IntPtr Attributes;
        public string? TargetAlias;
        public string? UserName;
    }
}
