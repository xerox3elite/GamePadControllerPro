@echo off
cd /d "%~dp0\.."

echo ╔═══════════════════════════════════════════════════════╗
echo ║   GamePad Controller Pro - Build Script              ║
echo ╚═══════════════════════════════════════════════════════╝
echo.

REM Check if PowerShell is available
where powershell >nul 2>nul
if %errorlevel% neq 0 (
    echo ❌ PowerShell not found!
    echo Please run build\Build.ps1 manually
    pause
    exit /b 1
)

REM Execute PowerShell build script
powershell -ExecutionPolicy Bypass -File "%~dp0Build.ps1"

pause
