---
name: codex-provider-switcher
description: Switch the local Codex configuration between the built-in OpenAI/ChatGPT provider and OpenCode Go, and manage the OpenCode-only live usage widget. Use when the user asks to change provider, model, reasoning effort, token usage, balance, or quota status.
---

# Codex Provider Switcher

Use `scripts/switch-provider.ps1` to update the active Codex configuration. User-facing text and launcher files are written in English. The script never prints or edits API key values.

For the provider selector, launch `scripts/provider-switcher-ui.ps1`. It presents `OpenAI / ChatGPT`, `OpenCode Go`, a Responses-compatible model list, and `Apply`. Provider/model changes remain pending until `Apply` is clicked. A successful save creates a timestamped backup; launch the OpenCode usage widget separately when monitoring is needed.

Supported providers:

- `openai`: Codex's built-in OpenAI/ChatGPT service. The provider name is `openai`, not `chatgpt`.
- `opencode_go`: OpenCode Go through `OPENCODE_GO_API_KEY`. Codex custom providers use the Responses wire protocol, so use `gpt-5.6-luna` or `grok-4.5`.

Supported reasoning efforts are `none`, `low`, `medium`, `high`, `xhigh`, and `max`.

## Commands

```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File "<plugin-root>\scripts\provider-switcher-ui.ps1"
powershell -NoProfile -ExecutionPolicy Bypass -File "<plugin-root>\scripts\switch-provider.ps1" -Provider openai -Reasoning max
powershell -NoProfile -ExecutionPolicy Bypass -File "<plugin-root>\scripts\switch-provider.ps1" -Provider opencode_go -Model gpt-5.6-luna -Reasoning max
```

When `-Model` is omitted while staying on the same provider, the current model is preserved. Switching providers selects a provider-specific default. The script updates only top-level `model`, `model_provider`, and `model_reasoning_effort`, leaves provider definitions and credentials untouched, and creates a unique backup unless `-NoBackup` is explicitly used.

## Usage widget workflow

The widget is started only when `model_provider = "opencode_go"` and is stopped when the provider changes to `openai`. It uses `scripts/opencode-usage-core.ps1` for transport, parsing, retry, schema normalization, stale snapshots, and diagnostics; `scripts/opencode-usage-widget.ps1` owns only the WinForms presentation and lifecycle.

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
