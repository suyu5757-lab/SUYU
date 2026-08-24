#Requires -Version 5.1

[CmdletBinding()]
param(
    [string]$Version = '1.0.0'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$workspace = Split-Path -Parent $PSScriptRoot
$dotnet = Join-Path $workspace '.buildtools\dotnet8\dotnet.exe'
$iscc = Join-Path $workspace '.buildtools\inno\ISCC.exe'
$project = Join-Path $workspace 'app\CodexProviderSwitcher.App\CodexProviderSwitcher.App.csproj'
$nugetConfig = Join-Path $workspace '.buildtools\NuGet.config'
$publishDir = Join-Path $workspace ("artifacts\publish\{0}\win-x64" -f $Version)
$appData = Join-Path $workspace '.buildtools\appdata'

if (-not (Test-Path -LiteralPath $dotnet -PathType Leaf)) { throw "dotnet SDK not found: $dotnet" }
if (-not (Test-Path -LiteralPath $iscc -PathType Leaf)) { throw "Inno Setup compiler not found: $iscc" }

$env:APPDATA = $appData
$env:DOTNET_CLI_HOME = Join-Path $workspace '.buildtools\dotnet-cli-home'
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = '1'
$env:NUGET_PACKAGES = Join-Path $workspace '.buildtools\nuget-packages'
New-Item -ItemType Directory -Path $appData -Force | Out-Null

& $dotnet publish $project --configuration Release --runtime win-x64 --self-contained true --output $publishDir --configfile $nugetConfig
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed with exit code $LASTEXITCODE" }

$publishedExe = Join-Path $publishDir 'CodexProviderSwitcher.exe'
$templatePath = Join-Path $publishDir 'Resources\CodexProviderSwitcher.db.template'
if (Test-Path -LiteralPath $publishedExe -PathType Leaf) {
    & $publishedExe --init-db-path $templatePath | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "database template initialization failed with exit code $LASTEXITCODE" }
}
if (-not (Test-Path -LiteralPath (Join-Path $publishDir 'Resources\model-pricing.json') -PathType Leaf)) {
    throw 'Published pricing resource not found.'
}

& $iscc "/DAppVersion=$Version" "/DPublishDir=$publishDir" (Join-Path $workspace 'installer\CodexProviderSwitcher.iss')
if ($LASTEXITCODE -ne 0) { throw "Inno Setup compilation failed with exit code $LASTEXITCODE" }

$installer = Join-Path $workspace ("dist\installer\CodexProviderSwitcher-{0}-win-x64-Setup.exe" -f $Version)
if (-not (Test-Path -LiteralPath $installer -PathType Leaf)) { throw "Installer output not found: $installer" }
Get-FileHash -LiteralPath $installer -Algorithm SHA256
Write-Host "Release installer created: $installer" -ForegroundColor Green
