# 📦 Instructions d'Installation des Dépendances

## ⚠️ Dépendances Manquantes à Ajouter

Pour que les nouvelles fonctionnalités V2.0 fonctionnent, vous devez ajouter une dépendance supplémentaire.

---

## 🔧 Installation

### Option 1: Via PowerShell (Recommandé)

```powershell
# Se placer dans le dossier du projet
cd "a:\controler manette\GamePadControllerPro_v1.0_WithSetup"

# Ajouter la dépendance Windows Forms
dotnet add package System.Windows.Forms --version 8.0.0

# Restaurer toutes les dépendances
dotnet restore

# Compiler pour vérifier
dotnet build
```

### Option 2: Modification Manuelle du .csproj

Ouvrir `GamePadControllerPro.csproj` et ajouter dans la section `<ItemGroup>` avec les autres packages:

```xml
<ItemGroup>
  <PackageReference Include="SharpDX" Version="4.2.0" />
  <PackageReference Include="SharpDX.XInput" Version="4.2.0" />
  <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
  <!-- 👇 AJOUTER CETTE LIGNE 👇 -->
  <PackageReference Include="System.Windows.Forms" Version="8.0.0" />
</ItemGroup>
```

Puis restaurer:
```powershell
dotnet restore
dotnet build
```

---

## 📋 Vérification des Dépendances

### Dépendances Actuelles (Déjà Installées) ✅

| Package | Version | Utilité |
|---------|---------|---------|
| SharpDX | 4.2.0 | Framework DirectX pour .NET |
| SharpDX.XInput | 4.2.0 | Support manettes Xbox (XInput) |
| Newtonsoft.Json | 13.0.3 | Sérialisation JSON |

### Nouvelles Dépendances Requises (À Installer) ⚠️

| Package | Version | Utilité | Utilisé Pour |
|---------|---------|---------|--------------|
| System.Windows.Forms | 8.0.0 | Dialogs Windows | FolderBrowserDialog (sélection dossier Games) |

---

## 🎯 Pourquoi System.Windows.Forms ?

La nouvelle fonctionnalité de **Bibliothèque de Jeux** utilise `FolderBrowserDialog` pour permettre à l'utilisateur de sélectionner son dossier Games.

**Code concerné:**
```csharp
// Dans Controls/GameLibraryView.xaml.cs
var dialog = new System.Windows.Forms.FolderBrowserDialog
{
    Description = "Sélectionnez le dossier où vous installez vos jeux",
    ShowNewFolderButton = false
};

if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
{
    _libraryService.SetRootFolder(dialog.SelectedPath);
}
```

---

## 🔍 Alternative Sans Windows.Forms (Optionnel)

Si vous ne voulez pas ajouter System.Windows.Forms, vous pouvez utiliser une alternative moderne:

### Option A: Ookii.Dialogs.Wpf (Plus moderne)

```powershell
dotnet add package Ookii.Dialogs.Wpf --version 5.0.1
```

Puis modifier `GameLibraryView.xaml.cs`:
```csharp
// Remplacer l'import
using Ookii.Dialogs.Wpf;

// Remplacer le code du dialog
var dialog = new VistaFolderBrowserDialog
{
    Description = "Sélectionnez le dossier où vous installez vos jeux",
    UseDescriptionForTitle = true
};

if (dialog.ShowDialog() == true)
{
    _libraryService.SetRootFolder(dialog.SelectedPath);
}
```

### Option B: Microsoft.Win32 (Déjà inclus dans WPF)

```csharp
// Utiliser OpenFileDialog avec option dossier
// Moins élégant mais pas de dépendance externe
```

---

## ✅ Validation de l'Installation

Après installation, vérifier que tout compile:

```powershell
# Nettoyer
dotnet clean

# Restaurer
dotnet restore

# Compiler
dotnet build --configuration Release

# Si succès, vous devriez voir:
# Build succeeded.
#     0 Warning(s)
#     0 Error(s)
```

---

## 🐛 Résolution de Problèmes

### Erreur: "Package 'System.Windows.Forms' is not compatible"

```powershell
# Vérifier la version de .NET
dotnet --version
# Devrait être: 8.0.x

# Si version différente, ajuster:
dotnet add package System.Windows.Forms --version 7.0.0
# ou
dotnet add package System.Windows.Forms --version 6.0.0
```

### Erreur: "NU1101: Unable to find package"

```powershell
# Nettoyer le cache NuGet
dotnet nuget locals all --clear

# Retenter
dotnet restore
```

### Erreur de compilation sur FolderBrowserDialog

Si vous voyez:
```
The type or namespace name 'Forms' does not exist in the namespace 'System.Windows'
```

C'est que le package n'est pas installé correctement. Vérifier:

```powershell
# Lister les packages installés
dotnet list package

# Devrait contenir:
# > System.Windows.Forms   8.0.0
```

---

## 📦 Résumé des Commandes

**Installation complète en 3 commandes:**

```powershell
# 1. Se placer dans le projet
cd "a:\controler manette\GamePadControllerPro_v1.0_WithSetup"

# 2. Ajouter la dépendance
dotnet add package System.Windows.Forms --version 8.0.0

# 3. Restaurer et compiler
dotnet restore ; dotnet build

# ✅ C'est fait !
```

---

## 🎯 Prochaine Étape

Une fois les dépendances installées:

1. ✅ Compiler le projet
2. ✅ Lancer l'application
3. ✅ Tester la fonctionnalité Bibliothèque
4. ✅ Sélectionner votre dossier Games
5. ✅ Profiter des nouvelles features !

Voir `QUICK_START.md` pour la suite.

---

**Note:** Les erreurs de compilation que vous voyez actuellement (`InitializeComponent does not exist`) sont normales car les fichiers XAML n'ont pas encore été compilés. Après installation des dépendances et compilation, ces erreurs disparaîtront.
