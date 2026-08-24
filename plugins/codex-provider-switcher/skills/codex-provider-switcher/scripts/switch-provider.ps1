#Requires -Version 5.1

[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidatePattern('^[A-Za-z0-9_-]+$')]
    [string]$Provider,

    [ValidateSet('none', 'low', 'medium', 'high', 'xhigh', 'max')]
    [string]$Reasoning = 'max',

    [string]$Model,

    [switch]$NoBackup
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

. (Join-Path $PSScriptRoot 'provider-config.ps1')

$defaultModels = @{
    openai = 'gpt-5.6-sol'
    opencode_go = 'gpt-5.6-luna'
}

function Get-EnvironmentValue {
    param([string]$Name)

    foreach ($scope in @(
        [EnvironmentVariableTarget]::Process,
        [EnvironmentVariableTarget]::User,
        [EnvironmentVariableTarget]::Machine
    )) {
        $value = [Environment]::GetEnvironmentVariable($Name, $scope)
        if (-not [string]::IsNullOrWhiteSpace($value)) {
            return $value
        }
    }

    return $null
}

function Get-TomlStringValue {
    param(
        [string]$Content,
        [string]$Key
    )

    $pattern = '(?m)^[ \t]*' + [regex]::Escape($Key) + '[ \t]*=[ \t]*"([^"]*)"'
    $match = [regex]::Match($Content, $pattern)
    if ($match.Success) {
        return $match.Groups[1].Value
    }

    return '<not set>'
}

function Set-TopLevelTomlString {
    param(
        [string]$Content,
        [string]$Key,
        [string]$Value
    )

    $lineEnding = if ($Content.Contains("`r`n")) { "`r`n" } else { "`n" }
    $firstTable = [regex]::Match($Content, '(?m)^[ \t]*\[')
    if ($firstTable.Success) {
        $header = $Content.Substring(0, $firstTable.Index)
        $tail = $Content.Substring($firstTable.Index)
    }
    else {
        $header = $Content
        $tail = ''
    }

    $pattern = '(?m)^[ \t]*' + [regex]::Escape($Key) + '[ \t]*=[ \t]*"[^"]*"[ \t]*$'
    $replacement = '{0} = "{1}"' -f $Key, $Value.Replace('"', '\"')

    if ([regex]::IsMatch($header, $pattern)) {
        return [regex]::Replace(
            $header,
            $pattern,
            $replacement,
            [Text.RegularExpressions.RegexOptions]::Multiline
        ) + $tail
    }

    $header = $header.TrimEnd([char[]]"`r`n")
    return $header + $lineEnding + $replacement + $lineEnding + $tail
}

function Get-UniqueBackupPath {
    param([string]$Path)

    $base = '{0}.switch-backup-{1}' -f $Path, (Get-Date -Format 'yyyyMMdd-HHmmss')
    $candidate = "$base.bak"
    $counter = 1
    while (Test-Path -LiteralPath $candidate) {
        $candidate = '{0}-{1}.bak' -f $base, $counter
        $counter++
    }

    return $candidate
}

function Assert-ProviderConfiguration {
    param(
        [Parameter(Mandatory = $true)][string]$Content,
        [Parameter(Mandatory = $true)][string]$ProviderId
    )

    if ($ProviderId -eq 'openai') {
        return
    }

    $match = Get-CodexProviderBlockMatch -Content $Content -ProviderId $ProviderId
    if ($null -eq $match -or -not $match.Success) {
        throw "The '$ProviderId' provider definition is missing from config.toml. Open Manage Providers and save it first."
    }

    $body = $match.Groups['body'].Value
    $baseUrl = Get-CodexTomlStringValue -Content $body -Key 'base_url'
    if ([string]::IsNullOrWhiteSpace($baseUrl)) {
        throw "The '$ProviderId' provider must define a base_url."
    }

    $wireApi = Get-CodexTomlStringValue -Content $body -Key 'wire_api'
    if ($wireApi -ne 'responses') {
        throw ('The ''{0}'' provider must define wire_api = "responses". The current Codex version does not support chat.' -f $ProviderId)
    }

    $envKey = Get-CodexTomlStringValue -Content $body -Key 'env_key'
    if ($ProviderId -eq 'opencode_go') {
        if ($wireApi -ne 'responses') {
            throw 'The opencode_go provider must use wire_api = "responses" for Codex.'
        }
        if ($envKey -ne 'OPENCODE_GO_API_KEY') {
            throw 'The opencode_go provider must use env_key = "OPENCODE_GO_API_KEY".'
        }
        if ([string]::IsNullOrWhiteSpace((Get-EnvironmentValue -Name 'OPENCODE_GO_API_KEY'))) {
            throw 'OPENCODE_GO_API_KEY is not set. Add your OpenCode Go API key as a user environment variable, then restart the switcher.'
        }
    }
    elseif (-not [string]::IsNullOrWhiteSpace($envKey) -and [string]::IsNullOrWhiteSpace((Get-EnvironmentValue -Name $envKey))) {
        Write-Warning "The environment variable '$envKey' is not set. The provider may require credentials."
    }
}

function Assert-ConfigWritable {
    param([string]$Path)

    try {
        $stream = [IO.File]::Open(
            $Path,
            [IO.FileMode]::Open,
            [IO.FileAccess]::Write,
            [IO.FileShare]::ReadWrite
        )
        $stream.Dispose()
    }
    catch {
        if ($_.Exception -is [UnauthorizedAccessException] -or $_.Exception.InnerException -is [UnauthorizedAccessException]) {
            throw "Cannot write Codex config: $Path`nAccess is denied. Run this launcher from Windows Explorer, or add the CODEX_HOME directory to the writable paths allowed by your Codex environment."
        }

        throw "Cannot open Codex config for writing: $Path`n$($_.Exception.Message)"
    }
}

$configPath = Get-CodexConfigPath

if (-not (Test-Path -LiteralPath $configPath -PathType Leaf)) {
    throw "Codex config.toml not found: $configPath"
}

Assert-ConfigWritable -Path $configPath

$content = [IO.File]::ReadAllText($configPath)
Assert-ProviderConfiguration -Content $content -ProviderId $Provider

$currentProvider = Get-TomlStringValue -Content $content -Key 'model_provider'
$currentModel = Get-TomlStringValue -Content $content -Key 'model'
$targetModel = $currentModel

if ($Provider -eq 'opencode_go' -and -not [string]::IsNullOrWhiteSpace($Model)) {
    $targetModel = $Model
}
elseif ($Provider -eq 'opencode_go' -and [string]::IsNullOrWhiteSpace($targetModel)) {
    $targetModel = $defaultModels.opencode_go
}
elseif ($currentProvider -ne $Provider -and [string]::IsNullOrWhiteSpace($targetModel)) {
    $targetModel = $defaultModels.openai
}

if ([string]::IsNullOrWhiteSpace($targetModel) -or $targetModel -eq '<not set>') {
    throw "No active model is available for provider '$Provider'. Select a model when configuring OpenCode Go, or set a model in config.toml."
}

$backupPath = $null
if (-not $NoBackup) {
    $backupPath = Get-UniqueBackupPath -Path $configPath
    Copy-Item -LiteralPath $configPath -Destination $backupPath
}

$updated = Set-TopLevelTomlString -Content $content -Key 'model' -Value $targetModel
$updated = Set-TopLevelTomlString -Content $updated -Key 'model_provider' -Value $Provider
$updated = Set-TopLevelTomlString -Content $updated -Key 'model_reasoning_effort' -Value $Reasoning

$utf8NoBom = New-Object System.Text.UTF8Encoding($false)
[IO.File]::WriteAllText($configPath, $updated, $utf8NoBom)

Write-Host 'Codex provider configuration updated.' -ForegroundColor Green
Write-Host ("config:    {0}" -f $configPath)
Write-Host ("provider:  {0}" -f $Provider)
Write-Host ("model:     {0}" -f $targetModel)
Write-Host ("reasoning: {0}" -f $Reasoning)
if ($null -ne $backupPath) {
    Write-Host ("backup:    {0}" -f $backupPath) -ForegroundColor DarkGray
}
Write-Host 'Restart Codex and create a new conversation for the change to take effect.' -ForegroundColor Yellow
