# 🚀 Quick Start - GamePad Controller Pro V2

## ⚡ Installation Rapide (5 minutes)

### 1️⃣ Compilation

```powershell
# Ouvrir PowerShell dans le dossier
cd "a:\controler manette\GamePadControllerPro_v1.0_WithSetup"

# Restaurer les packages
dotnet restore

# Compiler
dotnet build --configuration Release

# Lancer
dotnet run
```

---

## 🎮 Configuration Première Utilisation

### Étape 1: Configurer votre dossier de jeux (30 secondes)

```
1. Lancer l'application
2. Aller dans l'onglet "📚 BIBLIOTHÈQUE"
3. Cliquer sur "📁 PARCOURIR"
4. Sélectionner votre dossier Games (ex: E:\Games sur Crucial P310)
5. Attendre le scan (5-10 secondes)
6. ✅ Tous vos jeux sont détectés !
```

### Étape 2: Corriger le problème BF6 (10 secondes)

```
Dans la bibliothèque:
1. Trouver "Battlefield 6" dans la liste
2. Cliquer sur "⚙️ CONFIG"
3. Cocher "🚫 Désactiver la Manette"
4. Cliquer "✓ SAUVEGARDER"

C'est fait ! Maintenant:
  → Lance BF6 = Manette OFF auto
  → Ferme BF6 = Manette ON auto
  → Plus de conflit clavier + manette !
```

### Étape 3: Calibrer votre stick (3 secondes)

```
1. Cliquer sur "🎯 SMART CALIBRATION & LEARN"
2. Suivre les instructions:
   - 1 seconde: Ne touchez pas le stick (détection drift)
   - 1 seconde: Bougez le stick partout (test réactivité)
   - 1 seconde: Revenez au centre (calcul offset)
3. ✅ Configuration optimale appliquée automatiquement !
```

---

## 📋 Checklist Post-Installation

```
✓ Dossier Games configuré
✓ Jeux détectés et listés
✓ Profil BF6 créé (manette OFF)
✓ Calibration effectuée
✓ Animations toggles fluides
```

---

## 🔧 Résolution Problèmes Courants

### ❌ Erreur: "SharpDX not found"

```powershell
dotnet add package SharpDX.XInput --version 4.2.0
dotnet restore
dotnet build
```

### ❌ Erreur: "System.Windows.Forms not found"

Ajouter dans `GamePadControllerPro.csproj`:

```xml
<ItemGroup>
  <PackageReference Include="System.Windows.Forms" Version="4.0.0" />
</ItemGroup>
```

Puis:
```powershell
dotnet restore
dotnet build
```

### ❌ Les jeux ne sont pas détectés

```
1. Vérifier que le dossier est correct
2. Vérifier que les jeux ont des .exe
3. Cliquer "🔄 SCANNER" manuellement
4. Attendre quelques secondes
5. Vérifier dans les logs: /logs/debug.log
```

### ❌ Le profil BF6 ne s'applique pas

```
1. Vérifier que le jeu est bien dans la liste
2. Vérifier que le profil est sauvegardé
3. Relancer BF6
4. Vérifier l'indicateur ▶️ (jeu en cours)
```

---

## 📂 Structure des Fichiers Importants

```
GamePadControllerPro_v1.0_WithSetup/
│
├── config/
│   └── appsettings.json          ← Configuration globale
│
├── logs/
│   └── debug.log                 ← Logs pour debug
│
├── Models/
│   ├── AppModels.cs              ← Modèles principaux
│   └── GameLibraryModels.cs      ← 🆕 Modèles jeux
│
├── Services/
│   ├── GamepadService.cs         ← Service manette
│   ├── CalibrationService.cs     ← 🆕 Calibration intelligente
│   └── GameLibraryService.cs     ← 🆕 Scan jeux
│
├── Controls/
│   ├── ControllerVisualizer.xaml ← Visuel manette
│   ├── GameLibraryView.xaml      ← 🆕 Interface bibliothèque
│   └── GameProfileWindow.xaml    ← 🆕 Config profils
│
└── MainWindow.xaml               ← Fenêtre principale
```

---

## 🎯 Workflow Quotidien

### Scénario 1: Jouer à BF6

```
1. Lancer GamePad Controller Pro (en arrière-plan OK)
2. Lancer BF6
   → Manette automatiquement OFF
3. Jouer avec clavier + souris
   → Contrôle véhicules parfait !
4. Fermer BF6
   → Manette automatiquement ON
```

### Scénario 2: Jouer à Forza

```
1. Lancer GamePad Controller Pro
2. Lancer Forza Horizon
   → Manette reste ON (pas de profil spécifique)
3. Jouer avec la manette
4. Fermer Forza
```

### Scénario 3: Nouveau jeu installé

```
1. Installer le jeu dans E:\Games
2. Attendre 5 minutes (scan auto)
   OU
   Cliquer "🔄 SCANNER" manuellement
3. Le jeu apparaît dans la liste
4. Créer un profil si nécessaire
```

---

## 💾 Sauvegarde & Backup

### Fichiers à sauvegarder

```powershell
# Configuration
config/appsettings.json

# Profils de jeux (à venir)
# config/game_profiles.json

# Logs (optionnel)
logs/debug.log
```

### Backup rapide

```powershell
# Créer un backup
$date = Get-Date -Format "yyyy-MM-dd"
Copy-Item "config" -Destination "backup_$date" -Recurse
```

---

## 📊 Monitoring & Logs

### Voir les logs en temps réel

```powershell
# PowerShell
Get-Content logs\debug.log -Wait -Tail 20

# Ou avec VS Code
# Ouvrir logs/debug.log
```

### Logs importants à surveiller

```
[INFO] Game library scan completed - Found X games
[INFO] Game started: Battlefield 6
[INFO] Disabling controller for Battlefield 6
[INFO] Game stopped: Battlefield 6
[INFO] Restoring global settings
```

---

## 🎨 Personnalisation

### Changer le thème

```
Expander "🎨 THEME"
→ Choisir:
  - Cyberpunk Blue (défaut)
  - Neon Pink
  - Matrix Green
```

### Ajuster les paramètres globaux

```
Expander "⚙️ LEFT STICK SETTINGS"
→ Ajuster:
  - Dead Zone (0-100%)
  - Sensitivity (0.1x-3.0x)
  - Response Curve (0.5-2.0)
  - Saturation (50-100%)
  - Invert X/Y
```

---

## 🔥 Astuces Pro

### 1. Démarrage automatique avec Windows

```
Expander "📱 APP SETTINGS"
→ Activer "Start with Windows"
```

### 2. Overlay pour streaming

```
Toggle "🎮 Stream Overlay"
→ Fenêtre transparente pour OBS
```

### 3. Test rapide de la manette

```
Regarder la visualisation en temps réel:
  - Sticks: Position et magnitude
  - Boutons: A/B/X/Y avec couleurs
  - Triggers: LT/RT avec barres
```

---

## 📱 Support & Aide

### En cas de problème

1. **Vérifier les logs**
   ```powershell
   cat logs\debug.log | Select-String "ERROR"
   ```

2. **Vérifier la connexion manette**
   ```
   Indicateur de statut:
   🟢 Connected (vert) = OK
   🔴 Disconnected (rouge) = Brancher manette
   ```

3. **Réinitialiser la config**
   ```powershell
   # Backup d'abord
   Copy-Item config\appsettings.json config\appsettings.backup.json
   
   # Supprimer et relancer
   Remove-Item config\appsettings.json
   # L'app recréera avec valeurs par défaut
   ```

---

## 🎓 Documentation Complète

Pour plus de détails:
- `NOUVELLES_FONCTIONNALITES_V2.md` - Guide complet des features
- `RESUME_AMELIORATIONS_V2.md` - Résumé technique des changements
- `README.md` - Documentation originale

---

## ✅ Checklist de Validation

Avant de dire que tout fonctionne:

```
□ L'app se lance sans erreur
□ La manette est détectée (indicateur vert)
□ Les valeurs des sticks s'affichent en temps réel
□ La bibliothèque peut scanner un dossier
□ Les jeux sont listés correctement
□ Un profil peut être créé et sauvegardé
□ Le profil s'applique quand le jeu démarre
□ Les toggles s'animent correctement
□ La calibration fonctionne
```

---

**Tout est prêt ! Bon gaming ! 🎮🚀**

Pour toute question, vérifiez d'abord:
1. Les logs (`logs/debug.log`)
2. La documentation (`NOUVELLES_FONCTIONNALITES_V2.md`)
3. Ce guide (Quick Start)
