# 🚀 Installation et Build - GamePad Controller Pro

Write-Host "╔═══════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║   GamePad Controller Pro - Build Script              ║" -ForegroundColor Cyan
Write-Host "╚═══════════════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

# Navigate to project root
$projectRoot = Split-Path -Parent $PSScriptRoot
Set-Location $projectRoot

Write-Host "📁 Project root: $projectRoot" -ForegroundColor Yellow
Write-Host ""

# Check if .NET is installed
Write-Host "⚙️  Checking for .NET 8.0..." -ForegroundColor Yellow

$dotnetVersion = $null
try {
    $dotnetVersion = & dotnet --version 2>$null
} catch {
    $dotnetVersion = $null
}

if ($null -eq $dotnetVersion) {
    Write-Host "❌ .NET 8.0 is not installed!" -ForegroundColor Red
    Write-Host ""
    Write-Host "📥 Please install .NET 8.0 SDK from:" -ForegroundColor Yellow
    Write-Host "   https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor White
    Write-Host ""
    Write-Host "After installation, run this script again." -ForegroundColor Yellow
    Write-Host ""
    
    # Ask if user wants to open download page
    $response = Read-Host "Open download page now? (Y/N)"
    if ($response -eq 'Y' -or $response -eq 'y') {
        Start-Process "https://dotnet.microsoft.com/download/dotnet/8.0"
    }
    
    exit 1
}

Write-Host "✅ .NET version $dotnetVersion found!" -ForegroundColor Green
Write-Host ""

# Clean temp folder
Write-Host "🧹 Cleaning temp files..." -ForegroundColor Yellow
if (Test-Path "temp\obj") {
    Remove-Item -Path "temp\obj" -Recurse -Force -ErrorAction SilentlyContinue
}
Write-Host "✅ Temp files cleaned!" -ForegroundColor Green
Write-Host ""

# Restore packages
Write-Host "📦 Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Package restoration failed!" -ForegroundColor Red
    exit 1
}
Write-Host "✅ Packages restored!" -ForegroundColor Green
Write-Host ""

# Build project
Write-Host "🔨 Building project (Release configuration)..." -ForegroundColor Yellow
dotnet build --configuration Release --no-restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Build failed!" -ForegroundColor Red
    exit 1
}
Write-Host "✅ Build successful!" -ForegroundColor Green
Write-Host ""

# Get the exe path
$exePath = "bin\Release\GamePadControllerPro.exe"
if (Test-Path $exePath) {
    Write-Host "╔═══════════════════════════════════════════════════════╗" -ForegroundColor Green
    Write-Host "║              🎉 BUILD COMPLETE! 🎉                    ║" -ForegroundColor Green
    Write-Host "╚═══════════════════════════════════════════════════════╝" -ForegroundColor Green
    Write-Host ""
    Write-Host "📁 Executable location:" -ForegroundColor Cyan
    Write-Host "   $((Get-Item $exePath).FullName)" -ForegroundColor White
    Write-Host ""
    Write-Host "📁 Config location:" -ForegroundColor Cyan
    Write-Host "   $(Join-Path $projectRoot 'config\appsettings.json')" -ForegroundColor White
    Write-Host ""
    Write-Host "📁 Logs location:" -ForegroundColor Cyan
    Write-Host "   $(Join-Path $projectRoot 'logs')" -ForegroundColor White
    Write-Host ""
    
    $response = Read-Host "🚀 Launch the application now? (Y/N)"
    if ($response -eq 'Y' -or $response -eq 'y') {
        Write-Host "Starting GamePad Controller Pro..." -ForegroundColor Yellow
        Start-Process $exePath
    } else {
        Write-Host ""
        Write-Host "To run later, execute:" -ForegroundColor Yellow
        Write-Host "   .\$exePath" -ForegroundColor White
    }
} else {
    Write-Host "⚠️  Build succeeded but executable not found at expected location." -ForegroundColor Yellow
    Write-Host "   Check the bin folder manually." -ForegroundColor Yellow
}

Write-Host ""
Write-Host "📖 Documentation: docs\START_HERE.md" -ForegroundColor Cyan
Write-Host ""
Write-Host "Press any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
