#Requires -Version 5.1

$configPath = Join-Path $PSScriptRoot '..\skills\codex-provider-switcher\scripts\provider-config.ps1'
. $configPath

Describe 'Codex provider configuration editing' {
    BeforeEach {
        $script:sample = @'
model = "gpt-5.6-sol"
model_provider = "openai"

[model_providers.opencode_go]
name = "OpenCode Go"
base_url = "https://opencode.ai/zen/go/v1"
env_key = "OPENCODE_GO_API_KEY"
wire_api = "responses"
unknown_field = "preserve-me"

[model_providers.local_responses]
name = "Local Responses"
base_url = "http://127.0.0.1:4096/v1"
wire_api = "responses"
'@
    }

    It 'reads all provider definitions without reading secret values' {
        $definitions = @(Get-CodexProviderDefinitions -Content $sample)

        $definitions.Count | Should Be 2
        ($definitions | Where-Object Id -eq 'opencode_go').WireApi | Should Be 'responses'
        ($definitions | Where-Object Id -eq 'local_responses').BaseUrl | Should Be 'http://127.0.0.1:4096/v1'
        ($definitions | ConvertTo-Json -Depth 4) | Should Not Match 'unknown_field'
    }

    It 'updates a provider while preserving unknown TOML fields' {
        $updated = Set-CodexProviderDefinitionInContent `
            -Content $sample `
            -ProviderId 'opencode_go' `
            -Name 'OpenCode Go Updated' `
            -BaseUrl 'https://opencode.ai/zen/go/v1' `
            -WireApi 'responses' `
            -EnvKey 'OPENCODE_GO_API_KEY' `
            -EnvKeyInstructions 'Keep the key private.'

        $updated | Should Match 'name = "OpenCode Go Updated"'
        $updated | Should Match 'unknown_field = "preserve-me"'
    }

    It 'adds and removes a provider block' {
        $added = Set-CodexProviderDefinitionInContent `
            -Content $sample `
            -ProviderId 'new_provider' `
            -Name 'New Provider' `
            -BaseUrl 'https://example.test/v1' `
            -WireApi 'responses' `
            -EnvKey 'NEW_PROVIDER_KEY' `
            -EnvKeyInstructions 'Set the key.'
        $added | Should Match '\[model_providers\.new_provider\]'

        $removed = Remove-CodexProviderDefinitionFromContent -Content $added -ProviderId 'local_responses'
        $removed | Should Not Match '\[model_providers\.local_responses\]'
        $removed | Should Match '\[model_providers\.opencode_go\]'
    }

    It 'rejects unsafe provider identifiers and unsupported protocols' {
        $invalidIdThrew = $false
        try {
            Set-CodexProviderDefinitionInContent -Content $sample -ProviderId 'not.valid' -Name 'Bad' -BaseUrl 'https://example.test' -WireApi 'responses' | Out-Null
        }
        catch {
            $invalidIdThrew = $true
        }
        $invalidIdThrew | Should Be $true

        $invalidProtocolThrew = $false
        try {
            Set-CodexProviderDefinitionInContent -Content $sample -ProviderId 'bad_protocol' -Name 'Bad' -BaseUrl 'https://example.test' -WireApi 'chat' | Out-Null
        }
        catch {
            $invalidProtocolThrew = $true
        }
        $invalidProtocolThrew | Should Be $true
    }
}
