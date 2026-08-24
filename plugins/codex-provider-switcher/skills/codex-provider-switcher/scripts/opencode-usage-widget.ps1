#Requires -Version 5.1

[CmdletBinding()]
param(
    [ValidateRange(10, 300)]
    [int]$IntervalSeconds = 15
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

Add-Type -TypeDefinition @"
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public static class CodexUsageDpiHelper
{
    [DllImport("shcore.dll")]
    public static extern int SetProcessDpiAwareness(int value);

    [DllImport("user32.dll")]
    public static extern bool SetProcessDPIAware();
}

public class CodexUsageResizableForm : Form
{
    private const int WM_NCHITTEST = 0x84;
    private const int HTCLIENT = 1;
    private const int HTLEFT = 10;
    private const int HTRIGHT = 11;
    private const int HTTOP = 12;
    private const int HTTOPLEFT = 13;
    private const int HTTOPRIGHT = 14;
    private const int HTBOTTOM = 15;
    private const int HTBOTTOMLEFT = 16;
    private const int HTBOTTOMRIGHT = 17;
    private const int ResizeBorder = 8;

    protected override void WndProc(ref Message message)
    {
        if (message.Msg == WM_NCHITTEST)
        {
            base.WndProc(ref message);
            if (message.Result.ToInt32() == HTCLIENT)
            {
                Point point = PointToClient(Cursor.Position);
                bool left = point.X <= ResizeBorder;
                bool right = point.X >= ClientSize.Width - ResizeBorder;
                bool top = point.Y <= ResizeBorder;
                bool bottom = point.Y >= ClientSize.Height - ResizeBorder;

                if (left && top) message.Result = (IntPtr)HTTOPLEFT;
                else if (right && top) message.Result = (IntPtr)HTTOPRIGHT;
                else if (left && bottom) message.Result = (IntPtr)HTBOTTOMLEFT;
                else if (right && bottom) message.Result = (IntPtr)HTBOTTOMRIGHT;
                else if (left) message.Result = (IntPtr)HTLEFT;
                else if (right) message.Result = (IntPtr)HTRIGHT;
                else if (top) message.Result = (IntPtr)HTTOP;
                else if (bottom) message.Result = (IntPtr)HTBOTTOM;
            }
            return;
        }

        base.WndProc(ref message);
    }
}
"@ -ReferencedAssemblies @('System.Windows.Forms.dll', 'System.Drawing.dll')

try {
    $dpiResult = [CodexUsageDpiHelper]::SetProcessDpiAwareness(2)
    if ($dpiResult -ne 0) {
        [void][CodexUsageDpiHelper]::SetProcessDPIAware()
    }
}
catch {
    try { [void][CodexUsageDpiHelper]::SetProcessDPIAware() } catch { }
}

. (Join-Path $PSScriptRoot 'opencode-usage-core.ps1')

$script:colors = @{
    Background = [System.Drawing.Color]::FromArgb(250, 251, 253)
    Surface = [System.Drawing.Color]::White
    SurfaceAlt = [System.Drawing.Color]::FromArgb(244, 247, 251)
    Track = [System.Drawing.Color]::FromArgb(228, 233, 241)
    Border = [System.Drawing.Color]::FromArgb(216, 222, 232)
    Text = [System.Drawing.Color]::FromArgb(28, 36, 50)
    Muted = [System.Drawing.Color]::FromArgb(102, 113, 130)
    Accent = [System.Drawing.Color]::FromArgb(42, 112, 232)
    AccentSoft = [System.Drawing.Color]::FromArgb(232, 240, 255)
    Success = [System.Drawing.Color]::FromArgb(36, 166, 104)
    Warning = [System.Drawing.Color]::FromArgb(224, 142, 20)
    Danger = [System.Drawing.Color]::FromArgb(204, 67, 75)
}

$script:dashboardUrl = 'https://opencode.ai/go?ref=7C25N13BYH'
$script:stopEventName = 'Local\CodexOpenCodeUsageWidget.Stop'
$script:statePath = Join-Path (Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'CodexProviderSwitcher') 'usage-widget.json'
$script:expanded = $false
$script:lastSnapshot = $null
$script:dragging = $false
$script:dragStart = [System.Drawing.Point]::Empty
$script:formStart = [System.Drawing.Point]::Empty
$script:collapsedSize = New-Object System.Drawing.Size(420, 286)
$script:expandedSize = New-Object System.Drawing.Size(420, 590)

function Get-WidgetConfigPath {
    $codexHome = Get-UsageEnvironmentValue -Name 'CODEX_HOME'
    if ([string]::IsNullOrWhiteSpace($codexHome)) {
        $codexHome = Join-Path ([Environment]::GetFolderPath('UserProfile')) '.codex'
    }
    return Join-Path $codexHome 'config.toml'
}

function Format-WidgetNumber {
    param([AllowNull()][object]$Value)

    if ($null -eq $Value) { return 'Unavailable' }
    $number = [decimal]$Value
    if ($number -ge 1000000000) { return ('{0:N1}B' -f ($number / 1000000000)) }
    if ($number -ge 1000000) { return ('{0:N1}M' -f ($number / 1000000)) }
    if ($number -ge 1000) { return ('{0:N1}K' -f ($number / 1000)) }
    return ('{0:N0}' -f $number)
}

function Format-WidgetMoney {
    param([AllowNull()][object]$Value)
    if ($null -eq $Value) { return 'Unavailable' }
    return ('$' + ([decimal]$Value).ToString('N2', [Globalization.CultureInfo]::InvariantCulture))
}

function Format-WidgetReset {
    param([AllowNull()][object]$ResetAt)

    if ($null -eq $ResetAt) { return 'Reset unavailable' }
    try {
        $seconds = [Math]::Max(0.0, ([datetime]$ResetAt - (Get-Date)).TotalSeconds)
        $days = [Math]::Floor($seconds / 86400)
        $hours = [Math]::Floor(($seconds % 86400) / 3600)
        $minutes = [Math]::Ceiling(($seconds % 3600) / 60)
        if ($days -gt 0) { return if ($hours -gt 0) { "Resets in ${days}d ${hours}h" } else { "Resets in ${days}d" } }
        if ($hours -gt 0) { return "Resets in ${hours}h ${minutes}m" }
        if ($minutes -gt 0) { return "Resets in ${minutes}m" }
        return 'Resets soon'
    }
    catch { return 'Reset unavailable' }
}

function Format-WidgetUpdatedAt {
    param([AllowNull()][object]$Value)
    if ($null -eq $Value) { return 'Last updated: Never' }
    try { return ('Last updated: {0}' -f ([datetime]$Value).ToString('yyyy-MM-dd HH:mm:ss')) }
    catch { return 'Last updated: Unknown' }
}

function Get-WidgetStateText {
    param([string]$State)
    switch ($State) {
        'ready' { return 'Live' }
        'stale' { return 'Stale' }
        'auth_required' { return 'Auth required' }
        'tls_error' { return 'TLS / Network error' }
        'network_error' { return 'Offline' }
        'endpoint_unavailable' { return 'Endpoint unavailable' }
        'schema_error' { return 'Schema changed' }
        'inactive' { return 'Inactive' }
        default { return 'Loading...' }
    }
}

function Get-WidgetStateColor {
    param([string]$State)
    switch ($State) {
        'ready' { return $script:colors.Success }
        'stale' { return $script:colors.Warning }
        'auth_required' { return $script:colors.Warning }
        'tls_error' { return $script:colors.Danger }
        'network_error' { return $script:colors.Danger }
        'endpoint_unavailable' { return $script:colors.Danger }
        'schema_error' { return $script:colors.Danger }
        default { return $script:colors.Muted }
    }
}

function Open-WidgetUrl {
    param([string]$Url)
    try {
        Start-Process -FilePath $Url | Out-Null
        return $true
    }
    catch {
        [System.Windows.Forms.MessageBox]::Show(
            $form,
            "Open this URL in your browser:`n$Url",
            'OpenCode Dashboard',
            [System.Windows.Forms.MessageBoxButtons]::OK,
            [System.Windows.Forms.MessageBoxIcon]::Information
        ) | Out-Null
        return $false
    }
}

function Open-WidgetDashboardAndRefresh {
    $opened = Open-WidgetUrl -Url $script:dashboardUrl
    if (-not $opened) { return }

    # Opening the dashboard does not transfer browser cookies into PowerShell.
    # Start a real official-API refresh so the result reflects the current key
    # and expose the distinction in the details pane if the transport fails.
    $diagnosticLabel.Text = 'Dashboard opened. Refreshing the official API...'
    $sourceLabel.Text = 'Browser sign-in is separate from API authentication.'
    Update-UsageVisualState
}

function Add-WidgetDragBehavior {
    param([System.Windows.Forms.Control]$Control)

    $Control.Add_MouseDown({
        param($sender, $eventArgs)
        if ($eventArgs.Button -eq [System.Windows.Forms.MouseButtons]::Left) {
            $script:dragging = $true
            $script:dragStart = [System.Windows.Forms.Cursor]::Position
            $script:formStart = $form.Location
        }
    })
    $Control.Add_MouseMove({
        param($sender, $eventArgs)
        if ($script:dragging) {
            $current = [System.Windows.Forms.Cursor]::Position
            $form.Location = New-Object System.Drawing.Point(
                ($script:formStart.X + $current.X - $script:dragStart.X),
                ($script:formStart.Y + $current.Y - $script:dragStart.Y)
            )
        }
    })
    $Control.Add_MouseUp({ $script:dragging = $false })
}

function Get-WidgetState {
    if (-not (Test-Path -LiteralPath $script:statePath -PathType Leaf)) { return $null }
    try { return [IO.File]::ReadAllText($script:statePath) | ConvertFrom-Json } catch { return $null }
}

function Save-WidgetState {
    try {
        $directory = Split-Path -Parent $script:statePath
        if (-not (Test-Path -LiteralPath $directory -PathType Container)) {
            New-Item -ItemType Directory -Path $directory -Force | Out-Null
        }
        $state = [pscustomobject]@{ X = $form.Location.X; Y = $form.Location.Y; Expanded = $script:expanded }
        $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
        [IO.File]::WriteAllText($script:statePath, ($state | ConvertTo-Json -Compress), $utf8NoBom)
    }
    catch { }
}

function Set-WidgetLocationSafely {
    param([AllowNull()][object]$SavedState)

    $workingArea = [System.Windows.Forms.Screen]::PrimaryScreen.WorkingArea
    $location = New-Object System.Drawing.Point(
        ($workingArea.Right - $form.Width - 24),
        ($workingArea.Bottom - $form.Height - 24)
    )
    if ($null -ne $SavedState -and $null -ne $SavedState.X -and $null -ne $SavedState.Y) {
        $candidate = New-Object System.Drawing.Point([int]$SavedState.X, [int]$SavedState.Y)
        $screen = [System.Windows.Forms.Screen]::FromPoint($candidate)
        $area = $screen.WorkingArea
        $maxX = [Math]::Max($area.Left, $area.Right - $form.Width)
        $maxY = [Math]::Max($area.Top, $area.Bottom - $form.Height)
        $safeX = [Math]::Max($area.Left, [Math]::Min($candidate.X, $maxX))
        $safeY = [Math]::Max($area.Top, [Math]::Min($candidate.Y, $maxY))
        $location = New-Object System.Drawing.Point($safeX, $safeY)
    }
    $form.Location = $location
}

function Set-QuotaRowVisual {
    param([object]$Row, [AllowNull()][object]$Usage)

    if ($null -eq $Usage -or -not $Usage.Available) {
        $Row.Percent.Text = 'Unavailable'
        $Row.Percent.ForeColor = $script:colors.Muted
        $Row.Reset.Text = 'Reset unavailable'
        $Row.Reset.ForeColor = $script:colors.Muted
        $Row.Fill.Width = 0
        $Row.Fill.BackColor = $script:colors.Muted
        return
    }

    $percent = [Math]::Max(0.0, [Math]::Min(100.0, [double]$Usage.UsagePercent))
    $Row.Percent.Text = '{0:0.##}%' -f $percent
    $Row.Percent.ForeColor = $script:colors.Text
    $Row.Reset.Text = Format-WidgetReset -ResetAt $Usage.ResetAt
    $Row.Reset.ForeColor = $script:colors.Muted
    $Row.Fill.Width = [Math]::Floor($Row.Track.Width * $percent / 100)
    $Row.Fill.BackColor = if ($percent -ge 90) { $script:colors.Danger } elseif ($percent -ge 70) { $script:colors.Warning } else { $script:colors.Accent }
}

function Set-UsageVisualState {
    param([Parameter(Mandatory = $true)][object]$Snapshot)

    $state = [string]$Snapshot.State
    $stateText = Get-WidgetStateText -State $state
    $stateColor = Get-WidgetStateColor -State $state
    $statusDot.BackColor = $stateColor
    $statusLabel.Text = $stateText
    $statusLabel.ForeColor = $stateColor
    $headerStatus.Text = $stateText
    $headerStatus.ForeColor = $stateColor
    $diagnosticLabel.Text = [string]$Snapshot.Detail
    $sourceLabel.Text = if ($null -ne $Snapshot.Diagnostics) { "Source: $($Snapshot.Diagnostics.Source)  |  HTTP: $($Snapshot.Diagnostics.HttpStatus)  |  $($Snapshot.Diagnostics.ErrorCode)" } else { 'Source: unavailable' }
    $updatedLabel.Text = Format-WidgetUpdatedAt -Value $Snapshot.UpdatedAt
    $balanceValue.Text = Format-WidgetMoney -Value $Snapshot.Balance
    $usedValue.Text = Format-WidgetMoney -Value $Snapshot.TotalUsed
    $tokenValue.Text = Format-WidgetNumber -Value $Snapshot.TotalTokens
    Set-QuotaRowVisual -Row $quotaRows.Rolling -Usage $Snapshot.RollingUsage
    Set-QuotaRowVisual -Row $quotaRows.Weekly -Usage $Snapshot.WeeklyUsage
    Set-QuotaRowVisual -Row $quotaRows.Monthly -Usage $Snapshot.MonthlyUsage
    $refreshButton.Enabled = $true
    $refreshButton.Text = 'Refresh'
    if ($state -eq 'ready') { $timer.Interval = $IntervalSeconds * 1000 }
    elseif ($state -ne 'loading') { $timer.Interval = 60000 }
}

function Update-UsageVisualState {
    if ($usageWorker.IsBusy) { return }
    $refreshButton.Enabled = $false
    $refreshButton.Text = 'Refreshing...'
    $headerStatus.Text = 'Refreshing...'
    $headerStatus.ForeColor = $script:colors.Accent
    $usageWorker.RunWorkerAsync()
}

function Set-WidgetFontSize {
    param(
        [System.Windows.Forms.Control]$Control,
        [string]$Family,
        [double]$BaseSize,
        [System.Drawing.FontStyle]$Style = [System.Drawing.FontStyle]::Regular
    )

    $scale = [Math]::Max(0.9, [Math]::Min(1.35, ([double]$form.ClientSize.Width / 420.0)))
    $size = [float][Math]::Round($BaseSize * $scale, 1)
    if ([Math]::Abs($Control.Font.Size - $size) -ge 0.05) {
        $oldFont = $Control.Font
        $Control.Font = New-Object System.Drawing.Font($Family, $size, $Style)
        $oldFont.Dispose()
    }
}

function Set-WidgetResponsiveLayout {
    if ($null -eq $form -or $form.IsDisposed) { return }

    $clientWidth = [Math]::Max(340, $form.ClientSize.Width)
    $clientHeight = [Math]::Max(240, $form.ClientSize.Height)
    $innerWidth = $clientWidth - 2
    $contentWidth = [Math]::Max(304, $innerWidth - 36)

    $header.Size = New-Object System.Drawing.Size($innerWidth, 56)
    $body.Location = New-Object System.Drawing.Point(1, 57)
    $body.Size = New-Object System.Drawing.Size($innerWidth, [Math]::Max(0, $clientHeight - 58))

    $titleLabel.Size = New-Object System.Drawing.Size([Math]::Max(150, $innerWidth - 170), 27)
    $headerStatus.Size = New-Object System.Drawing.Size([Math]::Max(170, $innerWidth - 168), 18)
    $detailsX = [Math]::Max(220, $innerWidth - 105)
    $detailsButton.Location = New-Object System.Drawing.Point($detailsX, 13)
    $closeButton.Location = New-Object System.Drawing.Point([Math]::Max(240, $innerWidth - 32), 13)
    $statusDot.Location = New-Object System.Drawing.Point([Math]::Max(205, $detailsX - 28), 24)

    $rowTop = 18
    foreach ($key in @('Rolling', 'Weekly', 'Monthly')) {
        $row = $quotaRows[$key]
        $row.Row.Location = New-Object System.Drawing.Point(18, $rowTop)
        $row.Row.Size = New-Object System.Drawing.Size($contentWidth, 56)
        $row.Label.Size = New-Object System.Drawing.Size([Math]::Max(160, $contentWidth - 122), 19)
        $row.Percent.Location = New-Object System.Drawing.Point([Math]::Max(160, $contentWidth - 108), 0)
        $row.Percent.Size = New-Object System.Drawing.Size(108, 19)
        $row.Track.Size = New-Object System.Drawing.Size($contentWidth, 8)
        $row.Reset.Size = New-Object System.Drawing.Size($contentWidth, 19)
        $rowTop += 70
    }

    $detailsTop = 226
    $detailsPanel.Location = New-Object System.Drawing.Point(18, $detailsTop)
    $detailsPanel.Size = New-Object System.Drawing.Size($contentWidth, [Math]::Max(0, $body.ClientSize.Height - $detailsTop - 12))
    $statusLabel.Size = New-Object System.Drawing.Size($contentWidth, 22)
    $updatedLabel.Size = New-Object System.Drawing.Size($contentWidth, 20)
    $accountPanel.Size = New-Object System.Drawing.Size($contentWidth, 86)

    $columnWidth = [Math]::Floor($contentWidth / 3)
    for ($index = 0; $index -lt 3; $index++) {
        $left = 12 + ($index * $columnWidth)
        $caption = $accountPanel.Controls[$index * 2]
        $value = $accountPanel.Controls[($index * 2) + 1]
        $caption.Location = New-Object System.Drawing.Point($left, 9)
        $caption.Size = New-Object System.Drawing.Size([Math]::Max(90, $columnWidth - 16), 17)
        $value.Location = New-Object System.Drawing.Point($left, 34)
        $value.Size = New-Object System.Drawing.Size([Math]::Max(90, $columnWidth - 16), 28)
    }

    $diagnosticLabel.Size = New-Object System.Drawing.Size($contentWidth, 44)
    $sourceLabel.Size = New-Object System.Drawing.Size($contentWidth, 40)
    $buttonWidth = [Math]::Floor(($contentWidth - 12) / 2)
    $loginButton.Size = New-Object System.Drawing.Size($buttonWidth, 36)
    $refreshButton.Location = New-Object System.Drawing.Point(($buttonWidth + 12), 252)
    $refreshButton.Size = New-Object System.Drawing.Size(($contentWidth - $buttonWidth - 12), 36)

    Set-WidgetFontSize -Control $titleLabel -Family 'Segoe UI Semibold' -BaseSize 13 -Style ([System.Drawing.FontStyle]::Bold)
    Set-WidgetFontSize -Control $headerStatus -Family 'Segoe UI' -BaseSize 9.5
    Set-WidgetFontSize -Control $detailsButton -Family 'Segoe UI Semibold' -BaseSize 9 -Style ([System.Drawing.FontStyle]::Bold)
    Set-WidgetFontSize -Control $closeButton -Family 'Segoe UI Semibold' -BaseSize 10 -Style ([System.Drawing.FontStyle]::Bold)
    foreach ($key in @('Rolling', 'Weekly', 'Monthly')) {
        $row = $quotaRows[$key]
        Set-WidgetFontSize -Control $row.Label -Family 'Segoe UI Semibold' -BaseSize 9.5 -Style ([System.Drawing.FontStyle]::Bold)
        Set-WidgetFontSize -Control $row.Percent -Family 'Segoe UI Semibold' -BaseSize 10.5 -Style ([System.Drawing.FontStyle]::Bold)
        Set-WidgetFontSize -Control $row.Reset -Family 'Segoe UI' -BaseSize 9.5
    }
    Set-WidgetFontSize -Control $statusLabel -Family 'Segoe UI Semibold' -BaseSize 10 -Style ([System.Drawing.FontStyle]::Bold)
    Set-WidgetFontSize -Control $updatedLabel -Family 'Segoe UI' -BaseSize 9
    foreach ($control in $accountPanel.Controls) {
        if ($control.Location.Y -lt 25) {
            Set-WidgetFontSize -Control $control -Family 'Segoe UI Semibold' -BaseSize 8.5 -Style ([System.Drawing.FontStyle]::Bold)
        }
        else {
            Set-WidgetFontSize -Control $control -Family 'Segoe UI Semibold' -BaseSize 13 -Style ([System.Drawing.FontStyle]::Bold)
        }
    }
    Set-WidgetFontSize -Control $diagnosticLabel -Family 'Segoe UI' -BaseSize 9
    Set-WidgetFontSize -Control $sourceLabel -Family 'Segoe UI' -BaseSize 8.5
    Set-WidgetFontSize -Control $loginButton -Family 'Segoe UI Semibold' -BaseSize 9 -Style ([System.Drawing.FontStyle]::Bold)
    Set-WidgetFontSize -Control $refreshButton -Family 'Segoe UI Semibold' -BaseSize 9 -Style ([System.Drawing.FontStyle]::Bold)
}

function Set-WidgetExpanded {
    param([bool]$Expanded)
    $script:expanded = $Expanded
    $detailsPanel.Visible = $Expanded
    $detailsButton.Text = if ($Expanded) { 'Hide' } else { 'Details' }
    $minimumHeight = if ($Expanded) { $script:expandedSize.Height } else { $script:collapsedSize.Height }
    $form.MinimumSize = New-Object System.Drawing.Size(340, $minimumHeight)
    $targetWidth = [Math]::Max(340, $form.ClientSize.Width)
    $form.ClientSize = New-Object System.Drawing.Size($targetWidth, $minimumHeight)
    Set-WidgetResponsiveLayout
    if ($null -ne $script:lastSnapshot) { Set-UsageVisualState -Snapshot $script:lastSnapshot }
}

$configPath = Get-WidgetConfigPath

$mutexCreated = $false
$widgetMutex = New-Object System.Threading.Mutex($false, 'Local\CodexOpenCodeUsageWidget', [ref]$mutexCreated)
if (-not $mutexCreated) { $widgetMutex.Dispose(); exit 0 }

$stopEventCreated = $false
$widgetStopEvent = New-Object System.Threading.EventWaitHandle($false, [System.Threading.EventResetMode]::ManualReset, $script:stopEventName, [ref]$stopEventCreated)
[void]$widgetStopEvent.Reset()

$form = New-Object CodexUsageResizableForm
$form.Text = 'OpenCode Go Usage'
$form.FormBorderStyle = [System.Windows.Forms.FormBorderStyle]::None
$form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
$form.ShowInTaskbar = $false
$form.TopMost = $true
$form.AutoScaleMode = [System.Windows.Forms.AutoScaleMode]::Dpi
$form.ClientSize = $script:collapsedSize
$form.MinimumSize = New-Object System.Drawing.Size(340, $script:collapsedSize.Height)
$form.BackColor = $script:colors.Background
$form.Padding = New-Object System.Windows.Forms.Padding(1)
$savedState = Get-WidgetState

$header = New-Object System.Windows.Forms.Panel
$header.Location = New-Object System.Drawing.Point(1, 1)
$header.Size = New-Object System.Drawing.Size(418, 56)
$header.BackColor = $script:colors.Surface
$form.Controls.Add($header)

$titleLabel = New-Object System.Windows.Forms.Label
$titleLabel.Text = 'OpenCode Go'
$titleLabel.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 13)
$titleLabel.ForeColor = $script:colors.Text
$titleLabel.Location = New-Object System.Drawing.Point(18, 7)
$titleLabel.Size = New-Object System.Drawing.Size(240, 27)
$titleLabel.TextAlign = [System.Drawing.ContentAlignment]::MiddleLeft
$header.Controls.Add($titleLabel)

$headerStatus = New-Object System.Windows.Forms.Label
$headerStatus.Text = 'Loading...'
$headerStatus.Font = New-Object System.Drawing.Font('Segoe UI', 9.5)
$headerStatus.ForeColor = $script:colors.Muted
$headerStatus.Location = New-Object System.Drawing.Point(18, 35)
$headerStatus.Size = New-Object System.Drawing.Size(250, 18)
$headerStatus.TextAlign = [System.Drawing.ContentAlignment]::MiddleLeft
$header.Controls.Add($headerStatus)

$statusDot = New-Object System.Windows.Forms.Panel
$statusDot.Size = New-Object System.Drawing.Size(8, 8)
$statusDot.Location = New-Object System.Drawing.Point(280, 24)
$statusDot.BackColor = $script:colors.Muted
$header.Controls.Add($statusDot)

$detailsButton = New-Object System.Windows.Forms.Button
$detailsButton.Text = 'Details'
$detailsButton.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 9)
$detailsButton.ForeColor = $script:colors.Accent
$detailsButton.BackColor = $script:colors.AccentSoft
$detailsButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$detailsButton.FlatAppearance.BorderSize = 0
$detailsButton.Location = New-Object System.Drawing.Point(310, 13)
$detailsButton.Size = New-Object System.Drawing.Size(70, 30)
$header.Controls.Add($detailsButton)

$closeButton = New-Object System.Windows.Forms.Button
$closeButton.Text = 'X'
$closeButton.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 10)
$closeButton.ForeColor = $script:colors.Muted
$closeButton.BackColor = $script:colors.Surface
$closeButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$closeButton.FlatAppearance.BorderSize = 0
$closeButton.Location = New-Object System.Drawing.Point(387, 13)
$closeButton.Size = New-Object System.Drawing.Size(26, 30)
$header.Controls.Add($closeButton)

$body = New-Object System.Windows.Forms.Panel
$body.Location = New-Object System.Drawing.Point(1, 57)
$body.Size = New-Object System.Drawing.Size(418, 228)
$body.BackColor = $script:colors.Background
$form.Controls.Add($body)

$quotaRows = @{}
function New-QuotaRow {
    param([string]$Key, [string]$Caption, [int]$Top)
    $row = New-Object System.Windows.Forms.Panel
    $row.Location = New-Object System.Drawing.Point(18, $Top)
    $row.Size = New-Object System.Drawing.Size(382, 56)
    $row.BackColor = $script:colors.Background
    $body.Controls.Add($row)
    $label = New-Object System.Windows.Forms.Label
    $label.Text = $Caption
    $label.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 9.5)
    $label.ForeColor = $script:colors.Muted
    $label.Location = New-Object System.Drawing.Point(0, 0)
    $label.Size = New-Object System.Drawing.Size(260, 19)
    $row.Controls.Add($label)
    $percent = New-Object System.Windows.Forms.Label
    $percent.Text = 'Loading...'
    $percent.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 10.5)
    $percent.ForeColor = $script:colors.Text
    $percent.TextAlign = [System.Drawing.ContentAlignment]::MiddleRight
    $percent.Location = New-Object System.Drawing.Point(274, 0)
    $percent.Size = New-Object System.Drawing.Size(108, 19)
    $row.Controls.Add($percent)
    $track = New-Object System.Windows.Forms.Panel
    $track.Location = New-Object System.Drawing.Point(0, 25)
    $track.Size = New-Object System.Drawing.Size(382, 8)
    $track.BackColor = $script:colors.Track
    $row.Controls.Add($track)
    $fill = New-Object System.Windows.Forms.Panel
    $fill.Location = New-Object System.Drawing.Point(0, 0)
    $fill.Size = New-Object System.Drawing.Size(0, 8)
    $fill.BackColor = $script:colors.Accent
    $track.Controls.Add($fill)
    $reset = New-Object System.Windows.Forms.Label
    $reset.Text = 'Loading reset time...'
    $reset.Font = New-Object System.Drawing.Font('Segoe UI', 9.5)
    $reset.ForeColor = $script:colors.Muted
    $reset.Location = New-Object System.Drawing.Point(0, 36)
    $reset.Size = New-Object System.Drawing.Size(382, 19)
    $row.Controls.Add($reset)
    $quotaRows[$Key] = [pscustomobject]@{ Row = $row; Label = $label; Percent = $percent; Track = $track; Fill = $fill; Reset = $reset }
}

New-QuotaRow -Key 'Rolling' -Caption '5-HOUR USAGE' -Top 18
New-QuotaRow -Key 'Weekly' -Caption 'WEEKLY USAGE' -Top 88
New-QuotaRow -Key 'Monthly' -Caption 'MONTHLY USAGE' -Top 158

$detailsPanel = New-Object System.Windows.Forms.Panel
$detailsPanel.Location = New-Object System.Drawing.Point(18, 226)
$detailsPanel.Size = New-Object System.Drawing.Size(382, 350)
$detailsPanel.BackColor = $script:colors.Background
$detailsPanel.Visible = $false
$body.Controls.Add($detailsPanel)

$statusLabel = New-Object System.Windows.Forms.Label
$statusLabel.Text = 'Loading...'
$statusLabel.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 10)
$statusLabel.ForeColor = $script:colors.Muted
$statusLabel.Location = New-Object System.Drawing.Point(0, 0)
$statusLabel.Size = New-Object System.Drawing.Size(382, 22)
$detailsPanel.Controls.Add($statusLabel)

$updatedLabel = New-Object System.Windows.Forms.Label
$updatedLabel.Text = 'Last updated: Never'
$updatedLabel.Font = New-Object System.Drawing.Font('Segoe UI', 9)
$updatedLabel.ForeColor = $script:colors.Muted
$updatedLabel.Location = New-Object System.Drawing.Point(0, 25)
$updatedLabel.Size = New-Object System.Drawing.Size(382, 20)
$detailsPanel.Controls.Add($updatedLabel)

$accountPanel = New-Object System.Windows.Forms.Panel
$accountPanel.Location = New-Object System.Drawing.Point(0, 46)
$accountPanel.Size = New-Object System.Drawing.Size(382, 86)
$accountPanel.BackColor = $script:colors.Surface
$accountPanel.BorderStyle = [System.Windows.Forms.BorderStyle]::FixedSingle
$detailsPanel.Controls.Add($accountPanel)

function New-AccountValue {
    param([string]$Caption, [int]$Left)
    $captionLabel = New-Object System.Windows.Forms.Label
    $captionLabel.Text = $Caption
    $captionLabel.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 8.5)
    $captionLabel.ForeColor = $script:colors.Muted
    $captionLabel.Location = New-Object System.Drawing.Point($Left, 9)
    $captionLabel.Size = New-Object System.Drawing.Size(116, 17)
    $accountPanel.Controls.Add($captionLabel)
    $valueLabel = New-Object System.Windows.Forms.Label
    $valueLabel.Text = 'Unavailable'
    $valueLabel.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 13)
    $valueLabel.ForeColor = $script:colors.Text
    $valueLabel.Location = New-Object System.Drawing.Point($Left, 34)
    $valueLabel.Size = New-Object System.Drawing.Size(116, 28)
    $accountPanel.Controls.Add($valueLabel)
    return $valueLabel
}

$balanceValue = New-AccountValue -Caption 'BALANCE' -Left 12
$usedValue = New-AccountValue -Caption 'TOTAL USED' -Left 133
$tokenValue = New-AccountValue -Caption 'TOKENS THIS MONTH' -Left 254

$diagnosticLabel = New-Object System.Windows.Forms.Label
$diagnosticLabel.Text = 'Loading account data...'
$diagnosticLabel.Font = New-Object System.Drawing.Font('Segoe UI', 9)
$diagnosticLabel.ForeColor = $script:colors.Muted
$diagnosticLabel.Location = New-Object System.Drawing.Point(0, 144)
$diagnosticLabel.Size = New-Object System.Drawing.Size(382, 44)
$diagnosticLabel.AutoEllipsis = $true
$detailsPanel.Controls.Add($diagnosticLabel)

$sourceLabel = New-Object System.Windows.Forms.Label
$sourceLabel.Text = 'Source: unavailable'
$sourceLabel.Font = New-Object System.Drawing.Font('Segoe UI', 8.5)
$sourceLabel.ForeColor = $script:colors.Muted
$sourceLabel.Location = New-Object System.Drawing.Point(0, 194)
$sourceLabel.Size = New-Object System.Drawing.Size(382, 40)
$sourceLabel.AutoEllipsis = $true
$detailsPanel.Controls.Add($sourceLabel)

$loginButton = New-Object System.Windows.Forms.Button
$loginButton.Text = 'Open Dashboard'
$loginButton.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 9)
$loginButton.ForeColor = $script:colors.Text
$loginButton.BackColor = $script:colors.AccentSoft
$loginButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$loginButton.FlatAppearance.BorderColor = $script:colors.Accent
$loginButton.FlatAppearance.BorderSize = 1
$loginButton.Location = New-Object System.Drawing.Point(0, 252)
$loginButton.Size = New-Object System.Drawing.Size(180, 36)
$detailsPanel.Controls.Add($loginButton)

$refreshButton = New-Object System.Windows.Forms.Button
$refreshButton.Text = 'Refresh'
$refreshButton.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 9)
$refreshButton.ForeColor = $script:colors.Text
$refreshButton.BackColor = $script:colors.SurfaceAlt
$refreshButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$refreshButton.FlatAppearance.BorderColor = $script:colors.Border
$refreshButton.FlatAppearance.BorderSize = 1
$refreshButton.Location = New-Object System.Drawing.Point(192, 252)
$refreshButton.Size = New-Object System.Drawing.Size(190, 36)
$detailsPanel.Controls.Add($refreshButton)

$detailsButton.Add_Click({ Set-WidgetExpanded -Expanded (-not $script:expanded); Save-WidgetState })
$closeButton.Add_Click({ $form.Close() })
$loginButton.Add_Click({ Open-WidgetDashboardAndRefresh })
$refreshButton.Add_Click({ Update-UsageVisualState })

foreach ($control in @($header, $titleLabel, $headerStatus, $body, $quotaRows.Rolling.Row, $quotaRows.Weekly.Row, $quotaRows.Monthly.Row, $detailsPanel, $statusLabel, $updatedLabel)) {
    Add-WidgetDragBehavior -Control $control
}

$form.Add_Resize({
    if ($form.WindowState -ne [System.Windows.Forms.FormWindowState]::Minimized) {
        Set-WidgetResponsiveLayout
    }
})

$timer = New-Object System.Windows.Forms.Timer
$timer.Interval = $IntervalSeconds * 1000
$timer.Add_Tick({ Update-UsageVisualState })

$stopTimer = New-Object System.Windows.Forms.Timer
$stopTimer.Interval = 500
$stopTimer.Add_Tick({ if ($widgetStopEvent.WaitOne(0)) { $form.Close() } })

$usageWorker = New-Object System.ComponentModel.BackgroundWorker
$usageWorker.WorkerSupportsCancellation = $false
$usageWorker.add_DoWork({
    param($sender, $eventArgs)
    try {
        $provider = Get-UsageProviderFromConfig -ConfigPath $configPath
        $eventArgs.Result = [pscustomobject]@{
            Provider = $provider
            Snapshot = Get-OpenCodeUsageSnapshot -ConfigPath $configPath -Provider $provider -PreviousSnapshot $script:lastSnapshot -RetryCount 1 -TimeoutSec 8
            ErrorMessage = $null
        }
    }
    catch {
        $eventArgs.Result = [pscustomobject]@{ Provider = 'opencode_go'; Snapshot = $null; ErrorMessage = $_.Exception.Message }
    }
})
$usageWorker.add_RunWorkerCompleted({
    param($sender, $eventArgs)
    try {
        if ($form.IsDisposed) { return }
        $result = $eventArgs.Result
        if ($null -eq $result) {
            $diagnostic = New-UsageDiagnostic -Source $script:OpenCodeUsageEndpoint -ErrorCode 'network_error' -Message 'Unable to refresh OpenCode usage.'
            if ($null -ne $script:lastSnapshot) {
                $script:lastSnapshot = New-StaleUsageSnapshot -PreviousSnapshot $script:lastSnapshot -Diagnostic $diagnostic
            }
            else {
                $script:lastSnapshot = New-UsageSnapshot -State 'network_error' -Quotas (New-EmptyUsageQuotas) -Account (New-EmptyUsageAccount) -Diagnostics $diagnostic -Message $diagnostic.Message -Detail 'Check the network, then click Retry.'
            }
        }
        elseif ($null -ne $result.Snapshot) {
            # The core snapshot contains the specific TLS/auth/schema state.
            # Do not replace it with a generic worker error message.
            $script:lastSnapshot = $result.Snapshot
        }
        elseif (-not [string]::IsNullOrWhiteSpace([string]$result.ErrorMessage)) {
            $diagnostic = New-UsageDiagnostic -Source $script:OpenCodeUsageEndpoint -ErrorCode 'network_error' -Message 'Unable to refresh OpenCode usage.'
            if ($null -ne $script:lastSnapshot) {
                $script:lastSnapshot = New-StaleUsageSnapshot -PreviousSnapshot $script:lastSnapshot -Diagnostic $diagnostic
            }
            else {
                $script:lastSnapshot = New-UsageSnapshot -State 'network_error' -Quotas (New-EmptyUsageQuotas) -Account (New-EmptyUsageAccount) -Diagnostics $diagnostic -Message $diagnostic.Message -Detail 'Check the network, then click Retry.'
            }
        }
        else {
            $script:lastSnapshot = $result.Snapshot
        }
        Set-UsageVisualState -Snapshot $script:lastSnapshot
    }
    finally {
        if (-not $form.IsDisposed) {
            $refreshButton.Enabled = $true
            if ($refreshButton.Text -eq 'Refreshing...') { $refreshButton.Text = 'Refresh' }
        }
    }
})

$form.Add_FormClosed({
    $timer.Stop()
    $stopTimer.Stop()
    Save-WidgetState
    try { $widgetMutex.ReleaseMutex() } catch { }
    try { $widgetStopEvent.Dispose() } catch { }
    try { $widgetMutex.Dispose() } catch { }
})

$initialExpanded = $false
if ($null -ne $savedState -and $null -ne $savedState.Expanded) { $initialExpanded = [bool]$savedState.Expanded }
Set-WidgetExpanded -Expanded $initialExpanded
Set-WidgetLocationSafely -SavedState $savedState

[System.Windows.Forms.Application]::EnableVisualStyles()
$form.Add_Shown({
    $stopTimer.Start()
    Update-UsageVisualState
    $timer.Start()
})
$form.Show()
[System.Windows.Forms.Application]::Run($form)
