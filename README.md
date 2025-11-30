# 🎮 GamePad Controller Pro

**Version 2.1.0** - Application professionnelle de gestion et calibration de manette Xbox avec auto-update et bibliothèque de jeux

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows-0078D6)](https://www.microsoft.com/windows)
[![Version](https://img.shields.io/badge/version-2.1.0-green)](https://github.com)

---

## 🆕 Nouveautés Version 2.1.0

### ✨ Fonctionnalités Majeures Ajoutées :

- 🔄 **Auto-Update System** - Mise à jour automatique via GitHub Releases
- 📚 **Game Library** - Bibliothèque de jeux avec profils personnalisés par jeu
- 🎯 **Visual Calibration** - Calibration 6 rotations avec overlay temps réel (comme hardwaretester.com)
- 🟢🟠🔴 **Enhanced Status** - 3 états : Connected / Disabled / Disconnected
- ⚙️ **Per-Game Profiles** - Configuration personnalisée par jeu (résout le problème BF6)

👉 **[Lire le détail complet des nouvelles fonctionnalités](docs/NEW_FEATURES.md)**

---

## 📁 Structure du Projet

```
GamePadControllerPro/
├── 📂 Services/               # Services singleton
│   ├── GamepadService.cs      # Gestion XInput
│   ├── CalibrationService.cs  # Calibration 6 rotations
│   ├── GameLibraryService.cs  # 🆕 Bibliothèque de jeux
│   ├── UpdateService.cs       # 🆕 Auto-update GitHub
│   ├── SettingsManager.cs     # Configuration
│   ├── ThemeManager.cs        # Thèmes visuels
│   └── StartupManager.cs      # Démarrage Windows
│
├── 📂 Models/                 # Modèles de données
│   ├── AppModels.cs           # Settings, JoystickState
│   ├── GameLibraryModels.cs   # 🆕 GameEntry, GameProfile
│   └── ControllerType.cs      # Types de manettes
│
├── 📂 Controls/               # Contrôles utilisateur
│   ├── ControllerVisualizer.xaml       # Visualisation sticks
│   ├── StickCalibrationVisualizer.xaml # 🆕 Overlay calibration
│   ├── GameLibraryView.xaml            # 🆕 Bibliothèque UI
│   └── GameProfileWindow.xaml          # 🆕 Éditeur profil jeu
│
├── 📂 Themes/                 # Thèmes XAML
│   ├── CyberpunkBlue.xaml     # Thème par défaut
│   ├── NeonPurple.xaml
│   ├── MatrixGreen.xaml
│   └── DarkRed.xaml
│
├── 📂 config/                 # Configuration
│   ├── appsettings.json       # Configuration générale
│   ├── gameprofiles.json      # 🆕 Profils de jeux
│   └── gamelibrarysettings.json # 🆕 Config bibliothèque
│
├── 📂 docs/                   # Documentation complète
│   ├── NEW_FEATURES.md        # 🆕 Nouveautés v2.1.0
│   ├── QUICK_SETUP.md         # 🆕 Guide configuration rapide
│   ├── SESSION_SUMMARY.md     # 🆕 Résumé session dev
│   ├── GITHUB_SETUP_REQUIRED.md # 🆕 Config GitHub (IMPORTANT!)
│   ├── START_HERE.md          # ⭐ COMMENCER ICI
│   └── technical/             # Documentation technique
│
├── 📂 build/                  # Scripts de build
│   ├── Build.bat              # Build Windows
│   └── Build.ps1              # Build PowerShell
│
├── 📂 logs/                   # Logs automatiques
│
├── MainWindow.xaml            # Fenêtre principale avec TabControl
├── UpdateWindow.xaml          # 🆕 Fenêtre notification update
├── ControllerOverlay.xaml     # Overlay streaming
├── GamePadControllerPro.csproj # Fichier projet
└── .gitignore

---

## 🚀 Démarrage Rapide

### 1️⃣ Prérequis
- **Windows 10/11**
- **.NET 8.0 SDK** → [Télécharger](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Manette Xbox** (XInput compatible)

### 2️⃣ Build
```bash
# Double-clic sur :
build\Build.bat

# Ou en PowerShell :
.\build\Build.ps1

# Ou via dotnet CLI :
dotnet build GamePadControllerPro.csproj --configuration Release
```

### 3️⃣ Exécution
```
bin\Release\Debug\win-x64\GamePadControllerPro.exe
```

### 4️⃣ Configuration Auto-Update (IMPORTANT pour déploiement)
⚠️ **REQUIS** pour activer le système de mise à jour automatique :

1. Lire **[GITHUB_SETUP_REQUIRED.md](docs/GITHUB_SETUP_REQUIRED.md)** (ACTION REQUISE)
2. Créer repository GitHub
3. Modifier `Services/UpdateService.cs` ligne 30 avec votre username GitHub
4. Recompiler et créer release v2.1.0

👉 **[Guide détaillé de configuration](docs/GITHUB_SETUP_REQUIRED.md)**

---

## 📖 Documentation

| Document | Description |
|----------|-------------|
| **[📍 START_HERE](docs/START_HERE.md)** | **⭐ COMMENCER ICI - Guide ultra rapide** |
| **[🔄 NEW_FEATURES](docs/NEW_FEATURES.md)** | **🆕 Nouvelles fonctionnalités v2.1.0** |
| **[⚙️ QUICK_SETUP](docs/QUICK_SETUP.md)** | **🆕 Configuration rapide (Update + Game Library)** |
| **[⚠️ GITHUB_SETUP](docs/GITHUB_SETUP_REQUIRED.md)** | **🆕 Configuration GitHub (REQUIS)** |
| [📝 SESSION_SUMMARY](docs/SESSION_SUMMARY.md) | 🆕 Résumé session développement |
| [📘 README](docs/README.md) | Documentation complète |
| [⚡ Quick Start](docs/user-guide/QUICK_START.md) | Guide rapide d'utilisation |
| [📝 Important Notes](docs/user-guide/IMPORTANT_NOTES.md) | Notes importantes et tips |
| [🎨 UI Guide](docs/user-guide/UI_GUIDE.md) | Guide visuel interface |

---

## ✨ Fonctionnalités Complètes

### 🆕 Auto-Update System (v2.1.0)
- ✅ **GitHub Releases Integration** - Vérification automatique des nouvelles versions
- ✅ **One-Click Install** - Téléchargement et installation en 1 clic
- ✅ **Progress Tracking** - Barre de progression du téléchargement
- ✅ **Seamless Update** - Remplacement automatique avec relance de l'app
- ✅ **Auto-Check on Startup** - Vérification au démarrage (configurable)
- ✅ **Manual Check** - Bouton "Vérifier les mises à jour" dans settings

### 🆕 Game Library (v2.1.0)
- ✅ **Auto-Scan** - Détection automatique des jeux dans A:\Games (ou autre dossier)
- ✅ **Process Monitoring** - Détecte quand un jeu démarre/s'arrête
- ✅ **Per-Game Profiles** - Configuration personnalisée par jeu
- ✅ **Auto-Apply** - Profil appliqué automatiquement au lancement du jeu
- ✅ **Disable Controller** - Option pour désactiver manette par jeu (résout BF6)
- ✅ **Custom Settings** - Deadzone, sensitivity, curves personnalisés par jeu

### 🆕 Visual Calibration (v2.1.0)
- ✅ **6 Rotations System** - 3 horaire + 3 anti-horaire (comme demandé)
- ✅ **Real-Time Overlay** - Visualisation comme hardwaretester.com/gamepad
- ✅ **Trajectory Display** - Ligne verte suivant le mouvement du stick
- ✅ **Reference Circles** - Cercles à 100%, 66%, 33%
- ✅ **Error Percentage** - Écart par rapport au cercle parfait en %
- ✅ **Rotation Counter** - Indicateur X/6 rotations avec 🔄/🔃/✅
- ✅ **Drift Detection** - Analyse du drift au repos
- ✅ **Dead Spots Analysis** - Détection zones mortes (8 secteurs)

### 🆕 Enhanced Status (v2.1.0)
- ✅ **3 States** - 🟢 Connected / 🟠 Disabled / 🔴 Disconnected
- ✅ **Tooltip** - Explication des états au survol
- ✅ **Real-Time Update** - Changement instantané selon état manette

### 🎯 Core Features
- ✅ **Toggle ON/OFF** - Active/désactive la manette
- ✅ **Auto-Detection** - Trouve automatiquement la manette Xbox
- ✅ **Real-Time Visualization** - Position des joysticks en direct
- ✅ **4 Modern Themes** - Cyberpunk Blue, Neon Purple, Matrix Green, Dark Red
- ✅ **Streaming Overlay** - Fenêtre overlay pour OBS/Streamlabs

### 🛠️ Advanced Settings
- ✅ **Dead Zone** (0-100%) - Zone morte ajustable
- ✅ **Sensitivity** (0.1x-3.0x) - Sensibilité variable
- ✅ **Response Curve** (0.5-2.0) - Courbe linéaire/exponentielle
- ✅ **Saturation** (50-100%) - Limite valeur max
- ✅ **Axis Inversion** - X et Y indépendamment
- ✅ **Left/Right Stick** - Paramètres séparés

### 🔧 System Features
- ✅ **External Configuration** - Pas de hardcode
- ✅ **Auto Logging** - Rotation et nettoyage automatique
- ✅ **Auto-Save** - Sauvegarde automatique de tous les paramètres
- ✅ **Start with Windows** - Option disponible dans settings

---

## 🎮 Cas d'Usage : Battlefield 6 (BF6)

### Problème résolu :
> "Sur BF6 je ne pouvais pas désactiver la manette, ce qui m'empêchait avec clavier/souris de contrôler les véhicules"

### Solution avec Game Library :

1. **Ouvrir onglet "📚 BIBLIOTHÈQUE DE JEUX"**
2. **Sélectionner dossier de jeux** → `E:\Games`
3. **Scanner la bibliothèque**
4. **Sélectionner Battlefield 6** dans la liste
5. **Cliquer "⚙️ Configurer"**
6. **Activer "❌ Désactiver la manette pour ce jeu"**
7. **Sauvegarder le profil**

**Résultat** :
- ✅ Manette désactivée automatiquement quand BF6 démarre
- ✅ Clavier/souris fonctionne pour contrôler les véhicules
- ✅ Manette réactivée automatiquement quand BF6 se ferme
- ✅ Autres jeux non affectés

---

## 🏗️ Architecture Propre

### Pas de Hardcode ✅
Toutes les valeurs sont dans `config/` :
- `appsettings.json` - Configuration générale
- `gameprofiles.json` - Profils de jeux
- `gamelibrarysettings.json` - Config bibliothèque

### Services Singleton ✅
- `GamepadService` - Gestion XInput
- `CalibrationService` - Calibration avancée
- `GameLibraryService` - Bibliothèque de jeux
- `UpdateService` - Auto-update
- `SettingsManager` - Configuration
- `ThemeManager` - Thèmes visuels
- `StartupManager` - Démarrage Windows

### Logging Professionnel ✅
- Rotation automatique des logs
- Nettoyage des anciens fichiers
- Niveaux configurables (Trace → Critical)
- Fichiers séparés (debug.log, gamelibrary.log)

### Séparation Claire ✅
- `Services/` → Services métier
- `Models/` → Modèles de données
- `Controls/` → Contrôles utilisateur
- `config/` → Configuration externalisée
- `docs/` → Documentation complète
- `build/` → Scripts de build
- `logs/` → Logs générés

---

## 🔧 Configuration

### Configuration Générale
Édite `config/appsettings.json` pour personnaliser :

```json
{
  "Gamepad": {
    "PollingRateHz": 60,
    "DefaultDeadZone": 0.15
  },
  "Logging": {
    "Enabled": true,
    "LogLevel": "Information",
    "MaxLogFileSizeMB": 10,
    "MaxLogFiles": 5
  },
  "UI": {
    "DefaultWidth": 1200,
    "DefaultHeight": 800,
    "AnimationDurationMs": 200
  }
}
```

### Configuration Auto-Update
**⚠️ ACTION REQUISE** avant déploiement :

1. Modifier `Services/UpdateService.cs` ligne 30 :
```csharp
// Remplacer VOTRE-USERNAME par votre vrai username GitHub
private const string GitHubApiUrl = 
    "https://api.github.com/repos/VOTRE-USERNAME/GamePadControllerPro/releases/latest";
```

2. Créer repository GitHub et release v2.1.0

3. Uploader `GamePadControllerPro.exe` dans les assets

👉 **[Guide complet](docs/GITHUB_SETUP_REQUIRED.md)**

### Configuration Game Library
Dans l'onglet "📚 BIBLIOTHÈQUE DE JEUX" :

1. Cliquer "📂 SÉLECTIONNER DOSSIER DE JEUX"
2. Choisir `E:\Games` (ou autre dossier)
3. Cliquer "🔄 SCANNER MAINTENANT"
4. Configurer profils par jeu si nécessaire

---

## 🐛 Problèmes ?

1. Consulte [QUICK_SETUP.md](docs/QUICK_SETUP.md) - Section "Résolution de Problèmes"
2. Vérifie les logs dans `logs/debug.log`
3. Pour auto-update : Vérifie [GITHUB_SETUP_REQUIRED.md](docs/GITHUB_SETUP_REQUIRED.md)
4. Reporte le bug avec les logs

---

## 📊 Technologies

- **C# WPF** - Interface moderne Windows
- **SharpDX.XInput 4.2.0** - Communication manette Xbox
- **Newtonsoft.Json 13.0.3** - Configuration et settings
- **.NET 8.0** - Framework Microsoft
- **System.Net.Http** - Auto-update GitHub API
- **System.Text.Json** - Parsing JSON GitHub

---

## 📜 License

MIT License - Libre d'utilisation et modification

---

## 📅 Changelog

### Version 2.1.0 (2024) - CURRENT
- ✅ Système d'auto-update via GitHub Releases
- ✅ Bibliothèque de jeux avec profils personnalisés
- ✅ Calibration visuelle 6 rotations avec overlay temps réel
- ✅ Status indicator 3 états (Connected/Disabled/Disconnected)
- ✅ Interface TabControl (Contrôleur / Bibliothèque)
- ✅ Résolution problème BF6 (disable controller per-game)
- ✅ Fix compilation (IntermediateOutputPath, warnings)

### Version 2.0.0 (Précédente)
- Calibration avancée
- Settings manager
- Overlay streaming
- Thèmes multiples

### Version 1.0.0 (Initiale)
- Version de base

---

## 👨‍💻 Auteur

**Xerox** - Pour une manette Turtle Beach React Nebula qui drift 🎮

---

## 🚀 Prochaines Étapes

### Pour Déploiement :
1. ⚠️ **[Configurer GitHub](docs/GITHUB_SETUP_REQUIRED.md)** (OBLIGATOIRE)
2. Créer release v2.1.0
3. Distribuer l'exe aux utilisateurs
4. Profiter des mises à jour automatiques

### Pour Utilisation :
1. **[Lire QUICK_SETUP.md](docs/QUICK_SETUP.md)**
2. Configurer la bibliothèque de jeux
3. Calibrer les sticks (6 rotations)
4. Créer profils par jeu si nécessaire

---

**⭐ Commence par lire [docs/START_HERE.md](docs/START_HERE.md) ou [docs/QUICK_SETUP.md](docs/QUICK_SETUP.md) !**

**🎮 GamePadControllerPro v2.1.0 - Production Ready**
