# Codex Provider Switcher

This Windows plugin manages Codex provider profiles, switches between the built-in OpenAI/ChatGPT provider and OpenCode Go, and provides an OpenCode-only usage widget. Launchers resolve the PowerShell scripts relative to this folder, so the path may contain spaces.

## Install and first-time setup

The plugin package is installed through its local Codex marketplace. See the bundle-level `README.md` for the exact marketplace commands. After installation, run `Setup Codex Provider Switcher.cmd` once, or run `skills\codex-provider-switcher\scripts\initialize-opencode-go.ps1`, to add the OpenCode Go provider definition. This setup never reads, writes, or displays an API key.

Before selecting OpenCode Go, set `OPENCODE_GO_API_KEY` as a user environment variable and restart the launcher. The setup command reports only whether the variable is present.

## Launch

```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File ".\skills\codex-provider-switcher\scripts\provider-switcher-ui.ps1"
```

The provider switcher and usage widget are independent. To launch the usage widget, double-click `Launch OpenCode Usage Widget.cmd`; changing provider configuration does not start or stop the widget.

The selector exposes `OpenAI / ChatGPT` and `OpenCode Go`. Click `Manage Providers` to add or edit provider profiles. The editor covers Provider ID, display name, Provider type, Base URL, and the Responses API protocol required by the current Codex version, plus primary model, credential environment variable, and instructions. The live OpenCode Go model catalog is used when available, with a small offline fallback; only OpenCode Go changes the active Codex model. The selector creates a timestamped config backup and never writes secret values to `config.toml`. Restart Codex and create a new conversation after switching.

Credential actions are deliberately separate: `Import environment` copies the current environment value into Windows Credential Manager without displaying it; `Save system credential` stores the masked input in Credential Manager; `Write user environment` updates the user environment so Codex can resolve `env_key`; and the clear actions affect only the selected storage. New processes may need to be restarted after environment changes.

## OpenCode Go usage widget

The widget is launched separately from the provider switcher. It is always on top, starts bottom-right by default, can be dragged and resized from its edges/corners, adapts typography and layout to the current size, remembers its position and compact/expanded state, and reports `Inactive` when OpenCode Go is not the active provider.

Compact mode shows:

- `5-HOUR USAGE`
- `WEEKLY USAGE`
- `MONTHLY USAGE`
- the live percentage, progress bar, and reset countdown for each period
- a visible health state such as `Live`, `Stale`, `Auth required`, `Offline`, or `Schema changed`

Click `Details` to show the last update time, balance, total used, current-month tokens, source/HTTP diagnostics, `Refresh`, and `Open Dashboard`. `Open Dashboard` opens the official page and starts one API refresh, but browser sign-in cookies are never copied into PowerShell; API access still depends on `OPENCODE_GO_API_KEY` and the local TLS/network environment.

The data layer in `skills\codex-provider-switcher\scripts\opencode-usage-core.ps1` uses only official OpenCode endpoints. It reads the environment variable named by the active provider definition, normally `OPENCODE_GO_API_KEY`, with `OPENCODE_API_KEY` as a fallback. It never prints the key, stores the key, reads browser cookies, or disables TLS certificate validation.

The quota parser accepts common response wrappers and camelCase/snake_case variants. Missing or invalid values remain unavailable rather than being presented as zero. A successful quota response is kept as `Stale` data when a later refresh fails; stale data is never labelled live. Credits and report endpoints are optional, so their failure does not hide working quota data.

## Diagnostics

- `Auth required`: the key is missing or OpenCode returned 401/403. Set the key or use `Open Dashboard`, then click `Refresh`.
- `TLS / Network error`: the secure connection failed. Check Windows certificate trust, system time, proxy, VPN, and network settings; the widget does not bypass certificate validation.
- `Offline`: the request timed out or failed after the retry.
- `Endpoint unavailable`: the endpoint returned 404.
- `Schema changed`: the response was valid JSON but contained no recognized quota values. This is intentionally different from zero usage.
- `Stale`: the widget is showing the last successful snapshot and displays its last update time.

The widget retries a failed request once, refreshes successful data every 15 seconds, and backs off to 60 seconds after an unsuccessful refresh. Manual `Refresh` never starts a concurrent request.

## Commands

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File ".\skills\codex-provider-switcher\scripts\switch-provider.ps1" -Provider openai -Reasoning max
powershell -NoProfile -ExecutionPolicy Bypass -File ".\skills\codex-provider-switcher\scripts\switch-provider.ps1" -Provider opencode_go -Model gpt-5.6-luna -Reasoning max
powershell -NoProfile -STA -ExecutionPolicy Bypass -File ".\skills\codex-provider-switcher\scripts\provider-manager-ui.ps1"
```

For verification, run `codex doctor` and check the `Configuration` section for the active provider/model pair.

## Tests

The pure data layer has Pester coverage for canonical and wrapped response shapes, percentage calculations, reset timestamps, invalid schemas, stale snapshots, optional account data, and PowerShell syntax:

```powershell
Invoke-Pester -Path ".\tests" -PassThru
```

Fixtures under `tests\fixtures` contain no credentials.

## Troubleshooting the selector

If the UI reports `switch-provider.ps1 exited with code -196608`, launch it from this folder so the script path is quoted correctly. If `config.toml` is not writable, launch the `.cmd` file from Windows Explorer or allow the `CODEX_HOME` directory to be writable. The switcher preserves the existing config and creates a backup before changing provider settings.
