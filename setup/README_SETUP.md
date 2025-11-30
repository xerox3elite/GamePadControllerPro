# 🚀 Installation GamePadControllerPro

## Installation Automatique (Recommandé)

### Méthode 1: Double-clic
1. Double-cliquez sur `Setup.bat`
2. Le script vérifie et installe automatiquement .NET 8.0 si nécessaire
3. Compile et lance l'application

### Méthode 2: PowerShell
```powershell
cd setup
.\Setup.ps1
```

---

## Ce que fait le Setup automatique

✅ **Vérification .NET SDK**
- Détecte si .NET 8.0+ est installé
- Propose de télécharger et installer si absent

✅ **Téléchargement automatique**
- Télécharge .NET 8.0 SDK officiel depuis Microsoft
- Installation silencieuse (pas d'interaction requise)

✅ **Compilation**
- Restaure les packages NuGet (SharpDX, Newtonsoft.Json)
- Compile en mode Release
- Optimisations activées

✅ **Lancement**
- Démarre l'application automatiquement
- Interface futuriste prête à l'emploi

---

## Installation Manuelle (Alternative)

Si le setup automatique échoue:

### 1. Installer .NET 8.0 SDK
Téléchargez depuis: https://dotnet.microsoft.com/download/dotnet/8.0

### 2. Compiler
```powershell
cd "chemin\vers\GamePadControllerPro"
dotnet restore
dotnet build -c Release
```

### 3. Lancer
```powershell
.\bin\Release\net8.0-windows\GamePadControllerPro.exe
```

---

## Dépendances Installées Automatiquement

Le setup gère automatiquement:

| Dépendance | Version | Usage |
|------------|---------|-------|
| **.NET SDK** | 8.0 | Runtime et compilation |
| **SharpDX.XInput** | 4.2.0 | Contrôle manette Xbox |
| **Newtonsoft.Json** | 13.0.3 | Configuration JSON |

**Aucune installation manuelle requise!** ✨

---

## Résolution de Problèmes

### ❌ "dotnet n'est pas reconnu"
**Solution:** Le setup installe .NET automatiquement. Relancez `Setup.bat`.

### ❌ "Erreur de téléchargement"
**Solution:** Vérifiez votre connexion Internet, puis relancez.

### ❌ "Erreur de compilation"
**Solution:** 
```powershell
# Nettoyage
dotnet clean
# Puis relancer Setup.bat
```

---

## Fichiers Générés

Après installation:
```
GamePadControllerPro/
├── bin/Release/net8.0-windows/
│   ├── GamePadControllerPro.exe  ← Exécutable principal
│   ├── config/                   ← Configuration
│   ├── assets/                   ← Ressources
│   └── *.dll                     ← Dépendances
└── logs/                         ← Fichiers de log
```

---

## 🎮 Prêt à Jouer!

Branchez votre manette Turtle Beach React Nebula et lancez `Setup.bat`!
