# ========================================
# GamePadControllerPro - Auto Setup
# ========================================
# Installe automatiquement toutes les dépendances
# ========================================

param(
    [switch]$SkipDotNetCheck
)

$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host " GamePadControllerPro - Installation" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Configuration
$requiredDotNetVersion = "8.0"
$projectPath = Split-Path $PSScriptRoot -Parent
$buildOutputPath = Join-Path $projectPath "bin\Release\net8.0-windows"
$installerUrl = "https://dotnet.microsoft.com/download/dotnet/thank-you/sdk-8.0.403-windows-x64-installer"
$dotnetInstallerPath = Join-Path $env:TEMP "dotnet-sdk-8.0-installer.exe"

# ========================================
# Fonction: Vérifier .NET SDK
# ========================================
function Test-DotNetSDK {
    Write-Host "[*] Verification de .NET SDK..." -ForegroundColor Cyan
    
    try {
        $dotnetVersion = & dotnet --version 2>$null
        if ($LASTEXITCODE -eq 0) {
            Write-Host "[OK] .NET SDK trouve: version $dotnetVersion" -ForegroundColor Green
            
            $major = [int]($dotnetVersion.Split('.')[0])
            if ($major -ge 8) {
                Write-Host "[OK] Version compatible (.NET 8+)" -ForegroundColor Green
                return $true
            } else {
                Write-Host "[!] Version trop ancienne (besoin .NET 8+)" -ForegroundColor Yellow
                return $false
            }
        }
    } catch {
        Write-Host "[X] .NET SDK non trouve" -ForegroundColor Red
        return $false
    }
    
    return $false
}

# ========================================
# Fonction: Télécharger .NET SDK
# ========================================
function Get-DotNetSDK {
    Write-Host ""
    Write-Host "[*] Telechargement de .NET 8.0 SDK..." -ForegroundColor Cyan
    Write-Host "    URL: $installerUrl" -ForegroundColor Gray
    Write-Host ""
    
    try {
        # Télécharger l'installateur
        $webClient = New-Object System.Net.WebClient
        $webClient.DownloadFile($installerUrl, $dotnetInstallerPath)
        
        Write-Host "[OK] Telechargement termine" -ForegroundColor Green
        Write-Host "     Fichier: $dotnetInstallerPath" -ForegroundColor Gray
        return $true
    } catch {
        Write-Host "[X] Erreur de telechargement: $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

# ========================================
# Fonction: Installer .NET SDK
# ========================================
function Install-DotNetSDK {
    Write-Host ""
    Write-Host "[*] Installation de .NET 8.0 SDK..." -ForegroundColor Cyan
    Write-Host "    [!] Cela peut prendre quelques minutes..." -ForegroundColor Yellow
    Write-Host ""
    
    try {
        # Lancer l'installateur en mode silencieux
        $process = Start-Process -FilePath $dotnetInstallerPath -ArgumentList "/quiet", "/norestart" -Wait -PassThru
        
        if ($process.ExitCode -eq 0) {
            Write-Host "[OK] .NET SDK installe avec succes!" -ForegroundColor Green
            
            # Recharger les variables d'environnement
            Write-Host "[*] Rechargement des variables d'environnement..." -ForegroundColor Cyan
            $env:Path = [System.Environment]::GetEnvironmentVariable("Path","Machine") + ";" + [System.Environment]::GetEnvironmentVariable("Path","User")
            
            # Nettoyer l'installateur
            Remove-Item $dotnetInstallerPath -Force -ErrorAction SilentlyContinue
            
            return $true
        } else {
            Write-Host "[X] Erreur lors de l'installation (Code: $($process.ExitCode))" -ForegroundColor Red
            return $false
        }
    } catch {
        Write-Host "[X] Erreur: $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

# ========================================
# Fonction: Restaurer les packages NuGet
# ========================================
function Restore-NuGetPackages {
    Write-Host ""
    Write-Host "[*] Restauration des packages NuGet..." -ForegroundColor Cyan
    
    try {
        Set-Location $projectPath
        & dotnet restore GamePadControllerPro.csproj --verbosity quiet
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host "[OK] Packages restaures" -ForegroundColor Green
            return $true
        } else {
            Write-Host "[X] Erreur lors de la restauration" -ForegroundColor Red
            return $false
        }
    } catch {
        Write-Host "[X] Erreur: $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

# ========================================
# Fonction: Compiler l'application
# ========================================
function Build-Application {
    Write-Host ""
    Write-Host "[*] Compilation de GamePadControllerPro..." -ForegroundColor Cyan
    
    try {
        Set-Location $projectPath
        
        # Build en mode Release
        & dotnet build GamePadControllerPro.csproj -c Release --verbosity quiet
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host "[OK] Compilation reussie!" -ForegroundColor Green
            Write-Host "     Output: $buildOutputPath" -ForegroundColor Gray
            return $true
        } else {
            Write-Host "[X] Erreur de compilation" -ForegroundColor Red
            return $false
        }
    } catch {
        Write-Host "[X] Erreur: $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

# ========================================
# Fonction: Lancer l'application
# ========================================
function Start-Application {
    Write-Host ""
    Write-Host "[*] Lancement de GamePadControllerPro..." -ForegroundColor Cyan
    
    try {
        $exePath = Join-Path $buildOutputPath "GamePadControllerPro.exe"
        
        if (Test-Path $exePath) {
            Write-Host "[OK] Demarrage de l'application..." -ForegroundColor Green
            Write-Host ""
            
            Start-Process -FilePath $exePath
            return $true
        } else {
            Write-Host "[X] Fichier .exe non trouve: $exePath" -ForegroundColor Red
            return $false
        }
    } catch {
        Write-Host "[X] Erreur: $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

# ========================================
# PROCESSUS D'INSTALLATION
# ========================================

# Étape 1: Vérifier .NET SDK
if (-not $SkipDotNetCheck) {
    $hasDotNet = Test-DotNetSDK
    
    if (-not $hasDotNet) {
        Write-Host ""
        Write-Host "[!] .NET 8.0 SDK est requis pour compiler l'application" -ForegroundColor Yellow
        Write-Host ""
        Write-Host "*** INSTALLATION RECOMMANDEE ***" -ForegroundColor Green
        Write-Host "L'installation de .NET 8.0 SDK est fortement recommandee." -ForegroundColor Green
        Write-Host "Cela ne prendra que quelques minutes." -ForegroundColor Green
        Write-Host ""
        $response = Read-Host "Voulez-vous installer .NET 8.0 SDK maintenant? (O/N) [Recommande: O]"
        
        if ($response -match '^[OoYy]') {
            # Télécharger et installer
            if (Get-DotNetSDK) {
                if (Install-DotNetSDK) {
                    Write-Host ""
                    Write-Host "[OK] Installation terminee!" -ForegroundColor Green
                } else {
                    Write-Host ""
                    Write-Host "[X] L'installation a echoue." -ForegroundColor Red
                    Write-Host "[i] Vous pouvez installer manuellement: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
                    exit 1
                }
            } else {
                Write-Host ""
                Write-Host "[X] Le telechargement a echoue." -ForegroundColor Red
                Write-Host "[i] Telechargez manuellement: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
                exit 1
            }
        } else {
            Write-Host ""
            Write-Host "[X] Installation annulee." -ForegroundColor Red
            Write-Host "[i] Installez .NET 8.0 SDK: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
            exit 1
        }
    }
} else {
    Write-Host "[i] Verification .NET ignoree (SkipDotNetCheck)" -ForegroundColor Yellow
}

# Étape 2: Restaurer les packages
if (-not (Restore-NuGetPackages)) {
    Write-Host ""
    Write-Host "[X] Impossible de restaurer les packages NuGet" -ForegroundColor Red
    exit 1
}

# Étape 3: Compiler
if (-not (Build-Application)) {
    Write-Host ""
    Write-Host "[X] La compilation a echoue" -ForegroundColor Red
    exit 1
}

# Étape 4: Lancer
Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host " [OK] INSTALLATION TERMINEE!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""

$response = Read-Host "Voulez-vous lancer GamePadControllerPro maintenant? (O/N)"
if ($response -match '^[OoYy]') {
    Start-Application
    
    Write-Host ""
    Write-Host "[OK] Application lancee!" -ForegroundColor Green
    Write-Host ""
    Write-Host "[i] Pour relancer plus tard, utilisez:" -ForegroundColor Cyan
    Write-Host "    $buildOutputPath\GamePadControllerPro.exe" -ForegroundColor White
} else {
    Write-Host ""
    Write-Host "[i] Pour lancer plus tard, executez:" -ForegroundColor Cyan
    Write-Host "    $buildOutputPath\GamePadControllerPro.exe" -ForegroundColor White
}

Write-Host ""
Write-Host "Profitez de GamePadControllerPro!" -ForegroundColor Cyan
Write-Host ""
