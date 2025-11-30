# 📝 TODO - Futures Améliorations

## ✅ TERMINÉ (Version 1.0)

- [x] Interface WPF moderne et futuriste
- [x] 4 thèmes personnalisables (Cyberpunk, Neon, Matrix, Red)
- [x] Toggle switch ON/OFF pour la manette
- [x] Détection automatique manette Xbox
- [x] Visualisation temps réel des 2 joysticks
- [x] Calibration automatique du joystick gauche
- [x] Tous les réglages avancés (deadzone, sensitivity, curve, saturation, inversion)
- [x] Sauvegarde automatique des paramètres
- [x] Option démarrage avec Windows
- [x] Animations smooth sur tous les contrôles
- [x] Scripts de build automatique (Build.bat/ps1)
- [x] Documentation complète (README, QUICK_START, etc.)

---

## 🔥 PRIORITÉ HAUTE (Si besoin immédiat)

### Joystick Droit
- [ ] Ajouter les mêmes réglages pour le joystick droit
- [ ] Panel séparé ou tabs ?
- [ ] Calibration indépendante

### Blocage Hardware
- [ ] Rechercher solution pour blocage au niveau driver
- [ ] Tester HidGuardian integration
- [ ] Ou développer driver kernel-mode (complexe)

### Hotkeys
- [ ] Raccourci clavier global pour toggle ON/OFF
- [ ] Raccourci pour changer de profil
- [ ] Customisables par l'utilisateur

---

## ⭐ PRIORITÉ MOYENNE (Confort d'utilisation)

### Profils par Jeu
- [ ] Système de profils multiples
- [ ] Détection automatique du jeu en cours
- [ ] Switch automatique de profil selon le jeu
- [ ] Export/Import de profils (.json)
- [ ] Profils pré-configurés (Rocket League, BF6, etc.)

### System Tray
- [ ] Icône dans la barre des tâches
- [ ] Menu clic droit (Show/Hide, Exit, Quick Toggle)
- [ ] Minimiser vers le tray au lieu de la barre des tâches
- [ ] Notifications Windows pour événements importants

### Overlay In-Game
- [ ] Overlay transparent in-game
- [ ] Affichage du profil actif
- [ ] Toggle rapide depuis l'overlay
- [ ] Visualisation joystick en temps réel in-game

---

## 🎯 PRIORITÉ BASSE (Nice to have)

### Statistiques
- [ ] Temps d'utilisation par jeu
- [ ] Graphiques d'utilisation des sticks
- [ ] Patterns de jeu détectés
- [ ] Export des stats en CSV

### Support Autres Manettes
- [ ] Support PS4/PS5 (via DS4Windows ?)
- [ ] Support Nintendo Switch Pro Controller
- [ ] Détection automatique du type de manette
- [ ] Adaptation de l'interface selon la manette

### Avancé
- [ ] Macros programmables
- [ ] Remapping des boutons
- [ ] Turbo mode
- [ ] Vibration customisée
- [ ] Support manettes multiples simultanées

### Visuel
- [ ] Plus de thèmes (10+ au total)
- [ ] Thème customisable (color picker)
- [ ] Animations additionnelles
- [ ] Skins pour les joysticks (cercle, carré, hexagone)
- [ ] Mode compact (interface réduite)

---

## 🌐 INTÉGRATION WOGCE

### API REST
- [ ] Endpoint GET /status (état de la manette)
- [ ] Endpoint POST /toggle (ON/OFF)
- [ ] Endpoint GET /profile (profil actuel)
- [ ] Endpoint POST /profile (changer de profil)
- [ ] Endpoint GET /calibration (lancer calibration)
- [ ] Documentation API Swagger

### Communication Inter-Process
- [ ] Named pipes pour communication WOGCE ↔ GamePad Controller Pro
- [ ] Events pour notifier WOGCE des changements d'état
- [ ] Commandes depuis WOGCE

### UI Integration
- [ ] Plugin WOGCE pour contrôler l'app
- [ ] Panel dédié dans WOGCE
- [ ] Sync des thèmes WOGCE ↔ GamePad Controller Pro

---

## 🐛 BUGS CONNUS (À fixer si découverts)

### Actuellement aucun bug connu
- [ ] (Ajouter ici si tu trouves des bugs)

---

## 🔧 AMÉLIORATIONS TECHNIQUES

### Performance
- [ ] Optimiser le polling (adaptive rate selon l'activité)
- [ ] Réduire l'usage mémoire si possible
- [ ] Mode "Performance" vs "Quality"

### Robustesse
- [ ] Meilleure gestion des erreurs
- [ ] Logging optionnel (pour debug)
- [ ] Auto-recovery en cas de crash
- [ ] Backup automatique des settings

### Tests
- [ ] Unit tests pour les services
- [ ] Tests de calibration
- [ ] Tests de performance
- [ ] Tests sur différentes manettes

---

## 📚 DOCUMENTATION

### Vidéo/Tutoriel
- [ ] Vidéo de présentation (1-2 min)
- [ ] Tutoriel calibration (30 sec)
- [ ] Guide thèmes (30 sec)

### Site Web
- [ ] Page web de présentation
- [ ] Documentation en ligne
- [ ] Forum communauté ?

---

## 🚀 DISTRIBUTION

### Package
- [ ] Installeur MSI
- [ ] Version portable (pas d'install)
- [ ] Auto-updater (vérifier nouvelles versions)

### Store
- [ ] Microsoft Store ?
- [ ] GitHub Releases
- [ ] Versioning sémantique

---

## 💡 IDÉES EN VRAC (À évaluer)

- [ ] Mode "Gaming" qui désactive notifications Windows
- [ ] Reconnaissance vocale pour toggle ("Xbox ON", "Xbox OFF")
- [ ] Support cloud sync des profils (OneDrive, Google Drive)
- [ ] Communauté de partage de profils
- [ ] IA pour suggérer des réglages selon ton style de jeu
- [ ] Support pour volants/HOTAS/autres périphériques
- [ ] Mode "Drift Detector" qui alerte si le drift empire
- [ ] Calibration automatique périodique en background
- [ ] Comparaison avant/après calibration
- [ ] Historique des calibrations

---

## 🎯 ROADMAP SUGGERÉE

### Version 1.1 (Court terme)
- Joystick droit
- System tray
- Hotkeys basiques
- Profils par jeu

### Version 1.2 (Moyen terme)
- Intégration WOGCE
- Overlay in-game
- Support PS4/PS5
- Statistiques basiques

### Version 2.0 (Long terme)
- API REST complète
- Profils cloud
- Communauté
- Auto-updater
- Installeur MSI

---

## 📋 PROCHAINES ACTIONS IMMÉDIATES

### Pour toi (maintenant)
1. Installer .NET 8.0 SDK
2. Compiler le projet (Build.bat)
3. Tester avec ta manette Turtle Beach
4. Calibrer le joystick
5. Tester dans Rocket League et BF6
6. Me dire ce qui marche/marche pas
7. Lister tes priorités pour les améliorations

### Pour moi (selon tes retours)
1. Fixer les bugs éventuels
2. Ajouter les features que tu veux en priorité
3. Optimiser selon ton usage
4. Intégrer dans WOGCE si tu veux

---

**Cette TODO est évolutive - on complète selon tes besoins ! 🚀**

Dis-moi ce que tu veux qu'on développe en priorité après tes tests ! 🎮
