@echo off
REM ========================================
REM GamePadControllerPro - Auto Setup
REM ========================================

echo.
echo ========================================
echo  GamePadControllerPro - Installation
echo ========================================
echo.
echo Ce script va:
echo   - Verifier .NET 8.0 SDK
echo   - Installer .NET si necessaire
echo   - Compiler l'application
echo   - Lancer GamePadControllerPro
echo.
echo Appuyez sur une touche pour continuer...
pause >nul

echo.
echo Lancement du setup...
echo.

REM Exécuter le script PowerShell en mode Administrateur
powershell.exe -ExecutionPolicy Bypass -File "%~dp0Setup.ps1"

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ========================================
    echo  ERREUR DURANT L'INSTALLATION
    echo ========================================
    echo.
    pause
    exit /b 1
)

echo.
pause
