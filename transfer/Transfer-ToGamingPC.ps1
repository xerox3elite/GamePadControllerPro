# ========================================
# Transfer GamePadControllerPro to Gaming PC
# ========================================
# Source: tommypcp (10.229.49.168)
# Destination: Tommy (10.117.34.157)
# ========================================

param(
    [string]$DestinationPC = "10.117.34.157",
    [string]$DestinationHostname = "Tommy",
    [string]$SourceZipPath = "C:\Users\xerox\Desktop\GamePadControllerPro_v1.0.zip",
    [string]$DestinationFolder = "C:\Users\xerox\Desktop\GamePadControllerPro",
    [switch]$UseCredentials
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host " Transfer GamePadControllerPro" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Source PC    : tommypcp" -ForegroundColor Yellow
Write-Host "Destination  : $DestinationHostname ($DestinationPC)" -ForegroundColor Yellow
Write-Host "File         : $SourceZipPath" -ForegroundColor Yellow
Write-Host ""

# Test if source file exists
if (-not (Test-Path $SourceZipPath)) {
    Write-Host "❌ ERREUR: Le fichier source n'existe pas!" -ForegroundColor Red
    Write-Host "   Chemin: $SourceZipPath" -ForegroundColor Red
    exit 1
}

$fileSize = (Get-Item $SourceZipPath).Length / 1MB
Write-Host "✅ Fichier trouvé (Taille: $([math]::Round($fileSize, 2)) MB)" -ForegroundColor Green
Write-Host ""

# Test connectivity
Write-Host "🔍 Test de connexion vers $DestinationPC..." -ForegroundColor Cyan
if (Test-Connection -ComputerName $DestinationPC -Count 2 -Quiet) {
    Write-Host "✅ Ping réussi!" -ForegroundColor Green
} else {
    Write-Host "❌ ERREUR: Impossible de joindre le PC distant!" -ForegroundColor Red
    Write-Host "   Vérifiez que le PC gamer est allumé et sur le même réseau." -ForegroundColor Yellow
    exit 1
}
Write-Host ""

# Prepare credentials if needed
$credential = $null
if ($UseCredentials) {
    Write-Host "🔑 Entrez les identifiants pour $DestinationHostname..." -ForegroundColor Cyan
    $credential = Get-Credential -Message "Identifiants pour $DestinationHostname"
}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host " Méthode de transfert" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Choisissez la méthode de transfert:" -ForegroundColor Yellow
Write-Host "  [1] PowerShell Remoting (WinRM)" -ForegroundColor White
Write-Host "  [2] Partage réseau UNC (\\$DestinationPC\C$)" -ForegroundColor White
Write-Host "  [3] Serveur HTTP temporaire (Python)" -ForegroundColor White
Write-Host ""
$method = Read-Host "Entrez votre choix (1-3)"

switch ($method) {
    "1" {
        Write-Host ""
        Write-Host "📡 Méthode: PowerShell Remoting" -ForegroundColor Cyan
        Write-Host ""
        Write-Host "⚠️  Cette méthode nécessite:" -ForegroundColor Yellow
        Write-Host "   - WinRM activé sur le PC gamer" -ForegroundColor Yellow
        Write-Host "   - Exécuter sur le PC gamer: Enable-PSRemoting -Force" -ForegroundColor Yellow
        Write-Host ""
        
        try {
            # Test WinRM
            Write-Host "🔍 Test WinRM..." -ForegroundColor Cyan
            $sessionParams = @{
                ComputerName = $DestinationPC
                ErrorAction = 'Stop'
            }
            if ($credential) {
                $sessionParams.Credential = $credential
            }
            
            $session = New-PSSession @sessionParams
            Write-Host "✅ Session PowerShell établie!" -ForegroundColor Green
            Write-Host ""
            
            # Create destination folder
            Write-Host "📁 Création du dossier de destination..." -ForegroundColor Cyan
            Invoke-Command -Session $session -ScriptBlock {
                param($folder)
                if (-not (Test-Path $folder)) {
                    New-Item -ItemType Directory -Path $folder -Force | Out-Null
                }
            } -ArgumentList $DestinationFolder
            Write-Host "✅ Dossier créé: $DestinationFolder" -ForegroundColor Green
            Write-Host ""
            
            # Copy file
            Write-Host "📦 Transfert du fichier..." -ForegroundColor Cyan
            $destZipPath = Join-Path $DestinationFolder "GamePadControllerPro_v1.0.zip"
            Copy-Item -Path $SourceZipPath -Destination $destZipPath -ToSession $session -Force
            Write-Host "✅ Transfert terminé!" -ForegroundColor Green
            Write-Host ""
            
            # Extract on remote PC
            Write-Host "📂 Extraction sur le PC distant..." -ForegroundColor Cyan
            Invoke-Command -Session $session -ScriptBlock {
                param($zipPath, $destFolder)
                $extractFolder = Join-Path $destFolder "GamePadControllerPro"
                if (Test-Path $extractFolder) {
                    Remove-Item -Path $extractFolder -Recurse -Force
                }
                Expand-Archive -Path $zipPath -DestinationPath $extractFolder -Force
                Write-Host "✅ Extraction terminée!" -ForegroundColor Green
                Write-Host "📍 Emplacement: $extractFolder" -ForegroundColor Yellow
            } -ArgumentList $destZipPath, $DestinationFolder
            
            Remove-PSSession -Session $session
            
            Write-Host ""
            Write-Host "========================================" -ForegroundColor Green
            Write-Host " ✅ TRANSFERT RÉUSSI!" -ForegroundColor Green
            Write-Host "========================================" -ForegroundColor Green
            Write-Host "Le projet est maintenant sur votre PC gamer." -ForegroundColor White
            Write-Host ""
            
        } catch {
            Write-Host "❌ ERREUR PowerShell Remoting: $($_.Exception.Message)" -ForegroundColor Red
            Write-Host ""
            Write-Host "💡 Solution: Sur le PC gamer, ouvrez PowerShell en Admin et exécutez:" -ForegroundColor Yellow
            Write-Host "   Enable-PSRemoting -Force" -ForegroundColor White
            Write-Host "   Set-Item WSMan:\localhost\Client\TrustedHosts -Value '*' -Force" -ForegroundColor White
            exit 1
        }
    }
    
    "2" {
        Write-Host ""
        Write-Host "🌐 Méthode: Partage réseau UNC" -ForegroundColor Cyan
        Write-Host ""
        
        try {
            $uncPath = "\\$DestinationPC\C$\Users\xerox\Desktop\GamePadControllerPro"
            
            Write-Host "📁 Création du dossier distant..." -ForegroundColor Cyan
            if (-not (Test-Path $uncPath)) {
                New-Item -ItemType Directory -Path $uncPath -Force | Out-Null
            }
            Write-Host "✅ Dossier accessible" -ForegroundColor Green
            Write-Host ""
            
            Write-Host "📦 Copie du fichier via UNC..." -ForegroundColor Cyan
            $destZipPath = Join-Path $uncPath "GamePadControllerPro_v1.0.zip"
            Copy-Item -Path $SourceZipPath -Destination $destZipPath -Force
            Write-Host "✅ Copie terminée!" -ForegroundColor Green
            Write-Host ""
            
            Write-Host "========================================" -ForegroundColor Green
            Write-Host " ✅ TRANSFERT RÉUSSI!" -ForegroundColor Green
            Write-Host "========================================" -ForegroundColor Green
            Write-Host "Fichier copié vers: $destZipPath" -ForegroundColor White
            Write-Host ""
            Write-Host "📋 Prochaines étapes sur le PC gamer:" -ForegroundColor Yellow
            Write-Host "   1. Extraire: $destZipPath" -ForegroundColor White
            Write-Host "   2. Installer .NET 8.0 SDK" -ForegroundColor White
            Write-Host "   3. Exécuter: build\Build.bat" -ForegroundColor White
            Write-Host ""
            
        } catch {
            Write-Host "❌ ERREUR partage réseau: $($_.Exception.Message)" -ForegroundColor Red
            Write-Host ""
            Write-Host "💡 Solution: Sur le PC gamer, activez le partage C$:" -ForegroundColor Yellow
            Write-Host "   - Panneau de configuration → Réseau → Partage avancé" -ForegroundColor White
            Write-Host "   - Activer la découverte réseau et le partage de fichiers" -ForegroundColor White
            exit 1
        }
    }
    
    "3" {
        Write-Host ""
        Write-Host "🌐 Méthode: Serveur HTTP temporaire" -ForegroundColor Cyan
        Write-Host ""
        Write-Host "📡 Démarrage d'un serveur HTTP sur le port 8000..." -ForegroundColor Cyan
        Write-Host ""
        Write-Host "Sur votre PC gamer, ouvrez PowerShell et exécutez:" -ForegroundColor Yellow
        Write-Host ""
        Write-Host "   `$url = 'http://10.229.49.168:8000/GamePadControllerPro_v1.0.zip'" -ForegroundColor White
        Write-Host "   `$dest = 'C:\Users\xerox\Desktop\GamePadControllerPro_v1.0.zip'" -ForegroundColor White
        Write-Host "   Invoke-WebRequest -Uri `$url -OutFile `$dest" -ForegroundColor White
        Write-Host "   Expand-Archive -Path `$dest -DestinationPath 'C:\Users\xerox\Desktop\GamePadControllerPro'" -ForegroundColor White
        Write-Host ""
        Write-Host "Appuyez sur Ctrl+C ici pour arrêter le serveur une fois le téléchargement terminé." -ForegroundColor Yellow
        Write-Host ""
        
        # Start HTTP server using Python or .NET
        $desktopPath = Split-Path $SourceZipPath -Parent
        
        if (Get-Command python -ErrorAction SilentlyContinue) {
            Set-Location $desktopPath
            python -m http.server 8000
        } else {
            Write-Host "❌ Python n'est pas installé." -ForegroundColor Red
            Write-Host "💡 Utilisez la méthode 1 ou 2 à la place." -ForegroundColor Yellow
            exit 1
        }
    }
    
    default {
        Write-Host "❌ Choix invalide!" -ForegroundColor Red
        exit 1
    }
}
