# 🎮 GamePad Controller Pro V2.0 - Changelog Complet

## 📅 Version 2.0 - Amélioration Majeure

**Date:** 30 Novembre 2025  
**Type:** Feature Release + Bug Fixes  
**Compatibilité:** Windows 10/11, .NET 8.0

---

## 🌟 Fonctionnalités Majeures

### 1. 📚 Système de Bibliothèque de Jeux

**Nouveau système complet de gestion de bibliothèque de jeux avec détection automatique.**

#### Fichiers Créés
- `Models/GameLibraryModels.cs` - Modèles de données
  - `GameEntry` - Représente un jeu détecté
  - `GameProfile` - Configuration par jeu
  - `GameLibrarySettings` - Configuration bibliothèque

- `Services/GameLibraryService.cs` - Service principal
  - Scan automatique récursif
  - Monitoring temps réel des processus
  - Application automatique des profils
  - Exclusion intelligente (redist, setup, etc.)

- `Controls/GameLibraryView.xaml(.cs)` - Interface utilisateur
  - Liste des jeux détectés
  - Statistiques (total, en cours)
  - Bouton scan manuel
  - Interface de configuration

- `Controls/GameProfileWindow.xaml(.cs)` - Fenêtre de configuration
  - Désactivation de manette par jeu
  - Profils personnalisés
  - Interface moderne

#### Fonctionnalités
```
✅ Scan automatique toutes les 5 minutes
✅ Détection nouveaux jeux installés
✅ Monitoring processus en temps réel
✅ Application auto des profils au démarrage du jeu
✅ Restauration auto des paramètres à la fermeture
✅ Exclusion intelligente des fichiers système
✅ Extraction du nom de jeu depuis metadata
```

#### API Publique
```csharp
// Service Singleton
GameLibraryService.Instance.Start()
GameLibraryService.Instance.SetRootFolder(path)
GameLibraryService.Instance.ScanLibrary()

// Events
event EventHandler<GameEntry> GameDetected
event EventHandler<GameEntry> GameStarted
event EventHandler<GameEntry> GameStopped
event EventHandler LibraryUpdated
```

---

### 2. 🎯 Calibration Intelligente Améliorée

**Système de diagnostic avancé avec détection de défaillances.**

#### Fichier Modifié
- `Services/CalibrationService.cs`

#### Nouvelles Fonctionnalités
```
✅ Diagnostic de drift (stick ne revient pas à 0)
✅ Détection de bruit (tremblements)
✅ Analyse de réactivité
✅ Détection d'axes bloqués
✅ Suggestions automatiques de configuration
✅ Test en 3 secondes (180 samples @ 60fps)
```

#### Nouveaux Types
```csharp
public class StickDiagnostic
{
    public bool HasDrift { get; set; }
    public float DriftMagnitude { get; set; }
    public bool HasDeadZoneIssue { get; set; }
    public bool HasStickyAxis { get; set; }
    public string[] Issues { get; set; }
    public JoystickSettings SuggestedSettings { get; set; }
}
```

#### API Publique
```csharp
void StartDiagnostic()
void AddDiagnosticSample(float x, float y)
StickDiagnostic? CompleteDiagnostic()
void CancelDiagnostic()
```

---

### 3. 🐛 Correctifs

#### ToggleSwitch Animation Fix
- **Fichier:** `MainWindow.xaml`
- **Problème:** Le bouton restait en position ON quand désactivé
- **Solution:** Correction du TargetName dans l'animation ExitActions

**Avant:**
```xaml
<DoubleAnimation Storyboard.TargetProperty="(TranslateTransform.X)"
                 To="0" Duration="0:0:0.15"/>
```

**Après:**
```xaml
<DoubleAnimation Storyboard.TargetName="ThumbTransform"
                 Storyboard.TargetProperty="X"
                 To="0" Duration="0:0:0.15"/>
```

---

## 📂 Structure des Fichiers

### Nouveaux Fichiers (7)

```
Models/
  └── GameLibraryModels.cs          [Nouveau] 195 lignes

Services/
  └── GameLibraryService.cs         [Nouveau] 350 lignes

Controls/
  ├── GameLibraryView.xaml          [Nouveau] 120 lignes
  ├── GameLibraryView.xaml.cs       [Nouveau] 260 lignes
  ├── GameProfileWindow.xaml        [Nouveau] 145 lignes
  └── GameProfileWindow.xaml.cs     [Nouveau] 80 lignes

Documentation/
  ├── NOUVELLES_FONCTIONNALITES_V2.md    [Nouveau]
  ├── RESUME_AMELIORATIONS_V2.md         [Nouveau]
  ├── QUICK_START.md                     [Nouveau]
  ├── INSTALLATION_DEPENDANCES.md        [Nouveau]
  └── CHANGELOG_V2.md                    [Nouveau] (ce fichier)
```

### Fichiers Modifiés (2)

```
Services/
  └── CalibrationService.cs         [Modifié] +180 lignes

MainWindow.xaml                     [Modifié] 1 ligne (fix)
```

---

## 📊 Statistiques

```
Total lignes ajoutées:    ~1,150
Total lignes modifiées:   ~180
Nouveaux fichiers:        7 code + 5 docs
Fichiers modifiés:        2
Nouveaux services:        1 (GameLibraryService)
Nouvelles fenêtres:       2 (GameLibraryView, GameProfileWindow)
Nouveaux modèles:         4 (GameEntry, GameProfile, etc.)
Bugs corrigés:            1 (ToggleSwitch)
```

---

## 🔧 Changements Techniques

### Patterns Ajoutés

1. **Observer Pattern**
```csharp
public event EventHandler<GameEntry> GameStarted;
public event EventHandler<GameEntry> GameStopped;
```

2. **INotifyPropertyChanged**
```csharp
public class GameEntry : INotifyPropertyChanged
{
    private bool _isRunning;
    public bool IsRunning
    {
        get => _isRunning;
        set
        {
            _isRunning = value;
            OnPropertyChanged(nameof(IsRunning));
        }
    }
}
```

3. **Background Services avec Timers**
```csharp
_scanTimer = new Timer(_ => ScanLibrary(), null, intervalMs, intervalMs);
_processMonitorTimer = new Timer(_ => MonitorRunningGames(), null, 1000, 2000);
```

4. **Async/Await Pattern**
```csharp
Task.Run(() => ScanLibrary());
```

---

## 📦 Dépendances

### Dépendances Existantes (Inchangées)
```xml
<PackageReference Include="SharpDX" Version="4.2.0" />
<PackageReference Include="SharpDX.XInput" Version="4.2.0" />
<PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
```

### Nouvelles Dépendances Requises
```xml
<PackageReference Include="System.Windows.Forms" Version="8.0.0" />
```

**Installation:**
```powershell
dotnet add package System.Windows.Forms --version 8.0.0
dotnet restore
```

---

## 🎯 Cas d'Usage Résolus

### 1. Problème BF6 (Principal)

**Avant V2.0:**
```
❌ Manette branchée = Impossible de contrôler véhicules au clavier
❌ Pas de solution simple
❌ Devoir débrancher/rebrancher la manette
```

**Après V2.0:**
```
✅ Profil BF6: "Désactiver Manette"
✅ Lance BF6 → Manette OFF auto
✅ Contrôle véhicules parfait au clavier/souris
✅ Ferme BF6 → Manette ON auto
```

### 2. Drift du Stick

**Avant V2.0:**
```
❌ Calibration basique (offset uniquement)
❌ Pas de détection des problèmes
❌ Configuration manuelle à l'aveugle
```

**Après V2.0:**
```
✅ Smart Calibration (3 secondes)
✅ Détecte drift, bruit, axes bloqués
✅ Suggère configuration optimale
✅ Applique automatiquement
```

### 3. Organisation des Jeux

**Avant V2.0:**
```
❌ Pas de gestion de jeux
❌ Configuration globale uniquement
❌ Pas de profils par jeu
```

**Après V2.0:**
```
✅ Bibliothèque automatique
✅ Scan récursif du dossier Games
✅ Profils individuels par jeu
✅ Application automatique
```

---

## 🚀 Migration V1 → V2

### Rétrocompatibilité
```
✅ Configuration existante préservée
✅ Paramètres de manette inchangés
✅ Thèmes conservés
✅ Pas de breaking changes
```

### Nouvelles Fonctionnalités Optionnelles
```
La bibliothèque de jeux est OPTIONNELLE
→ L'app fonctionne comme avant si non configurée
→ Activer seulement si besoin
```

### Première Utilisation V2
```
1. Lancer l'app → Fonctionne comme V1
2. Aller dans Bibliothèque (nouveau)
3. Configurer dossier Games
4. Profiter des nouvelles features !
```

---

## 🔮 Roadmap Future

### Version 2.1 (Court terme)
```
□ Extraction icônes des jeux
□ Tri/Filtrage de la bibliothèque
□ Recherche de jeux
□ Statistiques d'utilisation
□ Notification système au démarrage de jeu
```

### Version 2.2 (Moyen terme)
```
□ Détection plateformes (Steam, Epic, GOG)
□ Import automatique depuis Steam
□ Backup/Restore profils
□ Export/Import profils JSON
```

### Version 3.0 (Long terme)
```
□ Communauté de profils
□ Partage de configurations
□ Support manettes PS4/PS5
□ Macro/Scripts avancés
□ Multi-manettes
```

---

## 📝 Notes de Version

### Breaking Changes
```
Aucun breaking change !
✅ 100% rétrocompatible avec V1
```

### Deprecations
```
Aucune dépréciation
```

### Known Issues
```
□ FolderBrowserDialog nécessite System.Windows.Forms
  → Alternative: Ookii.Dialogs.Wpf (plus moderne)
  
□ Les fichiers XAML générés (.g.cs) peuvent causer des warnings
  → Ignorables, fichiers auto-générés par le compilateur
```

### Limitations
```
□ Scan limité aux fichiers .exe
  → Support .lnk à venir dans V2.1
  
□ Profils non sauvegardés dans fichier séparé
  → TODO: Implémentation JSON séparé
  
□ Pas de sync cloud
  → À venir dans future version
```

---

## 🎓 Crédits & Contributions

### Développement V2.0
- Architecture bibliothèque de jeux
- Système de profils par jeu
- Calibration intelligente améliorée
- Correctifs UI/UX
- Documentation complète

### Technologies Utilisées
- C# 11 (.NET 8.0)
- WPF (Windows Presentation Foundation)
- SharpDX (XInput pour manettes Xbox)
- Newtonsoft.Json (Sérialisation)
- System.Windows.Forms (Dialogs)

---

## 📖 Documentation

### Guides Utilisateur
- `QUICK_START.md` - Démarrage rapide
- `NOUVELLES_FONCTIONNALITES_V2.md` - Guide complet des features

### Guides Technique
- `RESUME_AMELIORATIONS_V2.md` - Résumé technique
- `INSTALLATION_DEPENDANCES.md` - Installation des packages
- `CHANGELOG_V2.md` - Ce fichier

### Documentation Originale
- `README.md` - Documentation V1
- `GET_STARTED.md` - Guide original
- `STRUCTURE.md` - Structure du projet

---

## ⚡ Quick Links

### Installation
```powershell
cd "a:\controler manette\GamePadControllerPro_v1.0_WithSetup"
dotnet add package System.Windows.Forms --version 8.0.0
dotnet restore
dotnet build
dotnet run
```

### Configuration BF6
```
1. Bibliothèque → Parcourir → E:\Games
2. Trouver BF6 → CONFIG
3. Cocher "Désactiver Manette"
4. Sauvegarder
5. ✅ Problème résolu !
```

### Support
- Logs: `logs/debug.log`
- Config: `config/appsettings.json`
- Documentation: Dossier racine (fichiers .md)

---

**Version 2.0 - Built with ❤️ for gamers**

*Profitez de votre expérience gaming améliorée ! 🎮✨*

---

## 📜 License

Même license que le projet original.

---

**Fin du Changelog V2.0**
