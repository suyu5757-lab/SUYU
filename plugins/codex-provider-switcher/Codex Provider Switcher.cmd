@echo off
setlocal

set "SCRIPT_DIR=%~dp0"
set "SWITCHER=%SCRIPT_DIR%skills\codex-provider-switcher\scripts\provider-switcher-ui.ps1"

if not exist "%SWITCHER%" (
    echo Provider switcher not found:
    echo %SWITCHER%
    pause
    exit /b 1
)

start "Codex Provider Switcher" powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File "%SWITCHER%"
exit /b 0
