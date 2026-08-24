---
name: codex-provider-switcher
description: Switch the local Codex configuration between the built-in OpenAI/ChatGPT provider and OpenCode Go, and manage the OpenCode-only live usage widget. Use when the user asks to change provider, model, reasoning effort, token usage, balance, or quota status.
---

# Codex Provider Switcher

Use `scripts/switch-provider.ps1` to update the active Codex configuration. Use `scripts/provider-manager-ui.ps1` to add and edit provider profiles. User-facing text and launcher files are written in English. The scripts never print or edit API key values.

For first-time setup, run `scripts/initialize-opencode-go.ps1` to add the OpenCode Go provider definition without reading or writing the API key. Then launch `scripts/provider-switcher-ui.ps1`. It presents `OpenAI / ChatGPT`, `OpenCode Go`, a live Responses-compatible model list, `Manage Providers`, and `Apply`. Provider/model changes remain pending until `Apply` is clicked. A successful save creates a timestamped backup; the usage widget is launched separately.

Supported providers:

- `openai`: Codex's built-in OpenAI/ChatGPT service. The provider name is `openai`, not `chatgpt`.
- `opencode_go`: OpenCode Go through `OPENCODE_GO_API_KEY` and the Responses wire protocol. The model catalog is fetched from the Go endpoint when available; the switcher does not hard-code a closed model allow-list. Model switching is intentionally limited to this provider because the user uses the OpenCode Go plan.
- Other provider IDs: profiles can be added or edited from `Manage Providers` with a display name, Base URL, the `responses` wire protocol required by the current Codex version, optional credential environment variable, and instructions. They can be activated, but the UI does not apply the OpenCode Go model selector to them.

## Provider manager and credentials

Open `scripts/provider-manager-ui.ps1` or click `Manage Providers` in the main selector. The manager supports:

- adding, editing, activating, and deleting custom provider profiles;
- Provider ID, display name, Provider type, Base URL, API protocol, and environment-variable instructions;
- a primary model field for OpenCode Go only, persisted under the user's local application-data directory;
- environment-variable status and Windows Credential Manager status without showing secret values;
- importing an existing environment value into Windows Credential Manager, saving a masked secret there, writing a secret to the user environment, and clearing either store.

Provider edits create a timestamped `config.toml` backup. Credentials are never written to `config.toml`, logs, project files, or command-line arguments. The active Codex configuration still resolves `env_key` from the process/user/machine environment, so saving a system credential alone does not replace writing the required user environment variable.

Supported reasoning efforts are `none`, `low`, `medium`, `high`, `xhigh`, and `max`.

## Commands

```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File "<skill-root>\scripts\provider-switcher-ui.ps1"
powershell -NoProfile -STA -ExecutionPolicy Bypass -File "<skill-root>\scripts\provider-manager-ui.ps1"
powershell -NoProfile -ExecutionPolicy Bypass -File "<skill-root>\scripts\initialize-opencode-go.ps1"
powershell -NoProfile -ExecutionPolicy Bypass -File "<skill-root>\scripts\switch-provider.ps1" -Provider openai -Reasoning max
powershell -NoProfile -ExecutionPolicy Bypass -File "<skill-root>\scripts\switch-provider.ps1" -Provider opencode_go -Model gpt-5.6-luna -Reasoning max
```

When `-Model` is omitted while staying on the same provider, the current model is preserved. Switching providers selects a provider-specific default. The script updates only top-level `model`, `model_provider`, and `model_reasoning_effort`, leaves provider definitions and credentials untouched, and creates a unique backup unless `-NoBackup` is explicitly used.

## Usage widget workflow

The widget is independent from provider switching and is launched with `scripts/opencode-usage-widget.ps1` or its `.cmd` launcher. It reports `Inactive` when another provider is active. It uses `scripts/opencode-usage-core.ps1` for transport, parsing, retry, schema normalization, stale snapshots, and diagnostics; `scripts/opencode-usage-widget.ps1` owns only the WinForms presentation and lifecycle.

The widget:

- calls official OpenCode usage, credits, and report endpoints only;
- reads the configured environment key without storing or logging it;
- never reads browser cookies and never disables TLS certificate validation;
- shows compact three-period quota cards by default and account/diagnostic details after `Details`;
- refreshes successful data every 15 seconds, retries once, and backs off to 60 seconds after a failure;
- keeps a last successful snapshot as `Stale` when a later refresh fails;
- distinguishes `auth_required`, `tls_error`, `network_error`, `endpoint_unavailable`, `schema_error`, and `inactive` states;
- closes when another provider becomes active and uses a named mutex so only one widget instance runs;
- persists only its position and expanded/collapsed state under the user's local application data folder.

Quota values are normalized from common root/data/result wrappers, camelCase/snake_case names, direct percentages, used/limit pairs, remaining/limit pairs, and ISO or Unix reset timestamps. Invalid or missing values remain unavailable; they are never converted into a false zero.

## Verification

After switching providers, restart Codex and create a new conversation. Run `codex doctor` and verify the Configuration section. Run the pure data tests with:

```powershell
Invoke-Pester -Path "<plugin-root>\tests\opencode-usage-core.Tests.ps1" -PassThru
```

Do not use the `opencode-go` profile when the user wants the built-in OpenAI/ChatGPT provider because that profile forces `model_provider` back to `opencode_go`.
