@echo off
setlocal

set "SCRIPT_DIR=%~dp0"
set "SETUP=%SCRIPT_DIR%skills\codex-provider-switcher\scripts\initialize-opencode-go.ps1"

if not exist "%SETUP%" (
    echo Provider setup script not found:
    echo %SETUP%
    pause
    exit /b 1
)

powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%SETUP%"
set "EXIT_CODE=%errorlevel%"
if not "%EXIT_CODE%"=="0" pause
exit /b %EXIT_CODE%
