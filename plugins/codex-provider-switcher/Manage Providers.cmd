@echo off
setlocal
cd /d "%~dp0"
powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File "%~dp0skills\codex-provider-switcher\scripts\provider-manager-ui.ps1"
if errorlevel 1 pause
endlocal
