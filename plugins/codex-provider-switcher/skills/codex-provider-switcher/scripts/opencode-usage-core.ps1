#Requires -Version 5.1

# Pure data and transport helpers for the OpenCode Go usage widget.
# This file intentionally has no UI side effects so it can be dot-sourced by
# Pester tests and by the WinForms widget.

$script:OpenCodeUsageEndpoint = 'https://opencode.ai/zen/go/v1/usage'
$script:OpenCodeCreditsEndpoints = @(
    'https://opencode.ai/v1/credits',
    'https://opencode.ai/zen/go/v1/credits'
)
$script:OpenCodeReportEndpoints = @(
    'https://opencode.ai/v1/report',
    'https://opencode.ai/zen/go/v1/report'
)

function Get-UsageJsonProperty {
    param(
        [AllowNull()][object]$Object,
        [Parameter(Mandatory = $true)][string[]]$Names
    )

    if ($null -eq $Object) {
        return $null
    }

    foreach ($name in $Names) {
        $property = $Object.PSObject.Properties[$name]
        if ($null -ne $property) {
            return $property.Value
        }
    }

    return $null
}

function Test-UsageJsonProperty {
    param(
        [AllowNull()][object]$Object,
        [Parameter(Mandatory = $true)][string[]]$Names
    )

    if ($null -eq $Object) {
        return $false
    }

    foreach ($name in $Names) {
        if ($null -ne $Object.PSObject.Properties[$name]) {
            return $true
        }
    }

    return $false
}

function Convert-UsageDecimal {
    param([AllowNull()][object]$Value)

    if ($null -eq $Value -or [string]::IsNullOrWhiteSpace([string]$Value)) {
        return $null
    }

    if ($Value -is [decimal]) {
        return [decimal]$Value
    }

    try {
        return [decimal]::Parse(
            [string]$Value,
            [Globalization.NumberStyles]::Any,
            [Globalization.CultureInfo]::InvariantCulture
        )
    }
    catch {
        return $null
    }
}

function Convert-UsageDateTime {
    param([AllowNull()][object]$Value)

    if ($null -eq $Value -or [string]::IsNullOrWhiteSpace([string]$Value)) {
        return $null
    }

    if ($Value -is [DateTimeOffset]) {
        return $Value.LocalDateTime
    }

    if ($Value -is [DateTime]) {
        return ([DateTime]$Value).ToLocalTime()
    }

    if ($Value -isnot [string]) {
        $numeric = Convert-UsageDecimal -Value $Value
        if ($null -ne $numeric) {
            return Convert-UsageUnixTime -Value $numeric
        }
    }

    $text = [string]$Value
    $numericText = Convert-UsageDecimal -Value $text
    if ($null -ne $numericText -and $text -match '^[+-]?[0-9]+([.,][0-9]+)?$') {
        return Convert-UsageUnixTime -Value $numericText
    }

    try {
        return [DateTimeOffset]::Parse(
            $text,
            [Globalization.CultureInfo]::InvariantCulture,
            [Globalization.DateTimeStyles]::AssumeUniversal -bor [Globalization.DateTimeStyles]::AdjustToUniversal
        ).LocalDateTime
    }
    catch {
        return $null
    }
}

function Convert-UsageUnixTime {
    param([decimal]$Value)

    try {
        $seconds = if ([Math]::Abs($Value) -gt 100000000000) { $Value / 1000 } else { $Value }
        return [DateTimeOffset]::FromUnixTimeSeconds([int64]$seconds).LocalDateTime
    }
    catch {
        return $null
    }
}

function Get-UsagePercent {
    param(
        [AllowNull()][object]$Object,
        [switch]$AllowNumericObject
    )

    if ($null -eq $Object) {
        return $null
    }

    if ($AllowNumericObject -and ($Object -is [ValueType] -or $Object -is [string])) {
        $directNumber = Convert-UsageDecimal -Value $Object
        if ($null -ne $directNumber) {
            return [Math]::Max(0.0, [Math]::Min(100.0, [double]$directNumber))
        }
    }

    $fractionValue = Get-UsageJsonProperty -Object $Object -Names @(
        'ratio', 'fraction', 'usage_ratio', 'usageRatio'
    )
    $fraction = Convert-UsageDecimal -Value $fractionValue
    if ($null -ne $fraction) {
        if ($fraction -ge 0 -and $fraction -le 1) {
            $fraction = $fraction * 100
        }
        return [Math]::Max(0.0, [Math]::Min(100.0, [double]$fraction))
    }

    $directNames = @(
        'percent', 'percentage', 'usage_percent', 'usagePercent',
        'used_percent', 'usedPercent', 'used_percentage', 'usedPercentage'
    )
    foreach ($name in $directNames) {
        if (-not (Test-UsageJsonProperty -Object $Object -Names @($name))) {
            continue
        }

        $value = Convert-UsageDecimal -Value (Get-UsageJsonProperty -Object $Object -Names @($name))
        if ($null -ne $value) {
            return [Math]::Max(0.0, [Math]::Min(100.0, [double]$value))
        }
    }

    $used = Convert-UsageDecimal -Value (Get-UsageJsonProperty -Object $Object -Names @('used', 'usage', 'used_amount'))
    $limit = Convert-UsageDecimal -Value (Get-UsageJsonProperty -Object $Object -Names @('limit', 'max', 'quota', 'total'))
    if ($null -ne $used -and $null -ne $limit -and $limit -gt 0) {
        return [Math]::Max(0.0, [Math]::Min(100.0, [double](($used / $limit) * 100)))
    }

    $remaining = Convert-UsageDecimal -Value (Get-UsageJsonProperty -Object $Object -Names @('remaining', 'remaining_amount'))
    if ($null -ne $remaining -and $null -ne $limit -and $limit -gt 0) {
        return [Math]::Max(0.0, [Math]::Min(100.0, [double]((1 - ($remaining / $limit)) * 100)))
    }

    return $null
}

function Get-UsageResetValue {
    param([AllowNull()][object]$Object)

    $value = Get-UsageJsonProperty -Object $Object -Names @(
        'resetsAt', 'resetAt', 'reset_at', 'resets_at',
        'resetTime', 'reset_time', 'reset'
    )
    if ($null -eq $value) {
        return $null
    }

    if ($value -isnot [string] -and $value -isnot [ValueType]) {
        $value = Get-UsageJsonProperty -Object $value -Names @('at', 'time', 'timestamp', 'value')
    }

    return Convert-UsageDateTime -Value $value
}

function Convert-UsageQuota {
    param(
        [AllowNull()][object]$Raw,
        [string]$Key
    )

    if ($null -eq $Raw) {
        return [pscustomobject]@{
            Key = $Key
            Available = $false
            UsagePercent = $null
            ResetAt = $null
            RawPresent = $false
        }
    }

    $rawObject = $Raw
    $percent = Get-UsagePercent -Object $rawObject -AllowNumericObject
    if ($null -eq $percent -and $Raw -isnot [ValueType] -and $Raw -isnot [string]) {
        foreach ($nestedName in @('usage', 'quota', 'limit', 'data')) {
            $nested = Get-UsageJsonProperty -Object $Raw -Names @($nestedName)
            $nestedPercent = Get-UsagePercent -Object $nested -AllowNumericObject
            if ($null -ne $nestedPercent) {
                $percent = $nestedPercent
                $rawObject = $nested
                break
            }
        }
    }

    $resetAt = Get-UsageResetValue -Object $Raw
    if ($null -eq $resetAt -and $rawObject -ne $Raw) {
        $resetAt = Get-UsageResetValue -Object $rawObject
    }

    [pscustomobject]@{
        Key = $Key
        Available = $null -ne $percent
        UsagePercent = if ($null -ne $percent) { [Math]::Round([double]$percent, 2) } else { $null }
        ResetAt = $resetAt
        RawPresent = $true
    }
}

function Get-UsageContainer {
    param([AllowNull()][object]$Data)

    if ($null -eq $Data) {
        return $null
    }

    foreach ($candidate in @(
        $Data,
        (Get-UsageJsonProperty -Object $Data -Names @('data')),
        (Get-UsageJsonProperty -Object $Data -Names @('result'))
    )) {
        if ($null -eq $candidate) {
            continue
        }

        foreach ($name in @('usage', 'quotas', 'limits', 'periods')) {
            $container = Get-UsageJsonProperty -Object $candidate -Names @($name)
            if ($null -ne $container) {
                return $container
            }
        }

        if (Test-UsageJsonProperty -Object $candidate -Names @('rolling', 'weekly', 'monthly', 'five_hour', 'fiveHour', '5_hour')) {
            return $candidate
        }
    }

    return $null
}

function Get-UsagePeriod {
    param(
        [AllowNull()][object]$Container,
        [string]$Period
    )

    $aliases = switch ($Period) {
        'rolling' { @('rolling', 'five_hour', 'fiveHour', '5_hour', 'fiveHourUsage', 'five_hour_usage', 'last_5_hours') }
        'weekly' { @('weekly', 'week', 'weekly_usage', 'week_usage') }
        'monthly' { @('monthly', 'month', 'monthly_usage', 'month_usage') }
        default { @($Period) }
    }

    return Get-UsageJsonProperty -Object $Container -Names $aliases
}

function Convert-OpenCodeUsageResponse {
    param([AllowNull()][object]$Data)

    $container = Get-UsageContainer -Data $Data
    if ($null -eq $container) {
        return [pscustomobject]@{
            Valid = $false
            Message = 'OpenCode usage response did not contain a recognized quota container.'
            Quotas = New-EmptyUsageQuotas
        }
    }

    $quotas = [ordered]@{}
    foreach ($period in @('rolling', 'weekly', 'monthly')) {
        $quotas[$period] = Convert-UsageQuota -Raw (Get-UsagePeriod -Container $container -Period $period) -Key $period
    }

    $availableCount = @($quotas.Values | Where-Object { $_.Available }).Count
    if ($availableCount -eq 0) {
        return [pscustomobject]@{
            Valid = $false
            Message = 'OpenCode usage response contained no usable quota percentages.'
            Quotas = [pscustomobject]$quotas
        }
    }

    return [pscustomobject]@{
        Valid = $true
        Message = $null
        Quotas = [pscustomobject]$quotas
    }
}

function Get-UsageReportRows {
    param([AllowNull()][object]$Data)

    $rows = Get-UsageJsonProperty -Object $Data -Names @('results', 'data', 'rows')
    if ($null -eq $rows) {
        return @()
    }

    return @($rows)
}

function Get-UsageEnvironmentValue {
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

function Get-UsageConfiguredEnvKey {
    param([string]$ConfigPath)

    if (-not (Test-Path -LiteralPath $ConfigPath -PathType Leaf)) {
        return 'OPENCODE_GO_API_KEY'
    }

    $content = [IO.File]::ReadAllText($ConfigPath)
    $providerMatch = [regex]::Match(
        $content,
        '(?ms)^\s*\[model_providers\.opencode_go\]\s*(?<body>.*?)(?=^\s*\[|\z)'
    )
    if ($providerMatch.Success) {
        $envMatch = [regex]::Match(
            $providerMatch.Groups['body'].Value,
            '(?m)^\s*env_key\s*=\s*"([^"]*)"'
        )
        if ($envMatch.Success -and -not [string]::IsNullOrWhiteSpace($envMatch.Groups[1].Value)) {
            return $envMatch.Groups[1].Value
        }
    }

    return 'OPENCODE_GO_API_KEY'
}

function Get-UsageApiKey {
    param([string]$ConfigPath)

    $configuredName = Get-UsageConfiguredEnvKey -ConfigPath $ConfigPath
    $key = Get-UsageEnvironmentValue -Name $configuredName
    if (-not [string]::IsNullOrWhiteSpace($key)) {
        return $key
    }

    foreach ($fallback in @('OPENCODE_GO_API_KEY', 'OPENCODE_API_KEY')) {
        if ($fallback -eq $configuredName) {
            continue
        }
        $key = Get-UsageEnvironmentValue -Name $fallback
        if (-not [string]::IsNullOrWhiteSpace($key)) {
            return $key
        }
    }

    return $null
}

function Get-UsageProviderFromConfig {
    param([string]$ConfigPath)

    if (-not (Test-Path -LiteralPath $ConfigPath -PathType Leaf)) {
        return 'openai'
    }

    $match = [regex]::Match(
        [IO.File]::ReadAllText($ConfigPath),
        '(?m)^\s*model_provider\s*=\s*"([^"]*)"'
    )
    if ($match.Success) {
        return $match.Groups[1].Value
    }

    return 'openai'
}

function New-UsageDiagnostic {
    param(
        [string]$Source,
        [int]$HttpStatus = 0,
        [string]$ErrorCode,
        [string]$Message,
        [datetime]$FetchedAt = (Get-Date),
        [int]$LatencyMs = 0
    )

    [pscustomobject]@{
        Source = $Source
        HttpStatus = $HttpStatus
        ErrorCode = $ErrorCode
        Message = $Message
        FetchedAt = $FetchedAt
        LatencyMs = $LatencyMs
    }
}

function Get-UsageExceptionText {
    param([AllowNull()][object]$Exception)

    $messages = @()
    $current = $Exception
    while ($null -ne $current) {
        if (-not [string]::IsNullOrWhiteSpace([string]$current.Message)) {
            $messages += [string]$current.Message
        }
        $current = $current.InnerException
    }

    return ($messages -join ' | ')
}

function Invoke-OpenCodeUsageJson {
    param(
        [Parameter(Mandatory = $true)][string]$Uri,
        [Parameter(Mandatory = $true)][string]$ApiKey,
        [ValidateRange(2, 60)][int]$TimeoutSec = 8
    )

    $watch = [Diagnostics.Stopwatch]::StartNew()
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

    try {
        $response = Invoke-WebRequest `
            -UseBasicParsing `
            -Uri $Uri `
            -Headers @{ Authorization = "Bearer $ApiKey"; Accept = 'application/json' } `
            -TimeoutSec $TimeoutSec

        $watch.Stop()
        $status = [int]$response.StatusCode
        if ($status -lt 200 -or $status -ge 300) {
            return [pscustomobject]@{
                Ok = $false
                Data = $null
                Diagnostic = New-UsageDiagnostic -Source $Uri -HttpStatus $status -ErrorCode ("http_$status") -Message ("OpenCode returned HTTP $status.") -LatencyMs ([int]$watch.ElapsedMilliseconds)
            }
        }

        try {
            $data = $response.Content | ConvertFrom-Json
        }
        catch {
            return [pscustomobject]@{
                Ok = $false
                Data = $null
                Diagnostic = New-UsageDiagnostic -Source $Uri -HttpStatus $status -ErrorCode 'invalid_json' -Message 'OpenCode returned invalid JSON.' -LatencyMs ([int]$watch.ElapsedMilliseconds)
            }
        }

        return [pscustomobject]@{
            Ok = $true
            Data = $data
            Diagnostic = New-UsageDiagnostic -Source $Uri -HttpStatus $status -ErrorCode $null -Message 'Request completed.' -LatencyMs ([int]$watch.ElapsedMilliseconds)
        }
    }
    catch [Net.WebException] {
        $watch.Stop()
        $status = 0
        if ($null -ne $_.Exception.Response) {
            try { $status = [int]$_.Exception.Response.StatusCode } catch { $status = 0 }
        }

        $exceptionText = Get-UsageExceptionText -Exception $_.Exception
        $code = 'network_error'
        $message = 'OpenCode usage request failed.'
        if ($status -eq 401 -or $status -eq 403) {
            $code = 'auth_required'
            $message = 'OpenCode rejected the current credentials.'
        }
        elseif ($status -eq 404) {
            $code = 'endpoint_unavailable'
            $message = 'The OpenCode usage endpoint was not found.'
        }
        elseif ($exceptionText -match '(?i)ssl|tls|certificate|secure channel|authentication|AcquireCredentialsHandle|SEC_E_NO_CREDENTIALS|安全包中没有可用的凭证|基础连接已经关闭') {
            $code = 'tls_error'
            $message = 'TLS connection to OpenCode could not be established.'
        }
        elseif ($exceptionText -match '(?i)timeout|timed out') {
            $code = 'timeout'
            $message = 'OpenCode usage request timed out.'
        }

        return [pscustomobject]@{
            Ok = $false
            Data = $null
            Diagnostic = New-UsageDiagnostic -Source $Uri -HttpStatus $status -ErrorCode $code -Message $message -LatencyMs ([int]$watch.ElapsedMilliseconds)
        }
    }
    catch {
        $watch.Stop()
        $exceptionText = Get-UsageExceptionText -Exception $_.Exception
        $code = if ($exceptionText -match '(?i)ssl|tls|certificate|secure channel|AcquireCredentialsHandle|SEC_E_NO_CREDENTIALS|安全包中没有可用的凭证|基础连接已经关闭') { 'tls_error' } else { 'network_error' }
        $message = if ($code -eq 'tls_error') { 'TLS connection to OpenCode could not be established.' } else { 'OpenCode usage request failed.' }
        return [pscustomobject]@{
            Ok = $false
            Data = $null
            Diagnostic = New-UsageDiagnostic -Source $Uri -ErrorCode $code -Message $message -LatencyMs ([int]$watch.ElapsedMilliseconds)
        }
    }
}

function Invoke-OpenCodeUsageWithRetry {
    param(
        [Parameter(Mandatory = $true)][string]$Uri,
        [Parameter(Mandatory = $true)][string]$ApiKey,
        [int]$RetryCount = 1,
        [int]$TimeoutSec = 8
    )

    $attempt = 0
    $result = $null
    while ($attempt -le $RetryCount) {
        $result = Invoke-OpenCodeUsageJson -Uri $Uri -ApiKey $ApiKey -TimeoutSec $TimeoutSec
        if ($result.Ok) {
            return $result
        }

        if ($result.Diagnostic.ErrorCode -in @('auth_required', 'endpoint_unavailable', 'invalid_json')) {
            return $result
        }

        if ($attempt -lt $RetryCount) {
            Start-Sleep -Milliseconds 250
        }
        $attempt++
    }

    return $result
}

function New-UsageSnapshot {
    param(
        [string]$State,
        [object]$Quotas,
        [object]$Account,
        [object]$Diagnostics,
        [string]$Message,
        [string]$Detail,
        [object]$PreviousSnapshot
    )

    $isStale = $State -eq 'stale'
    [pscustomobject]@{
        State = $State
        Quotas = $Quotas
        RollingUsage = $Quotas.Rolling
        WeeklyUsage = $Quotas.Weekly
        MonthlyUsage = $Quotas.Monthly
        Balance = $Account.Balance
        TotalUsed = $Account.TotalUsed
        InputTokens = $Account.InputTokens
        OutputTokens = $Account.OutputTokens
        ReasoningTokens = $Account.ReasoningTokens
        CacheTokens = $Account.CacheTokens
        TotalTokens = $Account.TotalTokens
        Account = $Account
        Diagnostics = $Diagnostics
        UpdatedAt = if ($isStale -and $null -ne $PreviousSnapshot) { $PreviousSnapshot.UpdatedAt } else { Get-Date }
        FetchedAt = Get-Date
        Message = $Message
        Detail = $Detail
        IsStale = $isStale
    }
}

function New-EmptyUsageQuotas {
    [pscustomobject]@{
        Rolling = Convert-UsageQuota -Raw $null -Key 'rolling'
        Weekly = Convert-UsageQuota -Raw $null -Key 'weekly'
        Monthly = Convert-UsageQuota -Raw $null -Key 'monthly'
    }
}

function New-EmptyUsageAccount {
    [pscustomobject]@{
        Balance = $null
        TotalUsed = $null
        InputTokens = $null
        OutputTokens = $null
        ReasoningTokens = $null
        CacheTokens = $null
        TotalTokens = $null
    }
}

function New-StaleUsageSnapshot {
    param(
        [Parameter(Mandatory = $true)][object]$PreviousSnapshot,
        [Parameter(Mandatory = $true)][object]$Diagnostic
    )

    New-UsageSnapshot `
        -State 'stale' `
        -Quotas $PreviousSnapshot.Quotas `
        -Account $PreviousSnapshot.Account `
        -Diagnostics $Diagnostic `
        -Message 'Showing last known usage.' `
        -Detail ("{0} Last successful update: {1}." -f $Diagnostic.Message, ([datetime]$PreviousSnapshot.UpdatedAt).ToString('yyyy-MM-dd HH:mm:ss')) `
        -PreviousSnapshot $PreviousSnapshot
}

function Get-CodexProviderSwitcherExecutable {
    $configured = Get-UsageEnvironmentValue -Name 'CODEX_PROVIDER_SWITCHER_EXE'
    $candidates = @()
    if (-not [string]::IsNullOrWhiteSpace($configured)) { $candidates += $configured }
    $candidates += @(
        (Join-Path $PSScriptRoot '..\..\..\..\..\..\CodexProviderSwitcher.exe'),
        (Join-Path $PSScriptRoot '..\..\..\..\app\CodexProviderSwitcher.App\bin\Release\net8.0-windows10.0.17763.0\win-x64\CodexProviderSwitcher.exe'),
        (Join-Path $PSScriptRoot '..\..\..\..\..\..\app\CodexProviderSwitcher.App\bin\Release\net8.0-windows10.0.17763.0\win-x64\CodexProviderSwitcher.exe')
    )
    try { $command = Get-Command 'CodexProviderSwitcher.exe' -ErrorAction SilentlyContinue; if ($null -ne $command) { $candidates += $command.Source } } catch { }
    foreach ($candidate in $candidates) {
        if (-not [string]::IsNullOrWhiteSpace($candidate)) {
            $resolved = if ([System.IO.Path]::IsPathRooted($candidate)) { $candidate } else { [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot $candidate)) }
            if (Test-Path -LiteralPath $resolved -PathType Leaf) { return $resolved }
            if (Test-Path -LiteralPath $candidate -PathType Leaf) { return $candidate }
        }
    }
    return $null
}

function Convert-CodexProviderSwitcherSnapshot {
    param([Parameter(Mandatory = $true)][object]$Snapshot)

    $quotas = [pscustomobject]@{
        Rolling = $Snapshot.Quotas.Rolling
        Weekly = $Snapshot.Quotas.Weekly
        Monthly = $Snapshot.Quotas.Monthly
    }
    $account = [pscustomobject]@{
        Balance = $Snapshot.Balance
        TotalUsed = $Snapshot.TotalCost
        InputTokens = $Snapshot.Tokens.Input
        OutputTokens = $Snapshot.Tokens.Output
        ReasoningTokens = $Snapshot.Tokens.Reasoning
        CacheTokens = $Snapshot.Tokens.Cache
        TotalTokens = $Snapshot.Tokens.Total
    }
    [pscustomobject]@{
        State = $Snapshot.State
        Quotas = $quotas
        RollingUsage = $quotas.Rolling
        WeeklyUsage = $quotas.Weekly
        MonthlyUsage = $quotas.Monthly
        Balance = $account.Balance
        TotalUsed = $account.TotalUsed
        InputTokens = $account.InputTokens
        OutputTokens = $account.OutputTokens
        ReasoningTokens = $account.ReasoningTokens
        CacheTokens = $account.CacheTokens
        TotalTokens = $account.TotalTokens
        Account = $account
        Diagnostics = @($Snapshot.Diagnostics)
        UpdatedAt = $Snapshot.UpdatedAt
        FetchedAt = $Snapshot.RetrievedAt
        Message = $Snapshot.Message
        Detail = $Snapshot.Detail
        IsStale = [bool]$Snapshot.IsStale
    }
}

function Invoke-CodexProviderSwitcherUsageJson {
    $executable = Get-CodexProviderSwitcherExecutable
    if ([string]::IsNullOrWhiteSpace($executable)) { return $null }
    try {
        $json = (& $executable '--usage-json' 2>$null | Out-String).Trim()
        if ([string]::IsNullOrWhiteSpace($json)) { return $null }
        return Convert-CodexProviderSwitcherSnapshot -Snapshot ($json | ConvertFrom-Json)
    }
    catch { return $null }
}

function Get-OpenCodeUsageSnapshot {
    param(
        [Parameter(Mandatory = $true)][string]$ConfigPath,
        [string]$Provider = (Get-UsageProviderFromConfig -ConfigPath $ConfigPath),
        [object]$PreviousSnapshot,
        [int]$RetryCount = 1,
        [int]$TimeoutSec = 8
    )

    if ($Provider -ne 'opencode_go') {
        return New-UsageSnapshot `
            -State 'inactive' `
            -Quotas (New-EmptyUsageQuotas) `
            -Account (New-EmptyUsageAccount) `
            -Diagnostics (New-UsageDiagnostic -Source 'config.toml' -ErrorCode 'inactive' -Message 'OpenCode Go is not the active provider.') `
            -Message 'OpenCode Go is inactive.' `
            -Detail 'The usage widget is only active for OpenCode Go.'
    }

    $apiKey = Get-UsageApiKey -ConfigPath $ConfigPath
    if ([string]::IsNullOrWhiteSpace($apiKey)) {
        $diagnostic = New-UsageDiagnostic -Source 'environment' -ErrorCode 'auth_required' -Message 'OPENCODE_GO_API_KEY is not configured.'
        if ($null -ne $PreviousSnapshot) {
            return New-StaleUsageSnapshot -PreviousSnapshot $PreviousSnapshot -Diagnostic $diagnostic
        }
        return New-UsageSnapshot -State 'auth_required' -Quotas (New-EmptyUsageQuotas) -Account (New-EmptyUsageAccount) -Diagnostics $diagnostic -Message 'Authentication required.' -Detail 'Set OPENCODE_GO_API_KEY, then click Refresh.'
    }

    $cliSnapshot = Invoke-CodexProviderSwitcherUsageJson
    if ($null -ne $cliSnapshot) { return $cliSnapshot }

    $usageResult = Invoke-OpenCodeUsageWithRetry -Uri $script:OpenCodeUsageEndpoint -ApiKey $apiKey -RetryCount $RetryCount -TimeoutSec $TimeoutSec
    if (-not $usageResult.Ok) {
        if ($null -ne $PreviousSnapshot -and $PreviousSnapshot.State -in @('ready', 'stale')) {
            return New-StaleUsageSnapshot -PreviousSnapshot $PreviousSnapshot -Diagnostic $usageResult.Diagnostic
        }

        $state = switch ($usageResult.Diagnostic.ErrorCode) {
            'auth_required' { 'auth_required' }
            'tls_error' { 'tls_error' }
            'endpoint_unavailable' { 'endpoint_unavailable' }
            'invalid_json' { 'schema_error' }
            default { 'network_error' }
        }
        $detail = switch ($state) {
            'auth_required' { 'Set OPENCODE_GO_API_KEY or sign in at Open Dashboard, then click Refresh.' }
            'tls_error' { 'Check Windows certificate trust, system time, proxy, or VPN. Certificate validation is not bypassed.' }
            'endpoint_unavailable' { 'The official usage endpoint returned 404. Check Open Dashboard for service changes.' }
            'schema_error' { 'The response format is not recognized. Open Dashboard to verify the current quota page.' }
            default { 'Check the network or proxy, then click Refresh.' }
        }
        return New-UsageSnapshot -State $state -Quotas (New-EmptyUsageQuotas) -Account (New-EmptyUsageAccount) -Diagnostics $usageResult.Diagnostic -Message $usageResult.Diagnostic.Message -Detail $detail
    }

    $normalized = Convert-OpenCodeUsageResponse -Data $usageResult.Data
    if (-not $normalized.Valid) {
        $diagnostic = New-UsageDiagnostic -Source $usageResult.Diagnostic.Source -HttpStatus $usageResult.Diagnostic.HttpStatus -ErrorCode 'schema_error' -Message $normalized.Message -FetchedAt $usageResult.Diagnostic.FetchedAt -LatencyMs $usageResult.Diagnostic.LatencyMs
        if ($null -ne $PreviousSnapshot -and $PreviousSnapshot.State -in @('ready', 'stale')) {
            return New-StaleUsageSnapshot -PreviousSnapshot $PreviousSnapshot -Diagnostic $diagnostic
        }
        return New-UsageSnapshot -State 'schema_error' -Quotas $normalized.Quotas -Account (New-EmptyUsageAccount) -Diagnostics $diagnostic -Message 'OpenCode response format changed.' -Detail 'No quota values were accepted. Open Dashboard for verification.'
    }

    $account = New-EmptyUsageAccount
    $accountDiagnostics = @()
    $creditsResult = $null
    foreach ($creditsUri in $script:OpenCodeCreditsEndpoints) {
        $creditsResult = Invoke-OpenCodeUsageWithRetry -Uri $creditsUri -ApiKey $apiKey -RetryCount 0 -TimeoutSec $TimeoutSec
        if ($creditsResult.Ok) { break }
    }
    if ($null -ne $creditsResult -and $creditsResult.Ok) {
        $account.Balance = Convert-UsageDecimal (Get-UsageJsonProperty -Object $creditsResult.Data -Names @('balance', 'credit_balance'))
        $account.TotalUsed = Convert-UsageDecimal (Get-UsageJsonProperty -Object $creditsResult.Data -Names @('total_used', 'totalUsed', 'spent'))
    }
    elseif ($null -ne $creditsResult) {
        $accountDiagnostics += $creditsResult.Diagnostic
    }

    $now = Get-Date
    $start = (Get-Date -Year $now.Year -Month $now.Month -Day 1 -Hour 0 -Minute 0 -Second 0).ToString('yyyy-MM-dd', [Globalization.CultureInfo]::InvariantCulture)
    $end = $now.AddDays(1).ToString('yyyy-MM-dd', [Globalization.CultureInfo]::InvariantCulture)
    $query = "start_date=$start&end_date=$end&group_by=model"
    $reportResult = $null
    foreach ($reportBase in $script:OpenCodeReportEndpoints) {
        $reportResult = Invoke-OpenCodeUsageWithRetry -Uri ("{0}?{1}" -f $reportBase, $query) -ApiKey $apiKey -RetryCount 0 -TimeoutSec $TimeoutSec
        if ($reportResult.Ok) { break }
    }
    if ($null -ne $reportResult -and $reportResult.Ok) {
        $input = [decimal]0
        $output = [decimal]0
        $reasoning = [decimal]0
        $cache = [decimal]0
        $cost = [decimal]0
        foreach ($row in Get-UsageReportRows -Data $reportResult.Data) {
            $input += if ($null -ne (Convert-UsageDecimal (Get-UsageJsonProperty -Object $row -Names @('input_tokens', 'inputTokens')))) { Convert-UsageDecimal (Get-UsageJsonProperty -Object $row -Names @('input_tokens', 'inputTokens')) } else { 0 }
            $output += if ($null -ne (Convert-UsageDecimal (Get-UsageJsonProperty -Object $row -Names @('output_tokens', 'outputTokens')))) { Convert-UsageDecimal (Get-UsageJsonProperty -Object $row -Names @('output_tokens', 'outputTokens')) } else { 0 }
            $reasoning += if ($null -ne (Convert-UsageDecimal (Get-UsageJsonProperty -Object $row -Names @('reasoning_tokens', 'reasoningTokens')))) { Convert-UsageDecimal (Get-UsageJsonProperty -Object $row -Names @('reasoning_tokens', 'reasoningTokens')) } else { 0 }
            $cache += if ($null -ne (Convert-UsageDecimal (Get-UsageJsonProperty -Object $row -Names @('cached_input_tokens', 'cachedInputTokens')))) { Convert-UsageDecimal (Get-UsageJsonProperty -Object $row -Names @('cached_input_tokens', 'cachedInputTokens')) } else { 0 }
            $cache += if ($null -ne (Convert-UsageDecimal (Get-UsageJsonProperty -Object $row -Names @('cache_creation_input_tokens', 'cacheCreationInputTokens')))) { Convert-UsageDecimal (Get-UsageJsonProperty -Object $row -Names @('cache_creation_input_tokens', 'cacheCreationInputTokens')) } else { 0 }
            $costValue = Convert-UsageDecimal (Get-UsageJsonProperty -Object $row -Names @('total_cost', 'totalCost', 'cost'))
            if ($null -ne $costValue) { $cost += $costValue }
        }
        $account.InputTokens = $input
        $account.OutputTokens = $output
        $account.ReasoningTokens = $reasoning
        $account.CacheTokens = $cache
        $account.TotalTokens = $input + $output + $reasoning
        if ($null -eq $account.TotalUsed) { $account.TotalUsed = $cost }
    }
    elseif ($null -ne $reportResult) {
        $accountDiagnostics += $reportResult.Diagnostic
    }

    $detail = if ($accountDiagnostics.Count -gt 0) { 'Quota is live. Some account details are unavailable.' } else { 'Rolling, weekly, and monthly limits are live.' }
    New-UsageSnapshot `
        -State 'ready' `
        -Quotas $normalized.Quotas `
        -Account $account `
        -Diagnostics $usageResult.Diagnostic `
        -Message 'Live Go quota data.' `
        -Detail $detail
}
