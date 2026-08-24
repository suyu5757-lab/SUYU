#Requires -Version 5.1

[CmdletBinding()]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;

public static class CodexDpiHelper
{
    [DllImport("shcore.dll")]
    public static extern int SetProcessDpiAwareness(int value);

    [DllImport("user32.dll")]
    public static extern bool SetProcessDPIAware();
}
"@

try {
    $dpiResult = [CodexDpiHelper]::SetProcessDpiAwareness(2)
    if ($dpiResult -ne 0) {
        [void][CodexDpiHelper]::SetProcessDPIAware()
    }
}
catch {
    try {
        [void][CodexDpiHelper]::SetProcessDPIAware()
    }
    catch {
        # Keep the UI usable on systems where DPI APIs are unavailable.
    }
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

function Get-ConfigPath {
    $codexHome = Get-EnvironmentValue -Name 'CODEX_HOME'
    if ([string]::IsNullOrWhiteSpace($codexHome)) {
        $codexHome = Join-Path ([Environment]::GetFolderPath('UserProfile')) '.codex'
    }

    return Join-Path $codexHome 'config.toml'
}

function Get-CurrentProvider {
    param([string]$Path)

    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) {
        throw "Codex config.toml not found: $Path"
    }

    $content = [IO.File]::ReadAllText($Path)
    $match = [regex]::Match($content, '(?m)^[ \t]*model_provider[ \t]*=[ \t]*"([^"]*)"')
    if ($match.Success) {
        return $match.Groups[1].Value
    }

    return 'openai'
}

function Get-CurrentModel {
    param([string]$Path)

    $content = [IO.File]::ReadAllText($Path)
    $match = [regex]::Match($content, '(?m)^[ \t]*model[ \t]*=[ \t]*"([^"]*)"')
    if ($match.Success) {
        return $match.Groups[1].Value
    }

    return 'gpt-5.6-sol'
}

function Get-GoModelCatalog {
    $officialModels = @(
        [pscustomobject]@{ Id = 'gpt-5.6-luna'; Name = 'GPT 5.6 Luna (Responses)' }
        [pscustomobject]@{ Id = 'grok-4.5'; Name = 'Grok 4.5 (Responses)' }
    )

    $models = New-Object System.Collections.ArrayList
    foreach ($model in $officialModels) {
        [void]$models.Add($model)
    }

    $apiKey = Get-EnvironmentValue -Name 'OPENCODE_GO_API_KEY'
    if (-not [string]::IsNullOrWhiteSpace($apiKey)) {
        try {
            [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
            $response = Invoke-RestMethod `
                -Uri 'https://opencode.ai/zen/go/v1/models' `
                -Headers @{ Authorization = "Bearer $apiKey" } `
                -TimeoutSec 10

            $rows = @()
            if ($null -ne $response.PSObject.Properties['data']) {
                $rows = @($response.data)
            }
            elseif ($null -ne $response.PSObject.Properties['models']) {
                $rows = @($response.models)
            }

            foreach ($row in $rows) {
                $id = [string]$row.id
                if ([string]::IsNullOrWhiteSpace($id)) {
                    continue
                }

                $exists = $false
                foreach ($model in $models) {
                    if ($model.Id -eq $id) {
                        $exists = $true
                        break
                    }
                }

                if (-not $exists) {
                    [void]$models.Add([pscustomobject]@{ Id = $id; Name = $id })
                }
            }
        }
        catch {
            # Keep the official fallback catalog when the model endpoint is unavailable.
        }
    }

    return @($models)
}

function Set-ModelSelection {
    param([string]$Model)

    for ($index = 0; $index -lt $modelCombo.Items.Count; $index++) {
        if ($modelCombo.Items[$index].Id -eq $Model) {
            $modelCombo.SelectedIndex = $index
            return
        }
    }

    if (-not [string]::IsNullOrWhiteSpace($Model)) {
        $fallback = [pscustomobject]@{ Id = $Model; Name = "$Model (configured)" }
        [void]$modelCombo.Items.Add($fallback)
        $modelCombo.SelectedIndex = $modelCombo.Items.Count - 1
        return
    }

    if ($modelCombo.Items.Count -gt 0) {
        $modelCombo.SelectedIndex = 0
        return
    }

    throw 'No OpenCode Go models are available. Enter a model ID in Manage Providers or check the Go API key.'
}

function Get-SelectedModelId {
    if ($null -eq $modelCombo.SelectedItem) {
        throw 'Please select an OpenCode Go model.'
    }

    return [string]$modelCombo.SelectedItem.Id
}

function Set-ButtonStyle {
    param(
        [System.Windows.Forms.RadioButton]$Button,
        [bool]$Active
    )

    if ($Active) {
        $Button.BackColor = $colors.Accent
        $Button.ForeColor = $colors.White
        $Button.FlatAppearance.BorderColor = $colors.Accent
        $Button.FlatAppearance.MouseOverBackColor = $colors.AccentHover
        $Button.FlatAppearance.MouseDownBackColor = $colors.AccentPressed
    }
    else {
        $Button.BackColor = $colors.Card
        $Button.ForeColor = $colors.Text
        $Button.FlatAppearance.BorderColor = $colors.Border
        $Button.FlatAppearance.MouseOverBackColor = $colors.Hover
        $Button.FlatAppearance.MouseDownBackColor = $colors.Border
    }
}

function Update-VisualState {
    param(
        [string]$Provider,
        [string]$Model,
        [bool]$Pending = $false
    )

    $isOpenAi = $Provider -eq 'openai'
    $isOpenCodeGo = $Provider -eq 'opencode_go'
    $openAiButton.Checked = $isOpenAi
    $openCodeButton.Checked = $isOpenCodeGo

    Set-ButtonStyle -Button $openAiButton -Active $isOpenAi
    Set-ButtonStyle -Button $openCodeButton -Active $isOpenCodeGo

    $modelCombo.Enabled = $isOpenCodeGo
    $applyButton.Enabled = $isOpenAi -or $isOpenCodeGo
    $modelLabel.ForeColor = if ($isOpenAi) { $colors.Muted } else { $colors.Text }
    $modelMeta.ForeColor = if ($isOpenAi) { $colors.Muted } else { $colors.Accent }
    $statusModel = $Model
    if ($isOpenCodeGo) {
        Set-ModelSelection -Model $Model
        $statusModel = [string]$modelCombo.SelectedItem.Id
    }
    else {
        $modelCombo.SelectedIndex = -1
    }

    if ($isOpenAi) {
        $statusValue.Text = "OpenAI / ChatGPT  -  Model: $statusModel"
    }
    else {
        if ($isOpenCodeGo) {
            $statusValue.Text = "OpenCode Go  -  Model: $statusModel"
        }
        else {
            $statusValue.Text = "$Provider  -  Model: $statusModel"
        }
    }

    if (-not $isOpenAi -and -not $isOpenCodeGo) {
        $modelLabel.Text = 'MODEL SWITCHING'
        $modelMeta.Text = 'OpenCode Go only'
        $notice.Text = 'This provider is configured in Manage Providers. Model switching is limited to OpenCode Go.'
        $notice.ForeColor = $colors.Muted
    }
    else {
        $modelLabel.Text = 'OPENCODE GO MODEL'
    }

    $statusCaption.Text = if ($Pending) { 'PENDING CONFIGURATION' } else { 'ACTIVE CONFIGURATION' }
}

function Show-PendingProvider {
    param([string]$Provider)

    $model = 'gpt-5.6-sol'
    if ($Provider -eq 'opencode_go' -and $null -ne $modelCombo.SelectedItem) {
        $model = [string]$modelCombo.SelectedItem.Id
    }

    Update-VisualState -Provider $Provider -Model $model -Pending $true
    $notice.Text = 'Pending changes. Click Apply to save.'
    $notice.ForeColor = $colors.Accent
}

function Apply-ProviderFromUi {
    $provider = if ($openCodeButton.Checked) { 'opencode_go' } else { 'openai' }

    try {
        $openAiButton.Enabled = $false
        $openCodeButton.Enabled = $false
        $modelCombo.Enabled = $false
        $applyButton.Enabled = $false
        $notice.Text = 'Saving configuration...'
        $notice.ForeColor = $colors.Accent
        $form.Refresh()

        $arguments = @(
            '-NoProfile',
            '-ExecutionPolicy',
            'Bypass',
            '-File',
            ('"{0}"' -f $switchScript),
            '-Provider',
            $provider,
            '-Reasoning',
            'max'
        )
        if ($provider -eq 'opencode_go') {
            $arguments += @('-Model', (Get-SelectedModelId))
        }

        $stdoutPath = [IO.Path]::GetTempFileName()
        $stderrPath = [IO.Path]::GetTempFileName()
        try {
            $process = Start-Process `
                -FilePath 'powershell.exe' `
                -ArgumentList $arguments `
                -RedirectStandardOutput $stdoutPath `
                -RedirectStandardError $stderrPath `
                -WindowStyle Hidden `
                -Wait `
                -PassThru

            $stdout = [IO.File]::ReadAllText($stdoutPath).Trim()
            $stderr = [IO.File]::ReadAllText($stderrPath).Trim()
            if ($process.ExitCode -ne 0) {
                $detail = if (-not [string]::IsNullOrWhiteSpace($stderr)) { $stderr } elseif (-not [string]::IsNullOrWhiteSpace($stdout)) { $stdout } else { "switch-provider.ps1 exited with code $($process.ExitCode)." }
                throw $detail
            }
        }
        finally {
            if (Test-Path -LiteralPath $stdoutPath) {
                Remove-Item -LiteralPath $stdoutPath -Force
            }
            if (Test-Path -LiteralPath $stderrPath) {
                Remove-Item -LiteralPath $stderrPath -Force
            }
        }

        Update-VisualState -Provider $provider -Model (Get-CurrentModel -Path $configPath)
        $notice.Text = 'Applied. Restart Codex; launch the usage widget separately.'
        $notice.ForeColor = $colors.Accent

        $script:closeTimer = New-Object System.Windows.Forms.Timer
        $script:closeTimer.Interval = 700
        $script:closeTimer.Add_Tick({
            $script:closeTimer.Stop()
            $form.Close()
        })
        $script:closeTimer.Start()
    }
    catch {
        [System.Windows.Forms.MessageBox]::Show(
            $form,
            $_.Exception.Message,
            'Switch failed',
            [System.Windows.Forms.MessageBoxButtons]::OK,
            [System.Windows.Forms.MessageBoxIcon]::Error
        ) | Out-Null

        Update-VisualState `
            -Provider (Get-CurrentProvider -Path $configPath) `
            -Model (Get-CurrentModel -Path $configPath) `
            -Pending $false
        $notice.Text = 'No changes were saved.'
        $notice.ForeColor = $colors.Danger
    }
    finally {
        $openAiButton.Enabled = $true
        $openCodeButton.Enabled = $true
        $modelCombo.Enabled = $openCodeButton.Checked
        $applyButton.Enabled = $openAiButton.Checked -or $openCodeButton.Checked
        $applyButton.Enabled = $true
    }
}

$colors = @{
    Background = [System.Drawing.Color]::FromArgb(246, 248, 252)
    Header = [System.Drawing.Color]::FromArgb(28, 39, 61)
    Card = [System.Drawing.Color]::White
    Text = [System.Drawing.Color]::FromArgb(32, 42, 58)
    Muted = [System.Drawing.Color]::FromArgb(112, 123, 141)
    Border = [System.Drawing.Color]::FromArgb(214, 221, 232)
    Hover = [System.Drawing.Color]::FromArgb(239, 244, 251)
    Accent = [System.Drawing.Color]::FromArgb(42, 112, 232)
    AccentHover = [System.Drawing.Color]::FromArgb(58, 126, 239)
    AccentPressed = [System.Drawing.Color]::FromArgb(31, 94, 203)
    White = [System.Drawing.Color]::White
    Danger = [System.Drawing.Color]::FromArgb(190, 61, 67)
}

$configPath = Get-ConfigPath
$switchScript = Join-Path $PSScriptRoot 'switch-provider.ps1'
$providerManagerScript = Join-Path $PSScriptRoot 'provider-manager-ui.ps1'
if (-not (Test-Path -LiteralPath $switchScript -PathType Leaf)) {
    throw "Switch script not found: $switchScript"
}
if (-not (Test-Path -LiteralPath $providerManagerScript -PathType Leaf)) {
    throw "Provider manager script not found: $providerManagerScript"
}

$form = New-Object System.Windows.Forms.Form
$form.Text = 'Codex Provider Switcher'
$form.StartPosition = 'CenterScreen'
$form.FormBorderStyle = [System.Windows.Forms.FormBorderStyle]::FixedDialog
$form.MaximizeBox = $false
$form.MinimizeBox = $false
$form.ShowInTaskbar = $true
$form.AutoScaleMode = [System.Windows.Forms.AutoScaleMode]::Dpi
$form.ClientSize = New-Object System.Drawing.Size(620, 470)
$form.BackColor = $colors.Background
$form.Font = New-Object System.Drawing.Font('Segoe UI', 10)

$header = New-Object System.Windows.Forms.Panel
$header.Location = New-Object System.Drawing.Point(0, 0)
$header.Size = New-Object System.Drawing.Size(620, 100)
$header.BackColor = $colors.Header
$form.Controls.Add($header)

$mark = New-Object System.Windows.Forms.Label
$mark.Text = 'C'
$mark.Font = New-Object System.Drawing.Font('Segoe UI', 19, [System.Drawing.FontStyle]::Bold)
$mark.ForeColor = $colors.White
$mark.BackColor = $colors.Accent
$mark.TextAlign = [System.Drawing.ContentAlignment]::MiddleCenter
$mark.Location = New-Object System.Drawing.Point(24, 20)
$mark.Size = New-Object System.Drawing.Size(48, 48)
$header.Controls.Add($mark)

$title = New-Object System.Windows.Forms.Label
$title.Text = 'Codex Provider Switcher'
$title.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 17)
$title.ForeColor = $colors.White
$title.Location = New-Object System.Drawing.Point(90, 2)
$title.Size = New-Object System.Drawing.Size(500, 34)
$title.AutoSize = $true
$header.Controls.Add($title)

$subtitle = New-Object System.Windows.Forms.Label
$subtitle.Text = 'Choose a provider and model, then click Apply'
$subtitle.Font = New-Object System.Drawing.Font('Segoe UI', 10)
$subtitle.ForeColor = [System.Drawing.Color]::FromArgb(192, 204, 222)
$subtitle.Location = New-Object System.Drawing.Point(92, 54)
$subtitle.Size = New-Object System.Drawing.Size(500, 30)
$subtitle.AutoSize = $true
$header.Controls.Add($subtitle)

$manageButton = New-Object System.Windows.Forms.Button
$manageButton.Text = 'Manage Providers'
$manageButton.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 9)
$manageButton.Location = New-Object System.Drawing.Point(450, 28)
$manageButton.Size = New-Object System.Drawing.Size(145, 34)
$manageButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$manageButton.FlatAppearance.BorderSize = 1
$manageButton.FlatAppearance.BorderColor = [System.Drawing.Color]::FromArgb(124, 160, 220)
$manageButton.BackColor = [System.Drawing.Color]::FromArgb(42, 72, 111)
$manageButton.ForeColor = $colors.White
$header.Controls.Add($manageButton)

$statusCard = New-Object System.Windows.Forms.Panel
$statusCard.Location = New-Object System.Drawing.Point(30, 108)
$statusCard.Size = New-Object System.Drawing.Size(560, 82)
$statusCard.BackColor = $colors.Card
$statusCard.BorderStyle = [System.Windows.Forms.BorderStyle]::FixedSingle
$form.Controls.Add($statusCard)

$statusCaption = New-Object System.Windows.Forms.Label
$statusCaption.Text = 'ACTIVE CONFIGURATION'
$statusCaption.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 9)
$statusCaption.ForeColor = $colors.Muted
$statusCaption.Location = New-Object System.Drawing.Point(16, 10)
$statusCaption.Size = New-Object System.Drawing.Size(528, 26)
$statusCaption.AutoSize = $true
$statusCard.Controls.Add($statusCaption)

$statusValue = New-Object System.Windows.Forms.Label
$statusValue.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 11.5)
$statusValue.ForeColor = $colors.Text
$statusValue.Location = New-Object System.Drawing.Point(16, 38)
$statusValue.Size = New-Object System.Drawing.Size(528, 34)
$statusValue.AutoSize = $true
$statusValue.AutoEllipsis = $true
$statusCard.Controls.Add($statusValue)

$providerLabel = New-Object System.Windows.Forms.Label
$providerLabel.Text = 'PROVIDER'
$providerLabel.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 9)
$providerLabel.ForeColor = $colors.Muted
$providerLabel.Location = New-Object System.Drawing.Point(30, 212)
$providerLabel.Size = New-Object System.Drawing.Size(560, 26)
$providerLabel.AutoSize = $true
$form.Controls.Add($providerLabel)

$openAiButton = New-Object System.Windows.Forms.RadioButton
$openAiButton.Appearance = [System.Windows.Forms.Appearance]::Button
$openAiButton.Text = 'OpenAI / ChatGPT'
$openAiButton.TextAlign = [System.Drawing.ContentAlignment]::MiddleCenter
$openAiButton.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 11)
$openAiButton.Location = New-Object System.Drawing.Point(30, 238)
$openAiButton.Size = New-Object System.Drawing.Size(270, 60)
$openAiButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$openAiButton.FlatAppearance.BorderSize = 1
$openAiButton.UseVisualStyleBackColor = $false
$form.Controls.Add($openAiButton)

$openCodeButton = New-Object System.Windows.Forms.RadioButton
$openCodeButton.Appearance = [System.Windows.Forms.Appearance]::Button
$openCodeButton.Text = 'OpenCode Go'
$openCodeButton.TextAlign = [System.Drawing.ContentAlignment]::MiddleCenter
$openCodeButton.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 11)
$openCodeButton.Location = New-Object System.Drawing.Point(320, 238)
$openCodeButton.Size = New-Object System.Drawing.Size(270, 60)
$openCodeButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$openCodeButton.FlatAppearance.BorderSize = 1
$openCodeButton.UseVisualStyleBackColor = $false
$form.Controls.Add($openCodeButton)

$modelLabel = New-Object System.Windows.Forms.Label
$modelLabel.Text = 'OPENCODE GO MODEL'
$modelLabel.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 9)
$modelLabel.Location = New-Object System.Drawing.Point(30, 323)
$modelLabel.Size = New-Object System.Drawing.Size(260, 26)
$modelLabel.AutoSize = $true
$form.Controls.Add($modelLabel)

$modelMeta = New-Object System.Windows.Forms.Label
$modelMeta.Text = 'Responses-compatible models'
$modelMeta.Font = New-Object System.Drawing.Font('Segoe UI', 9)
$modelMeta.TextAlign = [System.Drawing.ContentAlignment]::MiddleRight
$modelMeta.Location = New-Object System.Drawing.Point(300, 323)
$modelMeta.Size = New-Object System.Drawing.Size(290, 26)
$modelMeta.AutoSize = $true
$form.Controls.Add($modelMeta)

$modelCombo = New-Object System.Windows.Forms.ComboBox
$modelCombo.DropDownStyle = [System.Windows.Forms.ComboBoxStyle]::DropDownList
$modelCombo.Font = New-Object System.Drawing.Font('Segoe UI', 10.5)
$modelCombo.Location = New-Object System.Drawing.Point(30, 348)
$modelCombo.Size = New-Object System.Drawing.Size(560, 34)
$modelCombo.DisplayMember = 'Name'
$form.Controls.Add($modelCombo)

$notice = New-Object System.Windows.Forms.Label
$notice.Text = 'Select a provider and model, then click Apply.'
$notice.Font = New-Object System.Drawing.Font('Segoe UI', 9)
$notice.ForeColor = $colors.Muted
$notice.Location = New-Object System.Drawing.Point(30, 400)
$notice.Size = New-Object System.Drawing.Size(350, 20)
$notice.AutoEllipsis = $true
$form.Controls.Add($notice)

$applyButton = New-Object System.Windows.Forms.Button
$applyButton.Text = 'Apply'
$applyButton.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 10)
$applyButton.Location = New-Object System.Drawing.Point(400, 397)
$applyButton.Size = New-Object System.Drawing.Size(90, 44)
$applyButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$applyButton.FlatAppearance.BorderSize = 1
$applyButton.FlatAppearance.BorderColor = $colors.Accent
$applyButton.BackColor = $colors.Accent
$applyButton.ForeColor = $colors.White
$form.Controls.Add($applyButton)

$reasoning = New-Object System.Windows.Forms.Label
$reasoning.Text = 'Reasoning effort: MAX'
$reasoning.Font = New-Object System.Drawing.Font('Segoe UI', 9)
$reasoning.ForeColor = $colors.Muted
$reasoning.Location = New-Object System.Drawing.Point(30, 428)
$reasoning.Size = New-Object System.Drawing.Size(350, 20)
$form.Controls.Add($reasoning)

$closeButton = New-Object System.Windows.Forms.Button
$closeButton.Text = 'Close'
$closeButton.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 10)
$closeButton.Location = New-Object System.Drawing.Point(500, 397)
$closeButton.Size = New-Object System.Drawing.Size(90, 44)
$closeButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$closeButton.FlatAppearance.BorderSize = 1
$closeButton.FlatAppearance.BorderColor = $colors.Border
$closeButton.BackColor = $colors.Card
$closeButton.ForeColor = $colors.Text
$closeButton.Add_Click({ $form.Close() })
$form.Controls.Add($closeButton)

$openAiButton.Add_Click({ Show-PendingProvider -Provider 'openai' })
$openCodeButton.Add_Click({ Show-PendingProvider -Provider 'opencode_go' })
$applyButton.Add_Click({ Apply-ProviderFromUi })
$manageButton.Add_Click({
    try {
        $manageButton.Enabled = $false
        $form.Refresh()
        $managerArguments = @(
            '-NoProfile',
            '-ExecutionPolicy',
            'Bypass',
            '-File',
            ('"{0}"' -f $providerManagerScript)
        )
        [void](Start-Process -FilePath 'powershell.exe' -ArgumentList $managerArguments -WindowStyle Normal -Wait -PassThru)
        $script:configPath = Get-ConfigPath
        Update-VisualState `
            -Provider (Get-CurrentProvider -Path $script:configPath) `
            -Model (Get-CurrentModel -Path $script:configPath)
    }
    catch {
        [System.Windows.Forms.MessageBox]::Show(
            $form,
            $_.Exception.Message,
            'Provider manager',
            [System.Windows.Forms.MessageBoxButtons]::OK,
            [System.Windows.Forms.MessageBoxIcon]::Error
        ) | Out-Null
    }
    finally {
        $manageButton.Enabled = $true
    }
})
$modelCombo.Add_SelectedIndexChanged({
    if ($form.Visible -and $openCodeButton.Checked -and $null -ne $modelCombo.SelectedItem) {
        $statusCaption.Text = 'PENDING CONFIGURATION'
        $statusValue.Text = "OpenCode Go  -  Model: $($modelCombo.SelectedItem.Id)"
        $notice.Text = 'Pending changes. Click Apply to save.'
        $notice.ForeColor = $colors.Accent
    }
})

$goModels = Get-GoModelCatalog
foreach ($model in $goModels) {
    [void]$modelCombo.Items.Add($model)
}

$goApiKeyAvailable = -not [string]::IsNullOrWhiteSpace((Get-EnvironmentValue -Name 'OPENCODE_GO_API_KEY'))
if ($goApiKeyAvailable) {
    $modelMeta.Text = 'Responses models + live catalog'
    $notice.Text = 'Select a provider and model, then click Apply.'
}
else {
    $modelMeta.Text = 'Responses models - API key missing'
    $notice.Text = 'Set OPENCODE_GO_API_KEY before using OpenCode Go.'
    $notice.ForeColor = $colors.Danger
}

Update-VisualState `
    -Provider (Get-CurrentProvider -Path $configPath) `
    -Model (Get-CurrentModel -Path $configPath)

[System.Windows.Forms.Application]::EnableVisualStyles()
[System.Windows.Forms.Application]::Run($form)
