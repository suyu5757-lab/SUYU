# Codex Provider Switcher

A self-contained Windows PowerShell plugin for switching Codex between the built-in OpenAI/ChatGPT provider and OpenCode Go. It provides a small provider/model selector, safe configuration backups, reasoning-effort control, and an optional live OpenCode Go usage widget.

API keys are never included in this repository. The scripts read credentials from user or machine environment variables and do not print, persist, or copy the key into Codex configuration.

## Features

- Switch between the built-in `openai` provider and `opencode_go`.
- Select a Responses-compatible OpenCode Go model: `gpt-5.6-luna` or `grok-4.5`.
- Set the reasoning effort to `none`, `low`, `medium`, `high`, `xhigh`, or `max`.
- Change only the top-level Codex provider, model, and reasoning settings.
- Create a timestamped `config.toml` backup before each CLI change.
- Keep the provider switcher and the usage widget independent.
- Display rolling five-hour, weekly, and monthly OpenCode Go quota data.
- Show optional balance, account usage, token totals, diagnostics, and reset countdowns.
- Preserve the last successful usage snapshot as clearly labelled `Stale` data after a failed refresh.
- Handle missing credentials, TLS failures, network failures, unavailable endpoints, and schema changes explicitly.
- Use official OpenCode endpoints, normal TLS certificate validation, and no browser-cookie access.

## Requirements

- Windows with Windows PowerShell 5.1 or later.
- A working Codex installation with a writable `config.toml`.
- An OpenCode Go API key only when using the OpenCode Go provider or live widget.
- Pester 5 is recommended for running the test suite.

The project uses WinForms for its graphical tools, so the selector and widget are Windows-only. The command-line provider switcher is also designed for Windows PowerShell.

## Quick start

1. Clone or download the repository into a local folder.
2. Make sure Codex has a valid `config.toml` under `%USERPROFILE%\.codex`, or set `CODEX_HOME` to the folder containing it.
3. If OpenCode Go is needed, store its key in a user environment variable. Replace the placeholder locally; never commit the real value:

   ```powershell
   [Environment]::SetEnvironmentVariable('OPENCODE_GO_API_KEY', 'YOUR_KEY_HERE', 'User')
   ```

   Restart the launcher after changing a user environment variable so the new value is visible to the process.

4. Double-click `Codex Provider Switcher.cmd` or `Launch Provider Switcher.cmd`.
5. Select a provider and model, click `Apply`, restart Codex, and create a new conversation.
6. To monitor OpenCode Go usage, launch `Launch OpenCode Usage Widget.cmd` separately.

The selector never edits API key values. It updates only the top-level `model`, `model_provider`, and `model_reasoning_effort` settings and makes a timestamped backup unless the CLI `-NoBackup` switch is used.

## Command-line usage

Switch to the built-in OpenAI/ChatGPT provider:

```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File ".\scripts\switch-provider.ps1" -Provider openai -Reasoning max
```

Switch to OpenCode Go with an explicit model:

```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File ".\scripts\switch-provider.ps1" -Provider opencode_go -Model gpt-5.6-luna -Reasoning max
```

If `-Model` is omitted while staying on the same provider, the current model is preserved when it is compatible. Switching providers selects the provider-specific default. Run `codex doctor` afterwards and verify the `Configuration` section.

## OpenCode Go usage widget

The widget is launched separately and reports `Inactive` when OpenCode Go is not the active provider. It starts bottom-right, stays on top, can be dragged or resized, and remembers its position and compact/expanded state.

Compact mode shows:

- five-hour, weekly, and monthly usage percentages;
- progress bars and reset countdowns;
- a health state such as `Live`, `Stale`, `Auth required`, `Offline`, or `Schema changed`.

`Details` adds the last update time, balance, total used, current-month token totals, source/HTTP diagnostics, `Refresh`, and `Open Dashboard`. Opening the dashboard does not copy browser sign-in cookies into PowerShell; API access still depends on the configured environment key and the local network/TLS environment.

The parser accepts common response wrappers plus camelCase/snake_case aliases. Missing or invalid values remain unavailable rather than being shown as zero. Credits and report endpoints are optional, so their failure does not hide valid quota data. Successful quota data is refreshed every 15 seconds; failed refreshes retry once and then back off to 60 seconds.

## Credential and repository safety

- Do not put an API key in `config.toml`, a script, a fixture, an issue, or a README.
- The code reads the environment variable named by the active provider definition, normally `OPENCODE_GO_API_KEY`, with `OPENCODE_API_KEY` as a fallback for usage lookup.
- The key is passed only in the in-memory request header and is never logged or written to disk by these scripts.
- TLS certificate validation is not disabled, and browser cookies are never read.
- `.gitignore` excludes common credential files, local Codex configuration, backups, logs, and test output.
- If a real key is ever exposed, revoke or rotate it with the provider immediately before continuing to use the repository.

## Repository layout

```text
.
├── .codex-plugin/plugin.json             Plugin metadata
├── scripts/provider-switcher-ui.ps1     WinForms provider/model selector
├── scripts/switch-provider.ps1          Safe CLI configuration switcher
├── scripts/opencode-usage-core.ps1      Transport, parsing, retry, and diagnostics
├── scripts/opencode-usage-widget.ps1    WinForms usage display and lifecycle
├── skills/codex-provider-switcher/      Codex skill instructions
├── tests/fixtures/                      Credential-free JSON response fixtures
└── tests/opencode-usage-core.Tests.ps1  Pester tests and syntax checks
```

## Tests

Run the pure data-layer tests from the repository root:

```powershell
Invoke-Pester -Path ".\tests\opencode-usage-core.Tests.ps1" -PassThru
```

The suite covers canonical and wrapped response shapes, alias fields, percentage calculations, reset timestamps, invalid schemas, stale snapshots, optional account data, transport diagnostics, and PowerShell syntax. The fixtures contain no credentials.

## Troubleshooting

- `Auth required`: set `OPENCODE_GO_API_KEY` as a user environment variable and restart the launcher, or use `Open Dashboard` and then `Refresh`.
- `TLS / Network error`: check Windows certificate trust, system time, proxy, VPN, and network settings. The widget does not bypass certificate validation.
- `Endpoint unavailable`: the official endpoint returned 404; check the dashboard for service changes.
- `Schema changed`: the response was valid JSON but did not contain recognized quota values. This is intentionally different from zero usage.
- `Stale`: the widget is showing the last successful snapshot and displays its last update time.
- `config.toml` is not writable: launch the `.cmd` file from Windows Explorer or ensure the `CODEX_HOME` directory is writable.
- `switch-provider.ps1 exited with code -196608`: launch it from this repository folder so the quoted script path resolves correctly.

## Project status

This repository contains the current local provider switcher implementation and its credential-free tests. Provider and usage endpoint response formats can change over time; the widget reports schema changes instead of silently fabricating zero usage.
