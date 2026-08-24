#Requires -Version 5.1

if ($null -eq ('CodexCredentialNative' -as [type])) {
    Add-Type -TypeDefinition @"
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

public static class CodexCredentialNative
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct CREDENTIAL
    {
        public uint Flags;
        public uint Type;
        public string TargetName;
        public string Comment;
        public long LastWritten;
        public uint CredentialBlobSize;
        public IntPtr CredentialBlob;
        public uint Persist;
        public uint AttributeCount;
        public IntPtr Attributes;
        public string TargetAlias;
        public string UserName;
    }

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern bool CredRead(string target, uint type, uint flags, out IntPtr credential);

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern bool CredWrite(ref CREDENTIAL credential, uint flags);

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern bool CredDelete(string target, uint type, uint flags);

    [DllImport("advapi32.dll")]
    public static extern void CredFree(IntPtr credential);

    public static Exception LastError(string operation)
    {
        return new Win32Exception(Marshal.GetLastWin32Error(), operation);
    }
}
"@
}

function Get-CodexCredentialTarget {
    param([Parameter(Mandatory = $true)][string]$EnvironmentKey)

    return "CodexProviderSwitcher/$EnvironmentKey"
}

function Test-CodexWindowsCredential {
    param([Parameter(Mandatory = $true)][string]$Target)

    $pointer = [IntPtr]::Zero
    try {
        $found = [CodexCredentialNative]::CredRead($Target, 1, 0, [ref]$pointer)
        return $found
    }
    finally {
        if ($pointer -ne [IntPtr]::Zero) {
            [CodexCredentialNative]::CredFree($pointer)
        }
    }
}

function Write-CodexWindowsCredential {
    param(
        [Parameter(Mandatory = $true)][string]$Target,
        [Parameter(Mandatory = $true)][string]$Secret
    )

    $bytes = [Text.Encoding]::UTF8.GetBytes($Secret)
    $blob = [IntPtr]::Zero
    try {
        $blob = [Runtime.InteropServices.Marshal]::AllocHGlobal($bytes.Length)
        [Runtime.InteropServices.Marshal]::Copy($bytes, 0, $blob, $bytes.Length)
        $credential = New-Object CodexCredentialNative+CREDENTIAL
        $credential.Type = 1
        $credential.TargetName = $Target
        $credential.UserName = 'Codex Provider Switcher'
        $credential.CredentialBlobSize = [uint32]$bytes.Length
        $credential.CredentialBlob = $blob
        $credential.Persist = 2
        if (-not [CodexCredentialNative]::CredWrite([ref]$credential, 0)) {
            throw [CodexCredentialNative]::LastError('Unable to write the Windows credential.')
        }
    }
    finally {
        if ($blob -ne [IntPtr]::Zero) {
            [Runtime.InteropServices.Marshal]::FreeHGlobal($blob)
        }
    }
}

function Remove-CodexWindowsCredential {
    param([Parameter(Mandatory = $true)][string]$Target)

    if (-not [CodexCredentialNative]::CredDelete($Target, 1, 0)) {
        $errorCode = [Runtime.InteropServices.Marshal]::GetLastWin32Error()
        if ($errorCode -ne 1168) {
            throw [CodexCredentialNative]::LastError('Unable to remove the Windows credential.')
        }
    }
}

function Set-CodexUserEnvironmentValue {
    param(
        [Parameter(Mandatory = $true)][string]$Name,
        [Parameter(Mandatory = $true)][string]$Value
    )

    [Environment]::SetEnvironmentVariable($Name, $Value, [EnvironmentVariableTarget]::User)
}

function Remove-CodexUserEnvironmentValue {
    param([Parameter(Mandatory = $true)][string]$Name)

    [Environment]::SetEnvironmentVariable($Name, $null, [EnvironmentVariableTarget]::User)
}
