#Requires -Version 5.1

[CmdletBinding()]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

. (Join-Path $PSScriptRoot 'provider-config.ps1')
. (Join-Path $PSScriptRoot 'credential-store.ps1')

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

function Get-TopLevelValue {
    param(
        [Parameter(Mandatory = $true)][string]$Content,
        [Parameter(Mandatory = $true)][string]$Key
    )

    return Get-CodexTomlStringValue -Content $Content -Key $Key
}

function Get-ActiveProviderId {
    param([Parameter(Mandatory = $true)][string]$Content)

    $provider = Get-TopLevelValue -Content $Content -Key 'model_provider'
    if ([string]::IsNullOrWhiteSpace($provider)) { return 'openai' }
    return $provider
}

function Get-ActiveModelId {
    param([Parameter(Mandatory = $true)][string]$Content)

    return Get-TopLevelValue -Content $Content -Key 'model'
}

function Get-ProviderRecords {
    param([Parameter(Mandatory = $true)][string]$Content)

    $records = New-Object System.Collections.ArrayList
    [void]$records.Add([pscustomobject]@{
            Id = 'openai'
            DisplayName = 'OpenAI / ChatGPT'
            ProviderType = 'openai'
            BaseUrl = 'https://api.openai.com/v1'
            WireApi = 'responses'
            EnvKey = 'OPENAI_API_KEY'
            EnvKeyInstructions = 'Set OPENAI_API_KEY as a user environment variable.'
            BuiltIn = $true
        })

    foreach ($definition in @(Get-CodexProviderDefinitions -Content $Content)) {
        if ($definition.Id -eq 'openai') { continue }
        $providerType = if ($definition.Id -eq 'opencode_go') {
            'opencode_go'
        }
        else { 'responses' }

        [void]$records.Add([pscustomobject]@{
                Id = $definition.Id
                DisplayName = $definition.Name
                ProviderType = $providerType
                BaseUrl = $definition.BaseUrl
                WireApi = $definition.WireApi
                EnvKey = $definition.EnvKey
                EnvKeyInstructions = $definition.EnvKeyInstructions
                BuiltIn = $false
            })
    }

    return @($records)
}

function Get-GoModelCatalog {
    $models = New-Object System.Collections.ArrayList
    foreach ($fallback in @('gpt-5.6-luna', 'grok-4.5')) {
        [void]$models.Add($fallback)
    }

    $apiKey = Get-EnvironmentValue -Name 'OPENCODE_GO_API_KEY'
    if (-not [string]::IsNullOrWhiteSpace($apiKey)) {
        try {
            [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
            $response = Invoke-RestMethod `
                -Uri 'https://opencode.ai/zen/go/v1/models' `
                -Headers @{ Authorization = "Bearer $apiKey" } `
                -TimeoutSec 10

            $rows = if ($null -ne $response.PSObject.Properties['data']) {
                @($response.data)
            }
            elseif ($null -ne $response.PSObject.Properties['models']) {
                @($response.models)
            }
            else {
                @()
            }

            foreach ($row in $rows) {
                $id = [string]$row.id
                if ([string]::IsNullOrWhiteSpace($id)) { continue }
                if (@($models) -notcontains $id) {
                    [void]$models.Add($id)
                }
            }
        }
        catch {
            # The fallback list remains usable when the live catalog is unavailable.
        }
    }

    return @($models)
}

function Get-UniqueBackupPath {
    param([Parameter(Mandatory = $true)][string]$Path)

    $base = '{0}.provider-backup-{1}' -f $Path, (Get-Date -Format 'yyyyMMdd-HHmmss')
    $candidate = "$base.bak"
    $counter = 1
    while (Test-Path -LiteralPath $candidate) {
        $candidate = '{0}-{1}.bak' -f $base, $counter
        $counter++
    }
    return $candidate
}

function Assert-BaseUrl {
    param([Parameter(Mandatory = $true)][string]$Value)

    $uri = $null
    if (-not [Uri]::TryCreate($Value.Trim(), [UriKind]::Absolute, [ref]$uri)) {
        throw 'Base URL must be an absolute http:// or https:// URL.'
    }
    if ($uri.Scheme -notin @('http', 'https')) {
        throw 'Base URL must use http:// or https://.'
    }
}

function Get-SelectedTypeId {
    if ($null -eq $typeCombo.SelectedItem) { return 'responses' }
    return [string]$typeCombo.SelectedItem.Id
}

function Get-SelectedProviderId {
    if ($null -eq $providerList.SelectedItem) { return $null }
    return [string]$providerList.SelectedItem.Id
}

function Set-ModelChoices {
    param([AllowNull()][string]$SelectedModel)

    $modelCombo.Items.Clear()
    if ($currentProviderType -eq 'opencode_go') {
        foreach ($modelId in @(Get-GoModelCatalog)) {
            [void]$modelCombo.Items.Add($modelId)
        }
        $existingModelIds = @($modelCombo.Items | ForEach-Object { [string]$_ })
        if (-not [string]::IsNullOrWhiteSpace($SelectedModel) -and $existingModelIds -notcontains $SelectedModel) {
            [void]$modelCombo.Items.Add($SelectedModel)
        }
    }

    if (-not [string]::IsNullOrWhiteSpace($SelectedModel)) {
        $modelCombo.Text = $SelectedModel
    }
    else {
        $modelCombo.Text = ''
    }
}

function Update-CredentialStatus {
    $envKey = $envKeyBox.Text.Trim()
    if ([string]::IsNullOrWhiteSpace($envKey)) {
        $credentialStatus.Text = 'No credential environment variable configured.'
        $credentialStatus.ForeColor = $colors.Muted
        return
    }

    $environmentAvailable = -not [string]::IsNullOrWhiteSpace((Get-EnvironmentValue -Name $envKey))
    $credentialAvailable = $false
    try {
        $credentialAvailable = Test-CodexWindowsCredential -Target (Get-CodexCredentialTarget -EnvironmentKey $envKey)
    }
    catch {
        $credentialStatus.Text = 'Windows Credential Manager is unavailable.'
        $credentialStatus.ForeColor = $colors.Danger
        return
    }

    $parts = New-Object System.Collections.ArrayList
    [void]$parts.Add("Environment: $(if ($environmentAvailable) { 'available' } else { 'missing' })")
    [void]$parts.Add("System credential: $(if ($credentialAvailable) { 'saved' } else { 'not saved' })")
    $credentialStatus.Text = $parts -join '   |   '
    $credentialStatus.ForeColor = if ($environmentAvailable) { $colors.Accent } else { $colors.Muted }
}

function Update-TypeDefaults {
    if ($script:loadingProvider) { return }
    $typeId = Get-SelectedTypeId
    if ($typeId -eq 'opencode_go') {
        if ([string]::IsNullOrWhiteSpace($providerIdBox.Text)) { $providerIdBox.Text = 'opencode_go' }
        if ([string]::IsNullOrWhiteSpace($displayNameBox.Text)) { $displayNameBox.Text = 'OpenCode Go' }
        if ([string]::IsNullOrWhiteSpace($baseUrlBox.Text)) { $baseUrlBox.Text = 'https://opencode.ai/zen/go/v1' }
        $wireApiCombo.SelectedIndex = 0
        if ([string]::IsNullOrWhiteSpace($envKeyBox.Text)) { $envKeyBox.Text = 'OPENCODE_GO_API_KEY' }
        if ([string]::IsNullOrWhiteSpace($instructionsBox.Text)) { $instructionsBox.Text = 'OpenCode Go API key; store it as a user environment variable or in Windows Credential Manager.' }
        $modelLabel.Text = 'PRIMARY MODEL (OPENCODE GO)'
        $modelMeta.Text = 'Only this provider changes the active model'
        $modelCombo.Enabled = $true
    }
    else {
        $modelLabel.Text = 'PRIMARY MODEL'
        $modelMeta.Text = 'Model switching is OpenCode Go only'
        $modelCombo.Enabled = $false
    }
}

function Update-FieldState {
    $record = $providerList.SelectedItem
    $isBuiltIn = $null -ne $record -and $record.BuiltIn
    $isNew = $providerList.SelectedIndex -eq 0
    $providerIdBox.ReadOnly = -not $isNew
    $displayNameBox.ReadOnly = $isBuiltIn
    $baseUrlBox.ReadOnly = $isBuiltIn
    $typeCombo.Enabled = -not $isBuiltIn
    $wireApiCombo.Enabled = -not $isBuiltIn
    $envKeyBox.ReadOnly = $isBuiltIn
    $instructionsBox.ReadOnly = $isBuiltIn
    $saveButton.Enabled = -not $isBuiltIn
    $deleteButton.Enabled = -not $isBuiltIn
    $activeButton.Enabled = $null -ne $record
    $duplicateButton.Enabled = $null -ne $record -and -not [string]::IsNullOrWhiteSpace($record.Id)
    $secretBox.Enabled = $null -ne $record -and -not [string]::IsNullOrWhiteSpace($envKeyBox.Text)
    Update-CredentialStatus
}

function Load-ProviderRecord {
    param([Parameter(Mandatory = $true)][psobject]$Record)

    $script:loadingProvider = $true
    try {
        $providerIdBox.Text = $Record.Id
        $displayNameBox.Text = $Record.DisplayName
        $baseUrlBox.Text = $Record.BaseUrl
        $envKeyBox.Text = $Record.EnvKey
        $instructionsBox.Text = $Record.EnvKeyInstructions

        $typeIndex = 0
        if ($Record.ProviderType -eq 'opencode_go') { $typeIndex = 0 }
        else { $typeIndex = 1 }
        $typeCombo.SelectedIndex = $typeIndex

        $wireApiCombo.SelectedIndex = 0
        if ($Record.WireApi -eq 'chat') {
            $message.Text = "Provider '$($Record.Id)' uses legacy chat wiring. Save it to repair it for the current Codex Responses configuration."
            $message.ForeColor = $colors.Danger
        }
        $script:currentProviderType = $Record.ProviderType

        $map = Get-CodexProviderModelMap
        $primaryModel = if ($map.ContainsKey($Record.Id)) { [string]$map[$Record.Id] } else { '' }
        Set-ModelChoices -SelectedModel $primaryModel
        Update-TypeDefaults
        Update-FieldState
    }
    finally {
        $script:loadingProvider = $false
    }
}

function Refresh-ProviderList {
    param([AllowNull()][string]$SelectId)

    $configPath = Get-CodexConfigPath
    if (-not (Test-Path -LiteralPath $configPath -PathType Leaf)) {
        throw "Codex config.toml not found: $configPath"
    }
    $content = [IO.File]::ReadAllText($configPath)
    $records = @(Get-ProviderRecords -Content $content)
    $activeId = Get-ActiveProviderId -Content $content

    $script:loadingProvider = $true
    try {
        $providerList.DataSource = $null
        $newRecord = [pscustomobject]@{
            Id = ''
            DisplayName = '+ Add provider'
            ProviderType = 'responses'
            BaseUrl = ''
            WireApi = 'responses'
            EnvKey = ''
            EnvKeyInstructions = ''
            BuiltIn = $false
        }
        $providerList.DataSource = @($newRecord) + $records
        $targetId = if (-not [string]::IsNullOrWhiteSpace($SelectId)) { $SelectId } else { $activeId }
        $targetIndex = 0
        for ($index = 1; $index -lt $providerList.Items.Count; $index++) {
            if ($providerList.Items[$index].Id -eq $targetId) {
                $targetIndex = $index
                break
            }
        }
        $providerList.SelectedIndex = $targetIndex
    }
    finally {
        $script:loadingProvider = $false
    }

    if ($null -ne $providerList.SelectedItem) {
        Load-ProviderRecord -Record $providerList.SelectedItem
    }
}

function Duplicate-SelectedProvider {
    $record = $providerList.SelectedItem
    if ($null -eq $record -or [string]::IsNullOrWhiteSpace($record.Id)) {
        throw 'Select an existing provider before duplicating it.'
    }

    $existingIds = @(Get-ProviderRecords -Content ([IO.File]::ReadAllText((Get-CodexConfigPath))) | ForEach-Object { $_.Id })
    $newId = "{0}_copy" -f $record.Id
    $counter = 2
    while ($existingIds -contains $newId) {
        $newId = "{0}_copy{1}" -f $record.Id, $counter
        $counter++
    }

    $copy = [pscustomobject]@{
        Id = $newId
        DisplayName = "{0} (Copy)" -f $record.DisplayName
        ProviderType = $record.ProviderType
        BaseUrl = $record.BaseUrl
        WireApi = $record.WireApi
        EnvKey = $record.EnvKey
        EnvKeyInstructions = $record.EnvKeyInstructions
        BuiltIn = $false
    }
    $script:loadingProvider = $true
    try { $providerList.SelectedIndex = 0 }
    finally { $script:loadingProvider = $false }
    Load-ProviderRecord -Record $copy
    $providerIdBox.ReadOnly = $false
    $displayNameBox.ReadOnly = $false
    $baseUrlBox.ReadOnly = $false
    $typeCombo.Enabled = $true
    $wireApiCombo.Enabled = $true
    $envKeyBox.ReadOnly = $false
    $instructionsBox.ReadOnly = $false
    $saveButton.Enabled = $true
    $deleteButton.Enabled = $false
    $activeButton.Enabled = $false
    $message.Text = "Editing a copy as '$newId'. Click Save provider to create it."
    $message.ForeColor = $colors.Accent
}

function Get-ValidatedProviderValues {
    $typeId = Get-SelectedTypeId
    $providerId = $providerIdBox.Text.Trim()
    $name = $displayNameBox.Text.Trim()
    $baseUrl = $baseUrlBox.Text.Trim()
    $wireApi = [string]$wireApiCombo.SelectedItem
    $envKey = $envKeyBox.Text.Trim()
    $instructions = $instructionsBox.Text.Trim()

    if ($typeId -eq 'opencode_go') {
        $providerId = 'opencode_go'
        if ([string]::IsNullOrWhiteSpace($name)) { $name = 'OpenCode Go' }
        if ([string]::IsNullOrWhiteSpace($baseUrl)) { $baseUrl = 'https://opencode.ai/zen/go/v1' }
        $wireApi = 'responses'
        if ([string]::IsNullOrWhiteSpace($envKey)) { $envKey = 'OPENCODE_GO_API_KEY' }
    }

    if (-not (Test-CodexProviderId -ProviderId $providerId)) {
        throw 'Provider ID is required and may contain only letters, numbers, hyphens, and underscores.'
    }
    if ([string]::IsNullOrWhiteSpace($name)) { throw 'Display name is required.' }
    if ([string]::IsNullOrWhiteSpace($baseUrl)) { throw 'Base URL is required.' }
    Assert-BaseUrl -Value $baseUrl
    if ($wireApi -ne 'responses') { throw 'The current Codex version supports only the responses wire protocol.' }
    if (-not [string]::IsNullOrWhiteSpace($envKey) -and $envKey -notmatch '^[A-Za-z_][A-Za-z0-9_]*$') {
        throw 'Credential environment variable must be a valid Windows environment variable name.'
    }

    return [pscustomobject]@{
        Id = $providerId
        Name = $name
        BaseUrl = $baseUrl
        WireApi = $wireApi
        EnvKey = $envKey
        EnvKeyInstructions = $instructions
        TypeId = $typeId
        PrimaryModel = $modelCombo.Text.Trim()
    }
}

function Save-ProviderRecord {
    param([switch]$Silent)

    $values = Get-ValidatedProviderValues
    if ($values.Id -eq 'openai') { throw 'The built-in openai provider cannot be edited here.' }

    $configPath = Get-CodexConfigPath
    if (-not (Test-Path -LiteralPath $configPath -PathType Leaf)) {
        throw "Codex config.toml not found: $configPath"
    }
    $content = [IO.File]::ReadAllText($configPath)
    $updated = Set-CodexProviderDefinitionInContent `
        -Content $content `
        -ProviderId $values.Id `
        -Name $values.Name `
        -BaseUrl $values.BaseUrl `
        -WireApi $values.WireApi `
        -EnvKey $values.EnvKey `
        -EnvKeyInstructions $values.EnvKeyInstructions

    $backupPath = Get-UniqueBackupPath -Path $configPath
    Copy-Item -LiteralPath $configPath -Destination $backupPath
    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [IO.File]::WriteAllText($configPath, $updated, $utf8NoBom)

    $modelMap = Get-CodexProviderModelMap
    if ($values.TypeId -eq 'opencode_go' -and -not [string]::IsNullOrWhiteSpace($values.PrimaryModel)) {
        $modelMap[$values.Id] = $values.PrimaryModel
    }
    elseif ($modelMap.ContainsKey($values.Id)) {
        $modelMap.Remove($values.Id)
    }
    Set-CodexProviderModelMap -Map $modelMap

    if (-not $Silent) {
        $message.Text = "Saved '$($values.Id)'. Backup: $([IO.Path]::GetFileName($backupPath))"
        $message.ForeColor = $colors.Accent
    }
    Refresh-ProviderList -SelectId $values.Id
}

function Invoke-SwitchProvider {
    $providerId = Get-SelectedProviderId
    if ([string]::IsNullOrWhiteSpace($providerId)) { throw 'Select a provider first.' }
    if ($providerId -eq '') { throw 'Save the new provider before activating it.' }

    $values = Get-ValidatedProviderValues
    if ($values.Id -ne $providerId) {
        throw 'The provider ID changed. Save the provider, then activate it.'
    }
    if ($providerId -ne 'openai' -and $providerId -ne 'opencode_go') {
        Save-ProviderRecord -Silent
    }

    $switchScript = Join-Path $PSScriptRoot 'switch-provider.ps1'
    $arguments = @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', ('"{0}"' -f $switchScript), '-Provider', $providerId, '-Reasoning', 'max')
    if ($providerId -eq 'opencode_go' -and -not [string]::IsNullOrWhiteSpace($values.PrimaryModel)) {
        $arguments += @('-Model', $values.PrimaryModel)
    }

    $stdoutPath = [IO.Path]::GetTempFileName()
    $stderrPath = [IO.Path]::GetTempFileName()
    try {
        $process = Start-Process -FilePath 'powershell.exe' -ArgumentList $arguments -RedirectStandardOutput $stdoutPath -RedirectStandardError $stderrPath -WindowStyle Hidden -Wait -PassThru
        if ($process.ExitCode -ne 0) {
            $stderr = [IO.File]::ReadAllText($stderrPath).Trim()
            if ([string]::IsNullOrWhiteSpace($stderr)) { $stderr = 'switch-provider.ps1 failed.' }
            throw $stderr
        }
    }
    finally {
        if (Test-Path -LiteralPath $stdoutPath) { Remove-Item -LiteralPath $stdoutPath -Force }
        if (Test-Path -LiteralPath $stderrPath) { Remove-Item -LiteralPath $stderrPath -Force }
    }

    $message.Text = "Activated '$providerId'. Restart Codex and create a new conversation."
    $message.ForeColor = $colors.Accent
    $script:activeProviderId = $providerId
}

function Remove-SelectedProvider {
    $record = $providerList.SelectedItem
    if ($null -eq $record -or $record.BuiltIn) { throw 'The built-in openai provider cannot be deleted.' }
    if ($record.Id -eq $activeProviderId) { throw 'The active provider cannot be deleted. Activate another provider first.' }

    $choice = [System.Windows.Forms.MessageBox]::Show(
        $form,
        "Delete provider '$($record.Id)' from config.toml? A backup will be created first.",
        'Delete provider',
        [System.Windows.Forms.MessageBoxButtons]::YesNo,
        [System.Windows.Forms.MessageBoxIcon]::Warning
    )
    if ($choice -ne [System.Windows.Forms.DialogResult]::Yes) { return }

    $configPath = Get-CodexConfigPath
    $content = [IO.File]::ReadAllText($configPath)
    $updated = Remove-CodexProviderDefinitionFromContent -Content $content -ProviderId $record.Id
    $backupPath = Get-UniqueBackupPath -Path $configPath
    Copy-Item -LiteralPath $configPath -Destination $backupPath
    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [IO.File]::WriteAllText($configPath, $updated, $utf8NoBom)
    Refresh-ProviderList
    $message.Text = "Deleted '$($record.Id)'. Backup: $([IO.Path]::GetFileName($backupPath))"
    $message.ForeColor = $colors.Accent
}

function Save-SecretToCredentialManager {
    if ([string]::IsNullOrWhiteSpace($envKeyBox.Text)) { throw 'Enter a credential environment variable name first.' }
    if ([string]::IsNullOrWhiteSpace($secretBox.Text)) { throw 'Enter a secret, or use Import environment variable.' }
    $target = Get-CodexCredentialTarget -EnvironmentKey $envKeyBox.Text.Trim()
    Write-CodexWindowsCredential -Target $target -Secret $secretBox.Text
    $secretBox.Clear()
    Update-CredentialStatus
    $message.Text = 'Credential saved to Windows Credential Manager. The secret was not written to config.toml.'
    $message.ForeColor = $colors.Accent
}

function Import-EnvironmentCredential {
    if ([string]::IsNullOrWhiteSpace($envKeyBox.Text)) { throw 'Enter a credential environment variable name first.' }
    $value = Get-EnvironmentValue -Name $envKeyBox.Text.Trim()
    if ([string]::IsNullOrWhiteSpace($value)) { throw "Environment variable '$($envKeyBox.Text.Trim())' is not available." }
    Write-CodexWindowsCredential -Target (Get-CodexCredentialTarget -EnvironmentKey $envKeyBox.Text.Trim()) -Secret $value
    Update-CredentialStatus
    $message.Text = 'The environment credential was imported without displaying its value.'
    $message.ForeColor = $colors.Accent
}

function Write-SecretToUserEnvironment {
    if ([string]::IsNullOrWhiteSpace($envKeyBox.Text)) { throw 'Enter a credential environment variable name first.' }
    if ([string]::IsNullOrWhiteSpace($secretBox.Text)) { throw 'Enter a secret first.' }
    $name = $envKeyBox.Text.Trim()
    Set-CodexUserEnvironmentValue -Name $name -Value $secretBox.Text
    [Environment]::SetEnvironmentVariable($name, $secretBox.Text, [EnvironmentVariableTarget]::Process)
    $secretBox.Clear()
    Update-CredentialStatus
    $message.Text = 'Credential written to the user environment. New processes may need to be restarted.'
    $message.ForeColor = $colors.Accent
}

function Clear-SystemCredential {
    if ([string]::IsNullOrWhiteSpace($envKeyBox.Text)) { throw 'Enter a credential environment variable name first.' }
    Remove-CodexWindowsCredential -Target (Get-CodexCredentialTarget -EnvironmentKey $envKeyBox.Text.Trim())
    Update-CredentialStatus
    $message.Text = 'Stored system credential cleared. The environment variable was not changed.'
    $message.ForeColor = $colors.Accent
}

function Clear-UserEnvironment {
    if ([string]::IsNullOrWhiteSpace($envKeyBox.Text)) { throw 'Enter a credential environment variable name first.' }
    $name = $envKeyBox.Text.Trim()
    Remove-CodexUserEnvironmentValue -Name $name
    [Environment]::SetEnvironmentVariable($name, $null, [EnvironmentVariableTarget]::Process)
    Update-CredentialStatus
    $message.Text = 'User environment variable cleared. Existing processes may still retain the old value.'
    $message.ForeColor = $colors.Accent
}

function Invoke-Safely {
    param([Parameter(Mandatory = $true)][scriptblock]$Action)

    try { & $Action }
    catch {
        [System.Windows.Forms.MessageBox]::Show(
            $form,
            $_.Exception.Message,
            'Provider manager',
            [System.Windows.Forms.MessageBoxButtons]::OK,
            [System.Windows.Forms.MessageBoxIcon]::Error
        ) | Out-Null
    }
}

$colors = @{
    Background = [System.Drawing.Color]::FromArgb(246, 248, 252)
    Header = [System.Drawing.Color]::FromArgb(28, 39, 61)
    Card = [System.Drawing.Color]::White
    Text = [System.Drawing.Color]::FromArgb(32, 42, 58)
    Muted = [System.Drawing.Color]::FromArgb(112, 123, 141)
    Border = [System.Drawing.Color]::FromArgb(214, 221, 232)
    Accent = [System.Drawing.Color]::FromArgb(42, 112, 232)
    Danger = [System.Drawing.Color]::FromArgb(190, 61, 67)
}

$script:loadingProvider = $false
$script:currentProviderType = 'responses'
$configPath = Get-CodexConfigPath
if (-not (Test-Path -LiteralPath $configPath -PathType Leaf)) {
    throw "Codex config.toml not found: $configPath"
}
$initialContent = [IO.File]::ReadAllText($configPath)
$script:activeProviderId = Get-ActiveProviderId -Content $initialContent

$form = New-Object System.Windows.Forms.Form
$form.Text = 'Manage Codex Providers'
$form.StartPosition = 'CenterScreen'
$form.FormBorderStyle = [System.Windows.Forms.FormBorderStyle]::FixedDialog
$form.MaximizeBox = $false
$form.MinimizeBox = $false
$form.ShowInTaskbar = $true
$form.AutoScaleMode = [System.Windows.Forms.AutoScaleMode]::Dpi
$form.ClientSize = New-Object System.Drawing.Size(920, 720)
$form.BackColor = $colors.Background
$form.Font = New-Object System.Drawing.Font('Segoe UI', 9.5)

$header = New-Object System.Windows.Forms.Panel
$header.Location = New-Object System.Drawing.Point(0, 0)
$header.Size = New-Object System.Drawing.Size(920, 76)
$header.BackColor = $colors.Header
$form.Controls.Add($header)

$title = New-Object System.Windows.Forms.Label
$title.Text = 'Provider profiles'
$title.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 17)
$title.ForeColor = $colors.Card
$title.Location = New-Object System.Drawing.Point(24, 14)
$title.Size = New-Object System.Drawing.Size(430, 32)
$header.Controls.Add($title)

$subtitle = New-Object System.Windows.Forms.Label
$subtitle.Text = 'Edit connection details here; model switching is limited to OpenCode Go.'
$subtitle.ForeColor = [System.Drawing.Color]::FromArgb(192, 204, 222)
$subtitle.Location = New-Object System.Drawing.Point(26, 46)
$subtitle.Size = New-Object System.Drawing.Size(700, 22)
$header.Controls.Add($subtitle)

$providerList = New-Object System.Windows.Forms.ComboBox
$providerList.DropDownStyle = [System.Windows.Forms.ComboBoxStyle]::DropDownList
$providerList.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 10)
$providerList.Location = New-Object System.Drawing.Point(24, 98)
$providerList.Size = New-Object System.Drawing.Size(280, 32)
$providerList.DisplayMember = 'DisplayName'
$form.Controls.Add($providerList)

$newLabel = New-Object System.Windows.Forms.Label
$newLabel.Text = 'Select + Add provider to create a profile.'
$newLabel.ForeColor = $colors.Muted
$newLabel.Location = New-Object System.Drawing.Point(322, 103)
$newLabel.Size = New-Object System.Drawing.Size(390, 26)
$form.Controls.Add($newLabel)

$duplicateButton = New-Object System.Windows.Forms.Button
$duplicateButton.Text = 'Duplicate selected'
$duplicateButton.Location = New-Object System.Drawing.Point(730, 96)
$duplicateButton.Size = New-Object System.Drawing.Size(166, 34)
$duplicateButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$form.Controls.Add($duplicateButton)

$details = New-Object System.Windows.Forms.GroupBox
$details.Text = 'Provider connection'
$details.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 10)
$details.Location = New-Object System.Drawing.Point(24, 145)
$details.Size = New-Object System.Drawing.Size(872, 220)
$details.ForeColor = $colors.Text
$form.Controls.Add($details)

$providerIdCaption = New-Object System.Windows.Forms.Label
$providerIdCaption.Text = 'Provider ID'
$providerIdCaption.Location = New-Object System.Drawing.Point(18, 30)
$providerIdCaption.Size = New-Object System.Drawing.Size(150, 22)
$details.Controls.Add($providerIdCaption)
$providerIdBox = New-Object System.Windows.Forms.TextBox
$providerIdBox.Location = New-Object System.Drawing.Point(18, 54)
$providerIdBox.Size = New-Object System.Drawing.Size(246, 28)
$details.Controls.Add($providerIdBox)

$displayNameCaption = New-Object System.Windows.Forms.Label
$displayNameCaption.Text = 'Display name'
$displayNameCaption.Location = New-Object System.Drawing.Point(286, 30)
$displayNameCaption.Size = New-Object System.Drawing.Size(180, 22)
$details.Controls.Add($displayNameCaption)
$displayNameBox = New-Object System.Windows.Forms.TextBox
$displayNameBox.Location = New-Object System.Drawing.Point(286, 54)
$displayNameBox.Size = New-Object System.Drawing.Size(270, 28)
$details.Controls.Add($displayNameBox)

$typeCaption = New-Object System.Windows.Forms.Label
$typeCaption.Text = 'Provider type'
$typeCaption.Location = New-Object System.Drawing.Point(578, 30)
$typeCaption.Size = New-Object System.Drawing.Size(250, 22)
$details.Controls.Add($typeCaption)
$typeCombo = New-Object System.Windows.Forms.ComboBox
$typeCombo.DropDownStyle = [System.Windows.Forms.ComboBoxStyle]::DropDownList
$typeCombo.Location = New-Object System.Drawing.Point(578, 54)
$typeCombo.Size = New-Object System.Drawing.Size(270, 28)
$typeCombo.DisplayMember = 'Name'
[void]$typeCombo.Items.Add([pscustomobject]@{ Id = 'opencode_go'; Name = 'OpenCode Go (Responses)' })
[void]$typeCombo.Items.Add([pscustomobject]@{ Id = 'responses'; Name = 'Responses-compatible provider' })
$details.Controls.Add($typeCombo)

$baseUrlCaption = New-Object System.Windows.Forms.Label
$baseUrlCaption.Text = 'Base URL'
$baseUrlCaption.Location = New-Object System.Drawing.Point(18, 98)
$baseUrlCaption.Size = New-Object System.Drawing.Size(150, 22)
$details.Controls.Add($baseUrlCaption)
$baseUrlBox = New-Object System.Windows.Forms.TextBox
$baseUrlBox.Location = New-Object System.Drawing.Point(18, 122)
$baseUrlBox.Size = New-Object System.Drawing.Size(538, 28)
$details.Controls.Add($baseUrlBox)

$wireCaption = New-Object System.Windows.Forms.Label
$wireCaption.Text = 'API protocol'
$wireCaption.Location = New-Object System.Drawing.Point(578, 98)
$wireCaption.Size = New-Object System.Drawing.Size(250, 22)
$details.Controls.Add($wireCaption)
$wireApiCombo = New-Object System.Windows.Forms.ComboBox
$wireApiCombo.DropDownStyle = [System.Windows.Forms.ComboBoxStyle]::DropDownList
$wireApiCombo.Location = New-Object System.Drawing.Point(578, 122)
$wireApiCombo.Size = New-Object System.Drawing.Size(270, 28)
[void]$wireApiCombo.Items.Add('responses')
$details.Controls.Add($wireApiCombo)

$envCaption = New-Object System.Windows.Forms.Label
$envCaption.Text = 'Credential environment variable'
$envCaption.Location = New-Object System.Drawing.Point(18, 166)
$envCaption.Size = New-Object System.Drawing.Size(250, 22)
$details.Controls.Add($envCaption)
$envKeyBox = New-Object System.Windows.Forms.TextBox
$envKeyBox.Location = New-Object System.Drawing.Point(18, 190)
$envKeyBox.Size = New-Object System.Drawing.Size(538, 28)
$envKeyBox.Anchor = [System.Windows.Forms.AnchorStyles]::Left -bor [System.Windows.Forms.AnchorStyles]::Bottom
$details.Controls.Add($envKeyBox)

$instructionsBox = New-Object System.Windows.Forms.TextBox
$instructionsBox.Multiline = $true
$instructionsBox.ScrollBars = [System.Windows.Forms.ScrollBars]::Vertical
$instructionsBox.Location = New-Object System.Drawing.Point(578, 166)
$instructionsBox.Size = New-Object System.Drawing.Size(270, 52)
$instructionsBox.Text = ''
$details.Controls.Add($instructionsBox)

$modelGroup = New-Object System.Windows.Forms.GroupBox
$modelGroup.Text = 'Primary model'
$modelGroup.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 10)
$modelGroup.Location = New-Object System.Drawing.Point(24, 380)
$modelGroup.Size = New-Object System.Drawing.Size(872, 92)
$modelGroup.ForeColor = $colors.Text
$form.Controls.Add($modelGroup)

$modelLabel = New-Object System.Windows.Forms.Label
$modelLabel.Text = 'PRIMARY MODEL'
$modelLabel.Location = New-Object System.Drawing.Point(18, 28)
$modelLabel.Size = New-Object System.Drawing.Size(260, 22)
$modelGroup.Controls.Add($modelLabel)
$modelMeta = New-Object System.Windows.Forms.Label
$modelMeta.Text = 'Model switching is OpenCode Go only'
$modelMeta.ForeColor = $colors.Muted
$modelMeta.Location = New-Object System.Drawing.Point(300, 28)
$modelMeta.Size = New-Object System.Drawing.Size(530, 22)
$modelMeta.TextAlign = [System.Drawing.ContentAlignment]::MiddleRight
$modelGroup.Controls.Add($modelMeta)
$modelCombo = New-Object System.Windows.Forms.ComboBox
$modelCombo.DropDownStyle = [System.Windows.Forms.ComboBoxStyle]::DropDown
$modelCombo.Location = New-Object System.Drawing.Point(18, 52)
$modelCombo.Size = New-Object System.Drawing.Size(830, 28)
$modelGroup.Controls.Add($modelCombo)

$credentialGroup = New-Object System.Windows.Forms.GroupBox
$credentialGroup.Text = 'Credentials (secret values are never written to config.toml, logs, or project files)'
$credentialGroup.Font = New-Object System.Drawing.Font('Segoe UI Semibold', 10)
$credentialGroup.Location = New-Object System.Drawing.Point(24, 486)
$credentialGroup.Size = New-Object System.Drawing.Size(872, 126)
$credentialGroup.ForeColor = $colors.Text
$form.Controls.Add($credentialGroup)

$secretBox = New-Object System.Windows.Forms.TextBox
$secretBox.UseSystemPasswordChar = $true
$secretBox.Location = New-Object System.Drawing.Point(18, 30)
$secretBox.Size = New-Object System.Drawing.Size(270, 28)
$credentialGroup.Controls.Add($secretBox)

$saveSecretButton = New-Object System.Windows.Forms.Button
$saveSecretButton.Text = 'Save system credential'
$saveSecretButton.Location = New-Object System.Drawing.Point(302, 29)
$saveSecretButton.Size = New-Object System.Drawing.Size(174, 30)
$credentialGroup.Controls.Add($saveSecretButton)

$importEnvButton = New-Object System.Windows.Forms.Button
$importEnvButton.Text = 'Import environment'
$importEnvButton.Location = New-Object System.Drawing.Point(486, 29)
$importEnvButton.Size = New-Object System.Drawing.Size(154, 30)
$credentialGroup.Controls.Add($importEnvButton)

$writeEnvButton = New-Object System.Windows.Forms.Button
$writeEnvButton.Text = 'Write user environment'
$writeEnvButton.Location = New-Object System.Drawing.Point(650, 29)
$writeEnvButton.Size = New-Object System.Drawing.Size(198, 30)
$credentialGroup.Controls.Add($writeEnvButton)

$credentialStatus = New-Object System.Windows.Forms.Label
$credentialStatus.Location = New-Object System.Drawing.Point(18, 66)
$credentialStatus.Size = New-Object System.Drawing.Size(560, 24)
$credentialStatus.ForeColor = $colors.Muted
$credentialGroup.Controls.Add($credentialStatus)

$clearCredentialButton = New-Object System.Windows.Forms.Button
$clearCredentialButton.Text = 'Clear system credential'
$clearCredentialButton.Location = New-Object System.Drawing.Point(590, 66)
$clearCredentialButton.Size = New-Object System.Drawing.Size(128, 30)
$credentialGroup.Controls.Add($clearCredentialButton)

$clearEnvButton = New-Object System.Windows.Forms.Button
$clearEnvButton.Text = 'Clear user environment'
$clearEnvButton.Location = New-Object System.Drawing.Point(728, 66)
$clearEnvButton.Size = New-Object System.Drawing.Size(120, 30)
$credentialGroup.Controls.Add($clearEnvButton)

$message = New-Object System.Windows.Forms.Label
$message.Text = 'Changes create a timestamped config backup. Restart Codex after activating a provider.'
$message.Location = New-Object System.Drawing.Point(24, 630)
$message.Size = New-Object System.Drawing.Size(570, 26)
$message.ForeColor = $colors.Muted
$message.AutoEllipsis = $true
$form.Controls.Add($message)

$saveButton = New-Object System.Windows.Forms.Button
$saveButton.Text = 'Save provider'
$saveButton.Location = New-Object System.Drawing.Point(610, 626)
$saveButton.Size = New-Object System.Drawing.Size(120, 38)
$saveButton.BackColor = $colors.Accent
$saveButton.ForeColor = $colors.Card
$saveButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$form.Controls.Add($saveButton)

$activeButton = New-Object System.Windows.Forms.Button
$activeButton.Text = 'Set active'
$activeButton.Location = New-Object System.Drawing.Point(738, 626)
$activeButton.Size = New-Object System.Drawing.Size(96, 38)
$activeButton.BackColor = $colors.Card
$activeButton.ForeColor = $colors.Text
$activeButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$form.Controls.Add($activeButton)

$deleteButton = New-Object System.Windows.Forms.Button
$deleteButton.Text = 'Delete'
$deleteButton.Location = New-Object System.Drawing.Point(842, 626)
$deleteButton.Size = New-Object System.Drawing.Size(54, 38)
$deleteButton.ForeColor = $colors.Danger
$deleteButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$form.Controls.Add($deleteButton)

$closeButton = New-Object System.Windows.Forms.Button
$closeButton.Text = 'Close'
$closeButton.Location = New-Object System.Drawing.Point(842, 674)
$closeButton.Size = New-Object System.Drawing.Size(54, 30)
$closeButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$form.Controls.Add($closeButton)

$providerList.Add_SelectedIndexChanged({
    if (-not $script:loadingProvider -and $null -ne $providerList.SelectedItem) {
        Load-ProviderRecord -Record $providerList.SelectedItem
    }
})
$typeCombo.Add_SelectedIndexChanged({ Update-TypeDefaults })
$envKeyBox.Add_TextChanged({
    $secretBox.Enabled = -not [string]::IsNullOrWhiteSpace($envKeyBox.Text)
    Update-CredentialStatus
})
$saveButton.Add_Click({ Invoke-Safely { Save-ProviderRecord } })
$activeButton.Add_Click({ Invoke-Safely { Invoke-SwitchProvider } })
$deleteButton.Add_Click({ Invoke-Safely { Remove-SelectedProvider } })
$saveSecretButton.Add_Click({ Invoke-Safely { Save-SecretToCredentialManager } })
$importEnvButton.Add_Click({ Invoke-Safely { Import-EnvironmentCredential } })
$writeEnvButton.Add_Click({ Invoke-Safely { Write-SecretToUserEnvironment } })
$clearCredentialButton.Add_Click({ Invoke-Safely { Clear-SystemCredential } })
$clearEnvButton.Add_Click({ Invoke-Safely { Clear-UserEnvironment } })
$closeButton.Add_Click({ $form.Close() })
$duplicateButton.Add_Click({ Invoke-Safely { Duplicate-SelectedProvider } })

Refresh-ProviderList

[System.Windows.Forms.Application]::EnableVisualStyles()
[System.Windows.Forms.Application]::Run($form)
