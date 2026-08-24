@echo off
setlocal

set "SCRIPT_DIR=%~dp0"
set "WIDGET=%SCRIPT_DIR%skills\codex-provider-switcher\scripts\opencode-usage-widget.ps1"

if not exist "%WIDGET%" (
    echo OpenCode usage widget not found:
    echo %WIDGET%
    pause
    exit /b 1
)

start "OpenCode Usage Widget" powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File "%WIDGET%"
exit /b 0
