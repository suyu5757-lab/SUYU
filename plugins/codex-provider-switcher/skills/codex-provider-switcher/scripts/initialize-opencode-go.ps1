#Requires -Version 5.1

[CmdletBinding(SupportsShouldProcess = $true)]
param(
    [switch]$NoBackup
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Get-EnvironmentValue {
    param([Parameter(Mandatory = $true)][string]$Name)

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

function Get-CodexConfigPath {
    $codexHome = Get-EnvironmentValue -Name 'CODEX_HOME'
    if ([string]::IsNullOrWhiteSpace($codexHome)) {
        $codexHome = Join-Path ([Environment]::GetFolderPath('UserProfile')) '.codex'
    }

    return Join-Path $codexHome 'config.toml'
}

function Get-UniqueBackupPath {
    param([Parameter(Mandatory = $true)][string]$Path)

    $base = '{0}.provider-switcher-backup-{1}' -f $Path, (Get-Date -Format 'yyyyMMdd-HHmmss')
    $candidate = "$base.bak"
    $counter = 1
    while (Test-Path -LiteralPath $candidate) {
        $candidate = '{0}-{1}.bak' -f $base, $counter
        $counter++
    }

    return $candidate
}

function Get-OpenCodeProviderMatch {
    param([AllowNull()][string]$Content)

    return [regex]::Match(
        [string]$Content,
        '(?ms)^\s*\[model_providers\.opencode_go\]\s*(?<body>.*?)(?=^\s*\[|\z)'
    )
}

function Assert-ExistingOpenCodeProvider {
    param([Parameter(Mandatory = $true)][string]$Body)

    $wireApi = [regex]::Match($Body, '(?m)^\s*wire_api\s*=\s*"([^"]*)"')
    if ($wireApi.Success -and $wireApi.Groups[1].Value -ne 'responses') {
        throw 'The existing opencode_go provider must use wire_api = "responses" for Codex.'
    }

    $envKey = [regex]::Match($Body, '(?m)^\s*env_key\s*=\s*"([^"]*)"')
    if ($envKey.Success -and $envKey.Groups[1].Value -ne 'OPENCODE_GO_API_KEY') {
        throw 'The existing opencode_go provider must use env_key = "OPENCODE_GO_API_KEY".'
    }
}

function New-OpenCodeProviderBlock {
    return @'
[model_providers.opencode_go]
name = "OpenCode Go"
base_url = "https://opencode.ai/zen/go/v1"
env_key = "OPENCODE_GO_API_KEY"
env_key_instructions = "Set OPENCODE_GO_API_KEY as a user environment variable."
wire_api = "responses"
'@
}

$configPath = Get-CodexConfigPath
$configDirectory = Split-Path -Parent $configPath

if (-not (Test-Path -LiteralPath $configDirectory -PathType Container)) {
    if ($PSCmdlet.ShouldProcess($configDirectory, 'Create Codex configuration directory')) {
        New-Item -ItemType Directory -Path $configDirectory -Force | Out-Null
    }
}

$exists = Test-Path -LiteralPath $configPath -PathType Leaf
$content = if ($exists) { [IO.File]::ReadAllText($configPath) } else { '' }
$providerMatch = Get-OpenCodeProviderMatch -Content $content

if ($providerMatch.Success) {
    Assert-ExistingOpenCodeProvider -Body $providerMatch.Groups['body'].Value
    Write-Host "OpenCode Go provider is already configured in $configPath." -ForegroundColor Green
}
else {
    $lineEnding = if ($content.Contains("`r`n")) { "`r`n" } else { "`n" }
    $updated = $content.TrimEnd([char[]]"`r`n")

    if ([string]::IsNullOrWhiteSpace($updated)) {
        $updated = @'
model = "gpt-5.6-sol"
model_provider = "openai"
model_reasoning_effort = "max"
'@.TrimEnd()
    }

    $updated = $updated + $lineEnding + $lineEnding + ((New-OpenCodeProviderBlock) -replace "`r?`n", $lineEnding)
    $backupPath = $null

    if ($exists -and -not $NoBackup) {
        $backupPath = Get-UniqueBackupPath -Path $configPath
        if ($PSCmdlet.ShouldProcess($configPath, "Create backup at $backupPath")) {
            Copy-Item -LiteralPath $configPath -Destination $backupPath
        }
    }

    if ($PSCmdlet.ShouldProcess($configPath, 'Add the OpenCode Go provider definition')) {
        $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
        [IO.File]::WriteAllText($configPath, $updated + $lineEnding, $utf8NoBom)
        Write-Host "Added the OpenCode Go provider to $configPath." -ForegroundColor Green
        if ($null -ne $backupPath) {
            Write-Host "Backup: $backupPath" -ForegroundColor DarkGray
        }
    }
}

$hasApiKey = -not [string]::IsNullOrWhiteSpace((Get-EnvironmentValue -Name 'OPENCODE_GO_API_KEY'))
if ($hasApiKey) {
    Write-Host 'OPENCODE_GO_API_KEY is available. The switcher can now use OpenCode Go.' -ForegroundColor Green
}
else {
    Write-Warning 'OPENCODE_GO_API_KEY is not set. Add it as a user environment variable before switching to OpenCode Go.'
}

Write-Host 'No API key was read, written, or displayed by this setup command.' -ForegroundColor DarkGray
