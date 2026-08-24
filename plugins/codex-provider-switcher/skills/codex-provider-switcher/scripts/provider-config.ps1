#Requires -Version 5.1

# Shared Codex provider configuration helpers.
# This file never reads or writes credential values.

function ConvertTo-CodexTomlString {
    param([AllowNull()][string]$Value)

    if ($null -eq $Value) { $Value = '' }
    if ($Value.Contains("`r") -or $Value.Contains("`n")) {
        throw 'Provider fields cannot contain line breaks.'
    }

    $escaped = $Value.Replace('\', '\\').Replace('"', '\"')
    return '"{0}"' -f $escaped
}

function Get-CodexTomlStringValue {
    param(
        [AllowNull()][string]$Content,
        [Parameter(Mandatory = $true)][string]$Key
    )

    if ($null -eq $Content) { return $null }
    $pattern = '(?m)^[ \t]*' + [regex]::Escape($Key) + '[ \t]*=[ \t]*"((?:\\.|[^"])*)"'
    $match = [regex]::Match($Content, $pattern)
    if (-not $match.Success) { return $null }

    return $match.Groups[1].Value.Replace('\"', '"').Replace('\\', '\')
}

function Set-CodexTomlField {
    param(
        [AllowNull()][string]$Content,
        [Parameter(Mandatory = $true)][string]$Key,
        [Parameter(Mandatory = $true)][AllowNull()][string]$Value
    )

    if ($null -eq $Content) { $Content = '' }
    $lineEnding = if ($Content.Contains("`r`n")) { "`r`n" } else { "`n" }
    $pattern = '(?m)^[ \t]*' + [regex]::Escape($Key) + '[ \t]*=[ \t]*"(?:\\.|[^"])*"[ \t]*$'
    $replacement = '{0} = {1}' -f $Key, (ConvertTo-CodexTomlString -Value $Value)

    if ([regex]::IsMatch($Content, $pattern)) {
        return [regex]::Replace($Content, $pattern, $replacement, [Text.RegularExpressions.RegexOptions]::Multiline)
    }

    $trimmed = $Content.TrimEnd([char[]]"`r`n")
    if ([string]::IsNullOrWhiteSpace($trimmed)) {
        return $replacement + $lineEnding
    }

    return $trimmed + $lineEnding + $replacement + $lineEnding
}

function Remove-CodexTomlField {
    param(
        [AllowNull()][string]$Content,
        [Parameter(Mandatory = $true)][string]$Key
    )

    if ($null -eq $Content) { return '' }
    $pattern = '(?m)^[ \t]*' + [regex]::Escape($Key) + '[ \t]*=[ \t]*"(?:\\.|[^"])*"[ \t]*(?:\r?\n|$)'
    return [regex]::Replace($Content, $pattern, '')
}

function Test-CodexProviderId {
    param([Parameter(Mandatory = $true)][string]$ProviderId)

    return $ProviderId -match '^[A-Za-z0-9_-]+$' -and $ProviderId.Length -le 64
}

function Get-CodexProviderBlockMatch {
    param(
        [AllowNull()][string]$Content,
        [Parameter(Mandatory = $true)][string]$ProviderId
    )

    if (-not (Test-CodexProviderId -ProviderId $ProviderId)) { return $null }
    $escapedId = [regex]::Escape($ProviderId)
    $pattern = '(?ms)^[ \t]*\[model_providers\.' + $escapedId + '\][ \t]*(?:\r?\n|$)(?<body>.*?)(?=^[ \t]*\[|\z)'
    return [regex]::Match([string]$Content, $pattern)
}

function Get-CodexProviderDefinitions {
    param([AllowNull()][string]$Content)

    $definitions = New-Object System.Collections.ArrayList
    if ($null -eq $Content) { return @($definitions) }

    $pattern = '(?ms)^[ \t]*\[model_providers\.(?<id>[A-Za-z0-9_-]+)\][ \t]*(?:\r?\n|$)(?<body>.*?)(?=^[ \t]*\[|\z)'
    foreach ($match in [regex]::Matches($Content, $pattern)) {
        $body = $match.Groups['body'].Value
        [void]$definitions.Add([pscustomobject]@{
                Id = $match.Groups['id'].Value
                Name = $(if ($null -ne (Get-CodexTomlStringValue -Content $body -Key 'name')) { Get-CodexTomlStringValue -Content $body -Key 'name' } else { $match.Groups['id'].Value })
                BaseUrl = Get-CodexTomlStringValue -Content $body -Key 'base_url'
                WireApi = Get-CodexTomlStringValue -Content $body -Key 'wire_api'
                EnvKey = Get-CodexTomlStringValue -Content $body -Key 'env_key'
                EnvKeyInstructions = Get-CodexTomlStringValue -Content $body -Key 'env_key_instructions'
            })
    }

    return @($definitions)
}

function Set-CodexProviderDefinitionInContent {
    param(
        [AllowNull()][string]$Content,
        [Parameter(Mandatory = $true)][string]$ProviderId,
        [Parameter(Mandatory = $true)][string]$Name,
        [Parameter(Mandatory = $true)][string]$BaseUrl,
        [Parameter(Mandatory = $true)][string]$WireApi,
        [AllowNull()][string]$EnvKey,
        [AllowNull()][string]$EnvKeyInstructions
    )

    if (-not (Test-CodexProviderId -ProviderId $ProviderId)) {
        throw 'Provider ID may contain only letters, numbers, hyphens, and underscores.'
    }
    if ([string]::IsNullOrWhiteSpace($Name)) { throw 'Display name is required.' }
    if ([string]::IsNullOrWhiteSpace($BaseUrl)) { throw 'Base URL is required.' }
    if ($WireApi -ne 'responses') { throw 'The current Codex version supports only the responses wire protocol.' }

    if ($null -eq $Content) { $Content = '' }
    $lineEnding = if ($Content.Contains("`r`n")) { "`r`n" } else { "`n" }
    $match = Get-CodexProviderBlockMatch -Content $Content -ProviderId $ProviderId
    if ($null -ne $match -and $match.Success) {
        $body = $match.Groups['body'].Value
        $body = Set-CodexTomlField -Content $body -Key 'name' -Value $Name
        $body = Set-CodexTomlField -Content $body -Key 'base_url' -Value $BaseUrl
        $body = Set-CodexTomlField -Content $body -Key 'wire_api' -Value $WireApi

        if ([string]::IsNullOrWhiteSpace($EnvKey)) {
            $body = Remove-CodexTomlField -Content $body -Key 'env_key'
            $body = Remove-CodexTomlField -Content $body -Key 'env_key_instructions'
        }
        else {
            $body = Set-CodexTomlField -Content $body -Key 'env_key' -Value $EnvKey
            if ([string]::IsNullOrWhiteSpace($EnvKeyInstructions)) {
                $body = Remove-CodexTomlField -Content $body -Key 'env_key_instructions'
            }
            else {
                $body = Set-CodexTomlField -Content $body -Key 'env_key_instructions' -Value $EnvKeyInstructions
            }
        }

        $body = $body.TrimStart("`r", "`n")
        $replacement = "[model_providers.$ProviderId]$lineEnding" + $body.TrimEnd("`r", "`n") + $lineEnding
        return $Content.Substring(0, $match.Index) + $replacement + $Content.Substring($match.Index + $match.Length)
    }

    $newBlock = @(
        "[model_providers.$ProviderId]"
        ('name = {0}' -f (ConvertTo-CodexTomlString -Value $Name))
        ('base_url = {0}' -f (ConvertTo-CodexTomlString -Value $BaseUrl))
        ('wire_api = {0}' -f (ConvertTo-CodexTomlString -Value $WireApi))
    )
    if (-not [string]::IsNullOrWhiteSpace($EnvKey)) {
        $newBlock += ('env_key = {0}' -f (ConvertTo-CodexTomlString -Value $EnvKey))
        if (-not [string]::IsNullOrWhiteSpace($EnvKeyInstructions)) {
            $newBlock += ('env_key_instructions = {0}' -f (ConvertTo-CodexTomlString -Value $EnvKeyInstructions))
        }
    }

    $trimmed = $Content.TrimEnd([char[]]"`r`n")
    $blockText = $newBlock -join $lineEnding
    if ([string]::IsNullOrWhiteSpace($trimmed)) {
        return $blockText + $lineEnding
    }

    return $trimmed + $lineEnding + $lineEnding + $blockText + $lineEnding
}

function Remove-CodexProviderDefinitionFromContent {
    param(
        [Parameter(Mandatory = $true)][string]$Content,
        [Parameter(Mandatory = $true)][string]$ProviderId
    )

    $match = Get-CodexProviderBlockMatch -Content $Content -ProviderId $ProviderId
    if ($null -eq $match -or -not $match.Success) {
        throw "Provider '$ProviderId' was not found."
    }

    return $Content.Substring(0, $match.Index) + $Content.Substring($match.Index + $match.Length)
}

function Get-CodexConfigPath {
    $codexHome = [Environment]::GetEnvironmentVariable('CODEX_HOME', [EnvironmentVariableTarget]::Process)
    if ([string]::IsNullOrWhiteSpace($codexHome)) {
        $codexHome = [Environment]::GetEnvironmentVariable('CODEX_HOME', [EnvironmentVariableTarget]::User)
    }
    if ([string]::IsNullOrWhiteSpace($codexHome)) {
        $codexHome = Join-Path ([Environment]::GetFolderPath('UserProfile')) '.codex'
    }

    return Join-Path $codexHome 'config.toml'
}

function Get-CodexProviderModelMapPath {
    return Join-Path (Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'CodexProviderSwitcher') 'provider-models.json'
}

function Get-CodexProviderModelMap {
    $path = Get-CodexProviderModelMapPath
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { return @{} }

    try {
        $json = [IO.File]::ReadAllText($path) | ConvertFrom-Json
        $map = @{}
        foreach ($property in $json.PSObject.Properties) {
            if (-not [string]::IsNullOrWhiteSpace([string]$property.Value)) {
                $map[$property.Name] = [string]$property.Value
            }
        }
        return $map
    }
    catch {
        return @{}
    }
}

function Set-CodexProviderModelMap {
    param([Parameter(Mandatory = $true)][hashtable]$Map)

    $path = Get-CodexProviderModelMapPath
    $directory = Split-Path -Parent $path
    if (-not (Test-Path -LiteralPath $directory -PathType Container)) {
        New-Item -ItemType Directory -Path $directory -Force | Out-Null
    }

    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [IO.File]::WriteAllText($path, ($Map | ConvertTo-Json -Compress), $utf8NoBom)
}
