#Requires -Version 5.1

$corePath = Join-Path $PSScriptRoot '..\skills\codex-provider-switcher\scripts\opencode-usage-core.ps1'
. $corePath

Describe 'OpenCode usage response normalization' {
    It 'normalizes canonical rolling, weekly, and monthly quotas' {
        $path = Join-Path $PSScriptRoot 'fixtures\usage-canonical.json'
        $data = Get-Content -LiteralPath $path -Raw | ConvertFrom-Json
        $result = Convert-OpenCodeUsageResponse -Data $data

        $result.Valid | Should Be $true
        $result.Quotas.rolling.Available | Should Be $true
        $result.Quotas.rolling.UsagePercent | Should Be 12.5
        $result.Quotas.weekly.UsagePercent | Should Be 48
        $result.Quotas.monthly.UsagePercent | Should Be 91
        ($null -ne $result.Quotas.rolling.ResetAt) | Should Be $true
    }

    It 'normalizes wrapped data and alias fields' {
        $path = Join-Path $PSScriptRoot 'fixtures\usage-wrapped-aliases.json'
        $data = Get-Content -LiteralPath $path -Raw | ConvertFrom-Json
        $result = Convert-OpenCodeUsageResponse -Data $data

        $result.Valid | Should Be $true
        $result.Quotas.rolling.UsagePercent | Should Be 25
        $result.Quotas.weekly.UsagePercent | Should Be 70
        $result.Quotas.monthly.UsagePercent | Should Be 6.25
    }

    It 'rejects a response without usable quota data' {
        $path = Join-Path $PSScriptRoot 'fixtures\usage-invalid.json'
        $data = Get-Content -LiteralPath $path -Raw | ConvertFrom-Json
        $result = Convert-OpenCodeUsageResponse -Data $data

        $result.Valid | Should Be $false
        $result.Message | Should Match 'recognized quota container'
        $result.Quotas.Rolling.Available | Should Be $false
    }
}

Describe 'OpenCode usage value conversion' {
    It 'clamps percentages without converting missing values into zero' {
        (Get-UsagePercent -Object ([pscustomobject]@{ percent = 130 })) | Should Be 100
        (Get-UsagePercent -Object ([pscustomobject]@{ percent = -4 })) | Should Be 0
        ($null -eq (Get-UsagePercent -Object ([pscustomobject]@{ percent = 'not-a-number' }))) | Should Be $true
    }

    It 'calculates usage from used and limit or remaining and limit' {
        (Get-UsagePercent -Object ([pscustomobject]@{ used = 25; limit = 100 })) | Should Be 25
        (Get-UsagePercent -Object ([pscustomobject]@{ remaining = 30; limit = 100 })) | Should Be 70
    }

    It 'accepts ISO and Unix reset values' {
        ($null -ne (Convert-UsageDateTime -Value '2026-08-19T06:00:00Z')) | Should Be $true
        ($null -ne (Convert-UsageDateTime -Value 1787140800)) | Should Be $true
        ($null -ne (Convert-UsageDateTime -Value 1787140800000)) | Should Be $true
        (Convert-UsageDateTime -Value 'not-a-date') | Should Be $null
    }
}

Describe 'OpenCode usage snapshots' {
    It 'represents missing authentication explicitly' {
        $diagnostic = New-UsageDiagnostic -Source 'environment' -ErrorCode 'auth_required' -Message 'OPENCODE_GO_API_KEY is not configured.'
        $snapshot = New-UsageSnapshot -State 'auth_required' -Quotas (New-EmptyUsageQuotas) -Account (New-EmptyUsageAccount) -Diagnostics $diagnostic -Message 'Authentication required.' -Detail 'Set the key, then refresh.'

        $snapshot.State | Should Be 'auth_required'
        $snapshot.RollingUsage.Available | Should Be $false
        $snapshot.Diagnostics.ErrorCode | Should Be 'auth_required'
    }

    It 'retains the last known values while marking a failed refresh stale' {
        $quotas = [pscustomobject]@{
            Rolling = [pscustomobject]@{ Available = $true; UsagePercent = 20; ResetAt = (Get-Date).AddHours(1) }
            Weekly = [pscustomobject]@{ Available = $true; UsagePercent = 30; ResetAt = (Get-Date).AddDays(1) }
            Monthly = [pscustomobject]@{ Available = $true; UsagePercent = 40; ResetAt = (Get-Date).AddDays(10) }
        }
        $account = New-EmptyUsageAccount
        $previous = New-UsageSnapshot -State 'ready' -Quotas $quotas -Account $account -Diagnostics (New-UsageDiagnostic -Source 'fixture' -Message 'ok') -Message 'Live' -Detail 'Fixture'
        $diagnostic = New-UsageDiagnostic -Source 'fixture' -ErrorCode 'tls_error' -Message 'TLS connection failed.'
        $stale = New-StaleUsageSnapshot -PreviousSnapshot $previous -Diagnostic $diagnostic

        $stale.State | Should Be 'stale'
        $stale.IsStale | Should Be $true
        $stale.RollingUsage.UsagePercent | Should Be 20
        $stale.Diagnostics.ErrorCode | Should Be 'tls_error'
        $stale.Detail | Should Match 'Last successful update'
    }

    It 'keeps account details optional' {
        $snapshot = New-UsageSnapshot -State 'ready' -Quotas (New-EmptyUsageQuotas) -Account (New-EmptyUsageAccount) -Diagnostics (New-UsageDiagnostic -Source 'fixture' -Message 'ok') -Message 'Live' -Detail 'Quota is live.'
        $snapshot.Balance | Should Be $null
        $snapshot.TotalTokens | Should Be $null
    }

    It 'does not include a credential in diagnostic output' {
        $diagnostic = New-UsageDiagnostic -Source 'fixture' -ErrorCode 'network_error' -Message 'Request failed.'
        ($diagnostic | ConvertTo-Json -Depth 4) | Should Not Match 'OPENCODE_GO_API_KEY'
    }
}

Describe 'OpenCode transport diagnostics' {
    It 'retains Schannel inner errors so credential-handshake failures are classified as TLS' {
        $inner = New-Object System.Exception('SEC_E_NO_CREDENTIALS')
        $outer = New-Object System.Exception('The underlying connection was closed.', $inner)
        $text = Get-UsageExceptionText -Exception $outer

        $text | Should Match 'SEC_E_NO_CREDENTIALS'
        $text | Should Match 'connection was closed'
    }
}

Describe 'PowerShell syntax' {
    It 'parses all project PowerShell scripts' {
        $root = Split-Path -Parent $PSScriptRoot
        $files = Get-ChildItem -LiteralPath (Join-Path $root 'skills\codex-provider-switcher\scripts') -Filter '*.ps1'
        foreach ($file in $files) {
            $tokens = $null
            $errors = $null
            [System.Management.Automation.Language.Parser]::ParseFile($file.FullName, [ref]$tokens, [ref]$errors) | Out-Null
            $errors.Count | Should Be 0
        }
    }
}
