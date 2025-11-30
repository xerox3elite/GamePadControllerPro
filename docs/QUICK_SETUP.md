# 🚀 Guide de Configuration Rapide

## 📦 Configuration Initiale (Première utilisation)

### Étape 1 : Configuration du Système de Mise à Jour

#### 🔧 Pour le développeur (vous) :

1. **Créer un repository GitHub** :
   ```
   Nom suggéré : GamePadControllerPro
   Visibilité : Public ou Private
   ```

2. **Modifier le code source** :
   - Ouvrir `Services/UpdateService.cs`
   - Ligne 30 : Remplacer `VOTRE-USERNAME` par votre nom d'utilisateur GitHub
   ```csharp
   // AVANT
   private const string GitHubApiUrl = "https://api.github.com/repos/VOTRE-USERNAME/GamePadControllerPro/releases/latest";
   
   // APRÈS (exemple)
   private const string GitHubApiUrl = "https://api.github.com/repos/JohnDoe/GamePadControllerPro/releases/latest";
   ```

3. **Recompiler** :
   ```powershell
   dotnet build GamePadControllerPro.csproj --configuration Release
   ```

4. **Créer une release sur GitHub** :
   - Aller sur GitHub → Votre repo → Releases → New Release
   - Tag : `v2.1.0`
   - Title : `GamePadControllerPro v2.1.0`
   - Description : Notes de version
   - Uploader `GamePadControllerPro.exe` dans les assets
   - Publier

#### 👥 Pour les utilisateurs finaux :

1. **Activer les mises à jour automatiques** (par défaut activé) :
   - Ouvrir l'application
   - Onglet "🎮 CONTRÔLEUR"
   - Scroll dans le panneau de droite
   - Section "📱 APP SETTINGS"
   - Toggle "Auto-check updates" → ✅ ON

2. **Vérifier manuellement** :
   - Cliquer sur "🔄 VÉRIFIER LES MISES À JOUR"
   - Si disponible → "✅ INSTALLER MAINTENANT"
   - L'app se relancera automatiquement

---

## 📚 Configuration de la Bibliothèque de Jeux

### Étape 2 : Sélectionner le Dossier de Jeux

1. **Ouvrir l'onglet Bibliothèque** :
   - Cliquer sur "📚 BIBLIOTHÈQUE DE JEUX"

2. **Sélectionner le dossier principal** :
   - Cliquer "📂 SÉLECTIONNER DOSSIER DE JEUX"
   - Naviguer vers `A:\Games` (ou votre dossier de jeux)
   - Valider

3. **Scanner la bibliothèque** :
   - Cliquer "🔄 SCANNER MAINTENANT"
   - Attendre la détection (quelques secondes)
   - Les jeux détectés apparaissent dans la liste

### Étape 3 : Configurer un Profil de Jeu (Exemple BF6)

1. **Sélectionner le jeu** :
   - Cliquer sur "Battlefield 6" dans la liste

2. **Ouvrir la configuration** :
   - Cliquer "⚙️ Configurer"

3. **Paramètres disponibles** :
   
   #### Option 1 : Désactiver la manette pour ce jeu
   - Utile pour : BF6, jeux avec contrôle véhicule au clavier
   - Toggle : **"❌ Désactiver la manette pour ce jeu"** → ✅ ON
   
   #### Option 2 : Paramètres personnalisés
   - **Left Stick** :
     - Dead Zone : 0.00 - 1.00 (par défaut 0.15)
     - Sensitivity : 0.1 - 3.0 (par défaut 1.0)
     - Response Curve : 0.5 - 2.0 (par défaut 1.0)
     - Saturation : 0.5 - 1.0 (par défaut 1.0)
     - Invert X/Y : ❌/✅
   
   - **Right Stick** : Mêmes options

4. **Sauvegarder** :
   - Cliquer "💾 Sauvegarder le profil"
   - Confirmation affichée

5. **Test** :
   - Lancer le jeu (ex: BF6)
   - La manette se désactive automatiquement
   - Fermer le jeu → Manette réactivée

---

## 🎯 Configuration de la Calibration Visuelle

### Étape 4 : Calibrer le Stick (6 Rotations)

#### Pourquoi 6 rotations ?
> "Mon stick n'est pas bon, il faut que je tourne 3 tours dans le sens horaire et 3 tours sens inverse pour bien calibrer"

#### Procédure :

1. **Démarrer la calibration** :
   - Onglet "🎮 CONTRÔLEUR"
   - Section "🎯 CALIBRATION"
   - Cliquer "DÉMARRER CALIBRATION"

2. **Suivre les instructions visuelles** :
   
   **Phase 1 : Sens horaire (🔄)**
   - Tourner le stick gauche **3 tours complets** dans le sens des aiguilles d'une montre
   - Le compteur affiche : "X/6 rotations"
   - La trajectoire s'affiche en temps réel (ligne verte)
   
   **Phase 2 : Sens inverse (🔃)**
   - Tourner le stick gauche **3 tours complets** dans le sens inverse
   - Le compteur continue : "4/6, 5/6, 6/6"
   - Indicateur change : 🔄 → 🔃 → ✅

3. **Résultats** :
   - **Erreur moyenne** : % d'écart par rapport au cercle parfait
   - **Drift détecté** : Si le stick dérive au repos
   - **Dead spots** : Zones mortes détectées (8 secteurs analysés)
   - **Circularité** : Qualité du mouvement circulaire

4. **Appliquer la calibration** :
   - Si satisfait des résultats → "✅ APPLIQUER LES PARAMÈTRES"
   - Sinon → "🔄 RECOMMENCER" ou "❌ ANNULER"

#### Visualisation comme hardwaretester.com :
- ✅ Trajectoire en temps réel (polyline verte)
- ✅ Cercles de référence (100%, 66%, 33%)
- ✅ Point actuel avec glow effect
- ✅ Trail dots qui s'estompent (2 secondes)
- ✅ Erreur % affichée en direct
- ✅ Indicateur rotation : 🔄/🔃/✅

---

## 🔴🟠🟢 Comprendre le Statut de la Manette

### États possibles :

| Indicateur | Statut | Signification |
|------------|--------|---------------|
| 🟢 Vert | **Connected** | Manette branchée ET activée → Fonctionne normalement |
| 🟠 Orange | **Disabled** | Manette branchée MAIS désactivée par toggle → Clavier/souris prioritaire |
| 🔴 Rouge | **Disconnected** | Manette physiquement débranchée → Aucune entrée possible |

### Utilisation :

1. **Jeu normal** :
   - Toggle "Controller Enabled" → ✅ ON
   - Status → 🟢 Connected

2. **Jeu qui requiert clavier/souris** (ex: BF6 véhicules) :
   - Toggle "Controller Enabled" → ❌ OFF
   - Status → 🟠 Disabled
   
   **OU** utiliser le profil de jeu (automatique)

3. **Manette débranchée** :
   - Status → 🔴 Disconnected
   - Brancher la manette → Auto-détection en ~1 seconde

---

## ⚙️ Paramètres Recommandés

### Pour la plupart des jeux :
```
LEFT STICK:
- Dead Zone: 0.15
- Sensitivity: 1.0
- Response Curve: 1.0
- Saturation: 1.0
- Invert X: OFF
- Invert Y: OFF

RIGHT STICK:
- Dead Zone: 0.15
- Sensitivity: 1.0
- Response Curve: 1.0
- Saturation: 1.0
- Invert X: OFF
- Invert Y: OFF
```

### Pour stick défectueux (drift) :
```
1. Faire calibration 6 rotations
2. Appliquer les paramètres suggérés
3. Si drift persiste:
   - Augmenter Dead Zone à 0.25-0.30
   - Vérifier "Drift détecté" dans résultats calibration
```

### Pour stick trop sensible :
```
- Sensitivity: 0.5 - 0.8
- Response Curve: 1.5 - 2.0 (rend la réponse plus douce)
```

### Pour stick pas assez sensible :
```
- Sensitivity: 1.5 - 2.5
- Response Curve: 0.5 - 0.8 (rend la réponse plus agressive)
```

---

## 📂 Structure des Fichiers de Configuration

### Emplacement :
```
GamePadControllerPro/
├── config/
│   ├── appsettings.json          [Paramètres généraux]
│   ├── gameprofiles.json         [Profils par jeu]
│   └── gamelibrarysettings.json  [Config bibliothèque]
└── logs/
    ├── debug.log                  [Debug général]
    └── gamelibrary.log            [Debug bibliothèque]
```

### Sauvegarde recommandée :
Copier le dossier `config/` pour sauvegarder tous vos profils et paramètres.

---

## 🚨 Résolution de Problèmes Courants

### Problème 1 : "Aucune mise à jour trouvée"
**Cause** : URL GitHub non configurée ou release inexistante

**Solution** :
1. Vérifier `Services/UpdateService.cs` ligne 30
2. Vérifier que le repo GitHub existe
3. Vérifier qu'une release est publiée avec tag `vX.Y.Z`
4. Vérifier que l'asset .exe est uploadé

### Problème 2 : "Jeux non détectés"
**Cause** : Dossier incorrect ou structure atypique

**Solution** :
1. Vérifier que le dossier contient des .exe
2. Scan récursif jusqu'à 3 niveaux de profondeur
3. Cliquer "🔄 SCANNER MAINTENANT" pour forcer
4. Vérifier logs : `logs/gamelibrary.log`

### Problème 3 : "Profil de jeu ne s'applique pas"
**Cause** : Processus non détecté ou nom différent

**Solution** :
1. Lancer le jeu
2. Vérifier Task Manager → Nom du processus
3. Comparer avec le nom dans la bibliothèque
4. Renommer manuellement le GameEntry si nécessaire

### Problème 4 : "Calibration pas assez précise"
**Cause** : Stick vraiment défectueux

**Solution** :
1. Refaire calibration 6 rotations LENTEMENT
2. Vérifier résultats : si erreur > 30% → Stick à remplacer
3. Augmenter Dead Zone à 0.30-0.40 en attendant
4. Envisager remplacement stick ou manette

### Problème 5 : "Status reste rouge"
**Cause** : Manette XInput non compatible

**Solution** :
1. Vérifier compatibilité XInput (Xbox 360/One/Series)
2. Installer pilotes Xbox si nécessaire
3. Tester avec outil Windows : `joy.cpl`
4. Vérifier `debug.log` pour erreurs SharpDX

---

## 🎮 Exemple Complet : Configuration BF6

### Objectif :
> "Sur BF6 je ne pouvais pas désactiver la manette, ce qui m'empêchait avec clavier/souris de contrôler les véhicules"

### Étapes :

1. **Scanner la bibliothèque** :
   - Onglet "📚 BIBLIOTHÈQUE"
   - "📂 SÉLECTIONNER DOSSIER" → `E:\Games`
   - "🔄 SCANNER MAINTENANT"
   - Attendre détection de Battlefield 6

2. **Créer le profil** :
   - Cliquer sur "Battlefield 6"
   - "⚙️ Configurer"
   - Activer "❌ Désactiver la manette pour ce jeu" → ✅
   - "💾 Sauvegarder le profil"

3. **Test** :
   - Lancer BF6
   - Vérifier Status → 🟠 Disabled
   - Tester contrôle véhicule au clavier → ✅ Fonctionne
   - Fermer BF6
   - Vérifier Status → 🟢 Connected (manette réactivée)

4. **Résultat** :
   - ✅ Manette désactivée automatiquement dans BF6
   - ✅ Clavier/souris fonctionne pour les véhicules
   - ✅ Manette réactivée dans les autres jeux

---

## 📊 Monitoring en Temps Réel

### Dans l'onglet Contrôleur :
- **Status** : État actuel (Connected/Disabled/Disconnected)
- **Buttons** : Visualisation des boutons pressés (A/B/X/Y avec couleurs)
- **Triggers** : LT/RT avec barres de progression
- **Sticks** : Visualisation temps réel + valeurs numériques
  - Processed : Valeurs après calibration/curve/sensitivity
  - Raw : Valeurs brutes du hardware
  - Magnitude : Distance du centre (0.00 - 1.00)

### Dans l'onglet Bibliothèque :
- **Jeu en cours** : Indicateur "🎮 En cours..." sur le jeu actif
- **Dernière utilisation** : Timestamp de la dernière fois joué
- **Profil appliqué** : Indicateur si profil personnalisé existe

---

## 🔄 Workflow Complet Recommandé

### Installation initiale :
```
1. Lancer GamePadControllerPro.exe
2. Brancher manette Xbox (XInput)
3. Vérifier Status → 🟢 Connected
4. Configurer GitHub dans UpdateService.cs (développeur)
5. Onglet Bibliothèque → Sélectionner E:\Games
6. Scanner la bibliothèque
```

### Usage quotidien :
```
1. Lancer l'app (démarrage automatique avec Windows si activé)
2. Vérification auto-update (si activé)
3. Les jeux se lancent normalement
4. Profils s'appliquent automatiquement
5. Manette activée/désactivée selon le jeu
```

### Ajout d'un nouveau jeu :
```
1. Installer le jeu dans E:\Games
2. Onglet Bibliothèque → "🔄 SCANNER"
3. Sélectionner le nouveau jeu
4. "⚙️ Configurer" si besoin de paramètres spéciaux
5. Lancer le jeu → Profil appliqué auto
```

---

## ✅ Checklist de Validation

Avant de distribuer l'application :

- [ ] URL GitHub configurée dans UpdateService.cs
- [ ] Release GitHub créée avec .exe
- [ ] Dossier E:\Games sélectionné
- [ ] Bibliothèque scannée avec succès
- [ ] Profil BF6 configuré et testé
- [ ] Calibration 6 rotations effectuée
- [ ] Status affiche les 3 états correctement
- [ ] Auto-update activé et testé
- [ ] Démarrage avec Windows configuré (optionnel)

---

**🎮 Vous êtes prêt à utiliser GamePadControllerPro v2.1.0 !**
