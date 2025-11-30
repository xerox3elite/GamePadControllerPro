# 🏗️ ARCHITECTURE DU PROJET

## 📐 Principes d'Architecture

### ✅ Séparation des Responsabilités
- **src/** → Code source uniquement
- **config/** → Configuration externalisée (NO HARDCODE)
- **docs/** → Documentation complète et organisée
- **build/** → Scripts de build et setup
- **logs/** → Logs générés automatiquement
- **temp/** → Fichiers temporaires et cache
- **assets/** → Ressources statiques (icônes, images)

### ✅ Clean Code
- Pas de valeurs hardcodées
- Configuration centralisée dans `appsettings.json`
- Logging professionnel avec rotation
- Chemins relatifs et configurables

### ✅ Organisation Logique
- Docs séparées par catégorie (user-guide / technical)
- Services core séparés (Config, Logger)
- Modèles, Services, Thèmes bien identifiés

---

## 📂 Détails de la Structure

### `/src` - Code Source
```
src/
├── Core/                   # Services core (pas de dépendances métier)
│   ├── AppConfiguration.cs  # Gestion config centralisée
│   └── Logger.cs            # Système de logging
│
├── Models/                 # Modèles de données (DTOs, Entities)
│   └── AppModels.cs         # Tous les modèles
│
├── Services/               # Services métier
│   ├── GamepadService.cs    # Gestion manette Xbox
│   ├── CalibrationService.cs # Calibration automatique
│   ├── ThemeManager.cs      # Gestion thèmes
│   ├── SettingsManager.cs   # Sauvegarde settings user
│   └── StartupManager.cs    # Démarrage Windows
│
├── Themes/                 # Thèmes XAML
│   ├── CyberpunkBlue.xaml
│   ├── NeonPurple.xaml
│   ├── MatrixGreen.xaml
│   └── DarkRed.xaml
│
├── App.xaml                # Application WPF
├── App.xaml.cs             # Code-behind app
├── MainWindow.xaml         # UI principale
└── MainWindow.xaml.cs      # Logique UI
```

**Règles :**
- Core/ ne dépend de rien d'autre
- Services/ peut utiliser Core/ et Models/
- Pas de logique métier dans MainWindow.xaml.cs
- XAML dans Themes/ pour la réutilisabilité

---

### `/config` - Configuration
```
config/
└── appsettings.json        # Configuration centralisée
```

**Contenu :**
- Paramètres app (nom, version)
- Chemins de fichiers (configurables)
- Paramètres gamepad (polling rate, defaults)
- Configuration calibration
- Paramètres UI (tailles, animations)
- Configuration logging
- Performance settings

**Règle d'Or :**
🚫 **AUCUN HARDCODE dans le code !**
✅ Tout doit être configurable ici

---

### `/docs` - Documentation
```
docs/
├── START_HERE.md           # Point d'entrée principal ⭐
├── README.md               # Documentation complète
│
├── user-guide/             # Guides utilisateur
│   ├── QUICK_START.md       # Démarrage rapide
│   ├── IMPORTANT_NOTES.md   # Notes importantes
│   └── UI_GUIDE.md          # Guide visuel interface
│
└── technical/              # Documentation technique
    ├── PROJECT_SUMMARY.md   # Résumé complet projet
    ├── TODO.md              # Roadmap et futures features
    └── ARCHITECTURE.md      # Ce fichier
```

**Organisation :**
- Séparation user-guide / technical
- Noms de fichiers explicites
- START_HERE.md comme point d'entrée
- Sous-dossiers si doc volumineuse

---

### `/build` - Scripts de Build
```
build/
├── Build.bat               # Lanceur Windows (double-clic)
└── Build.ps1               # Script PowerShell complet
```

**Fonctions :**
- Vérification .NET installé
- Restore packages NuGet
- Build en Release
- Lancement optionnel de l'app
- Messages d'erreur clairs

---

### `/logs` - Logs Générés
```
logs/
├── .gitkeep
├── GamePadController_2025-11-12.log
├── GamePadController_2025-11-11.log
└── ... (rotation automatique)
```

**Comportement :**
- Rotation automatique par date
- Rotation si taille > MaxLogFileSizeMB
- Nettoyage auto (garde MaxLogFiles)
- Format : `[timestamp] [LEVEL] message`
- Niveaux : Trace, Debug, Info, Warning, Error, Critical

**Configuration dans appsettings.json :**
```json
"Logging": {
  "Enabled": true,
  "LogLevel": "Information",
  "MaxLogFileSizeMB": 10,
  "MaxLogFiles": 5
}
```

---

### `/temp` - Fichiers Temporaires
```
temp/
├── .gitkeep
├── obj/                    # Build intermediates
└── ... (autres fichiers temporaires)
```

**Usage :**
- Fichiers de build intermédiaires
- Cache UI
- Données de calibration temporaires
- Safe à supprimer manuellement

**Dans .gitignore :**
```
temp/*
!temp/.gitkeep
```

---

### `/assets` - Ressources Statiques
```
assets/
├── .gitkeep
├── icon.ico                # Icône application
└── ... (images, fonts, etc.)
```

**Copiés automatiquement** dans bin/ lors du build.

---

## 🔄 Flux de Données

### Configuration
```
appsettings.json
      ↓
AppConfiguration.cs (Core)
      ↓
Services (lisent la config)
      ↓
UI (utilise les services)
```

### Logging
```
Services / UI
      ↓
Logger.cs (Core)
      ↓
logs/GamePadController_YYYY-MM-DD.log
```

### Settings Utilisateur
```
UI (changement réglages)
      ↓
SettingsManager.cs
      ↓
%APPDATA%/GamePadControllerPro/settings.json
```

---

## 🎯 Chemins Configurables

Tous les chemins sont dans `appsettings.json` :

```json
"Paths": {
  "UserDataFolder": "%APPDATA%\\GamePadControllerPro",
  "SettingsFile": "settings.json",
  "LogsFolder": "logs",
  "TempFolder": "temp",
  "BackupFolder": "backups"
}
```

**Résolution :**
- Variables d'environnement expandées (`%APPDATA%`)
- Chemins relatifs à l'exe si pas absolu
- Création auto des dossiers si manquants

---

## 🔒 Règles de Développement

### ✅ À FAIRE
- Utiliser `AppConfiguration.Instance.Get*()` pour les paramètres
- Logger les événements importants avec `Logger.Instance.*`
- Séparer logique métier et UI
- Utiliser des chemins configurables
- Gérer les exceptions proprement

### ❌ À NE PAS FAIRE
- Hardcoder des valeurs (nombres magiques)
- Utiliser des chemins absolus en dur
- Ignorer les exceptions silencieusement
- Mélanger logique métier et UI
- Laisser des `TODO` ou code commenté en prod

---

## 📊 Dépendances

### NuGet Packages
- **SharpDX** (4.2.0) - DirectX wrapper
- **SharpDX.XInput** (4.2.0) - Xbox controller input
- **Newtonsoft.Json** (13.0.3) - JSON serialization

**Gestion :**
- Restore automatique via `dotnet restore`
- Versions verrouillées dans .csproj
- Pas de packages inutiles

---

## 🧪 Tests (Future)

Structure proposée :
```
tests/
├── Unit/
│   ├── Core/
│   ├── Models/
│   └── Services/
└── Integration/
    └── ...
```

---

## 📦 Build & Deploy

### Build Local
```bash
cd build
.\Build.ps1
```

### Output
```
bin/
└── Release/
    ├── GamePadControllerPro.exe
    ├── config/
    │   └── appsettings.json
    └── assets/
        └── ...
```

### Deploy (Future)
- Installeur MSI
- Version portable (zip)
- Auto-updater

---

## 🔄 Maintenance

### Ajout d'un Nouveau Service
1. Créer dans `src/Services/`
2. Utiliser Singleton pattern si nécessaire
3. Injecter AppConfiguration et Logger
4. Documenter dans code

### Ajout d'un Paramètre
1. Ajouter dans `config/appsettings.json`
2. Lire via `AppConfiguration.Instance.Get*()`
3. Documenter dans README

### Ajout d'une Doc
1. Déterminer catégorie (user-guide / technical)
2. Créer dans le bon dossier
3. Référencer dans README principal

---

## 🎨 Conventions de Code

### Naming
- **Classes** : PascalCase (`GamepadService`)
- **Methods** : PascalCase (`LoadSettings`)
- **Variables** : camelCase (`_controller`, `isEnabled`)
- **Constants** : PascalCase (`MaxLogFiles`)
- **Private fields** : `_underscore` prefix

### Commentaires
- XML comments sur méthodes publiques
- Commentaires explicatifs sur logique complexe
- Pas de commentaires obvies

### Organisation
- Using statements en haut
- Namespace ensuite
- Ordre : fields, constructors, public, private

---

**Cette architecture garantit un code maintenable, extensible et professionnel ! 🚀**
