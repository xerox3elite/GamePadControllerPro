# 🔌 Guide d'Intégration - Calibration Visuelle

## 📝 Étapes d'Intégration

### 1️⃣ Ajouter le Visualiseur dans MainWindow.xaml

**Trouver la section de calibration** et ajouter le contrôle :

```xml
<!-- Dans MainWindow.xaml -->
<TabItem Header="🎯 CALIBRATION">
    <Grid>
        <!-- Autres contrôles existants -->
        
        <!-- NOUVEAU: Visualiseur de calibration -->
        <Border Background="#0d0d0d" 
                CornerRadius="10" 
                Padding="20"
                Margin="20"
                HorizontalAlignment="Center"
                VerticalAlignment="Center">
            
            <StackPanel>
                <TextBlock Text="CALIBRATION VISUELLE" 
                          FontSize="24" 
                          Foreground="#00ff41"
                          FontWeight="Bold"
                          HorizontalAlignment="Center"
                          Margin="0,0,0,20"/>
                
                <!-- Le visualiseur -->
                <controls:StickCalibrationVisualizer x:Name="StickVisualizer"
                                                    Width="300" 
                                                    Height="300"/>
                
                <!-- Boutons de contrôle -->
                <StackPanel Orientation="Horizontal" 
                           HorizontalAlignment="Center"
                           Margin="0,20,0,0">
                    
                    <Button x:Name="StartCalibrationBtn"
                           Content="🎯 DÉMARRER"
                           Click="StartCalibration_Click"
                           Style="{StaticResource ModernButton}"
                           Width="150"
                           Height="40"
                           Margin="5"/>
                    
                    <Button x:Name="CancelCalibrationBtn"
                           Content="❌ ANNULER"
                           Click="CancelCalibration_Click"
                           Style="{StaticResource ModernButton}"
                           Width="150"
                           Height="40"
                           Margin="5"
                           IsEnabled="False"/>
                    
                    <Button x:Name="ApplySettingsBtn"
                           Content="✅ APPLIQUER"
                           Click="ApplySettings_Click"
                           Style="{StaticResource ModernButton}"
                           Width="150"
                           Height="40"
                           Margin="5"
                           IsEnabled="False"/>
                </StackPanel>
                
                <!-- Zone de résultats -->
                <Border Background="#1a1a1a"
                       CornerRadius="5"
                       Padding="15"
                       Margin="0,20,0,0"
                       Visibility="Collapsed"
                       x:Name="ResultsPanel">
                    
                    <StackPanel>
                        <TextBlock Text="📊 RÉSULTATS DU DIAGNOSTIC"
                                  FontSize="18"
                                  Foreground="#00ff41"
                                  FontWeight="Bold"
                                  Margin="0,0,0,10"/>
                        
                        <ScrollViewer MaxHeight="200" 
                                     VerticalScrollBarVisibility="Auto">
                            <TextBlock x:Name="ResultsText"
                                      Foreground="#ffffff"
                                      TextWrapping="Wrap"
                                      FontFamily="Consolas"
                                      FontSize="12"/>
                        </ScrollViewer>
                    </StackPanel>
                </Border>
            </StackPanel>
        </Border>
    </Grid>
</TabItem>
```

---

### 2️⃣ Ajouter le Code-Behind dans MainWindow.xaml.cs

```csharp
using System;
using System.Windows;
using System.Windows.Threading;
using GamePadControllerPro.Services;
using GamePadControllerPro.Models;
using SharpDX.XInput;

namespace GamePadControllerPro
{
    public partial class MainWindow : Window
    {
        private readonly CalibrationService _calibrationService;
        private readonly GamepadService _gamepadService;
        private DispatcherTimer _calibrationTimer;
        private StickDiagnostic _lastDiagnostic;
        
        public MainWindow()
        {
            InitializeComponent();
            
            _calibrationService = new CalibrationService();
            _gamepadService = GamepadService.Instance;
            
            // Timer pour mettre à jour la visualisation à 60 FPS
            _calibrationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(16) // ~60 FPS
            };
            _calibrationTimer.Tick += CalibrationTimer_Tick;
        }
        
        /// <summary>
        /// Démarrage de la calibration
        /// </summary>
        private void StartCalibration_Click(object sender, RoutedEventArgs e)
        {
            // Réinitialiser
            _calibrationService.StartDiagnostic();
            StickVisualizer.Reset();
            ResultsPanel.Visibility = Visibility.Collapsed;
            
            // Activer/Désactiver boutons
            StartCalibrationBtn.IsEnabled = false;
            CancelCalibrationBtn.IsEnabled = true;
            ApplySettingsBtn.IsEnabled = false;
            
            // Démarrer le timer de mise à jour
            _calibrationTimer.Start();
            
            MessageBox.Show(
                "🔄 Faites 6 tours complets avec le stick gauche:\n\n" +
                "1-3: Sens HORAIRE ➡️\n" +
                "4-6: Sens ANTI-HORAIRE ⬅️\n\n" +
                "Regardez les instructions à l'écran !",
                "Calibration Démarrée",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }
        
        /// <summary>
        /// Annulation de la calibration
        /// </summary>
        private void CancelCalibration_Click(object sender, RoutedEventArgs e)
        {
            _calibrationTimer.Stop();
            _calibrationService.CancelCalibration();
            StickVisualizer.Reset();
            
            // Réinitialiser boutons
            StartCalibrationBtn.IsEnabled = true;
            CancelCalibrationBtn.IsEnabled = false;
            ApplySettingsBtn.IsEnabled = false;
            ResultsPanel.Visibility = Visibility.Collapsed;
        }
        
        /// <summary>
        /// Mise à jour de la calibration (60 FPS)
        /// </summary>
        private void CalibrationTimer_Tick(object sender, EventArgs e)
        {
            if (!_calibrationService.IsDiagnosing)
                return;
            
            // Récupérer l'état de la manette
            var controller = new Controller(UserIndex.One);
            if (!controller.IsConnected)
            {
                _calibrationTimer.Stop();
                MessageBox.Show("❌ Manette déconnectée !", "Erreur", 
                               MessageBoxButton.OK, MessageBoxImage.Error);
                CancelCalibration_Click(null, null);
                return;
            }
            
            var state = controller.GetState();
            var gamepad = state.Gamepad;
            
            // Normaliser les valeurs du stick gauche [-32768, 32767] → [-1, 1]
            float x = gamepad.LeftThumbX / 32768f;
            float y = gamepad.LeftThumbY / 32768f;
            
            // Ajouter l'échantillon
            _calibrationService.AddDiagnosticSample(x, y);
            
            // Mettre à jour la visualisation
            StickVisualizer.UpdatePosition(x, y);
            StickVisualizer.UpdateRotationInfo(
                _calibrationService.CompletedRotations,
                _calibrationService.DiagnosticInstructions
            );
            
            // Vérifier si la calibration est terminée
            var diagnostic = _calibrationService.CompleteDiagnostic();
            if (diagnostic != null)
            {
                _calibrationTimer.Stop();
                OnCalibrationComplete(diagnostic);
            }
        }
        
        /// <summary>
        /// Fin de la calibration
        /// </summary>
        private void OnCalibrationComplete(StickDiagnostic diagnostic)
        {
            _lastDiagnostic = diagnostic;
            
            // Afficher les résultats
            double avgError = diagnostic.DriftMagnitude * 100;
            bool hasIssues = diagnostic.Issues.Length > 0;
            
            StickVisualizer.ShowResults(avgError, hasIssues);
            
            // Construire le texte des résultats
            var resultsText = "📊 DIAGNOSTIC TERMINÉ\n\n";
            
            if (diagnostic.HasDrift)
            {
                resultsText += $"⚠️ DRIFT DÉTECTÉ\n";
                resultsText += $"   Magnitude: {diagnostic.DriftMagnitude * 100:F1}%\n";
                resultsText += $"   Angle: {diagnostic.DriftAngle:F0}°\n\n";
            }
            
            if (diagnostic.Issues.Length > 0)
            {
                resultsText += "🔍 PROBLÈMES DÉTECTÉS:\n";
                foreach (var issue in diagnostic.Issues)
                {
                    resultsText += $"   {issue}\n";
                }
                resultsText += "\n";
            }
            else
            {
                resultsText += "✅ Aucun problème détecté !\n\n";
            }
            
            resultsText += "💡 PARAMÈTRES SUGGÉRÉS:\n";
            resultsText += $"   DeadZone: {diagnostic.SuggestedSettings.DeadZone:F2}\n";
            resultsText += $"   Sensitivity: {diagnostic.SuggestedSettings.Sensitivity:F2}\n";
            
            if (diagnostic.HasDrift)
            {
                resultsText += $"   CalibrationOffsetX: {diagnostic.SuggestedSettings.CalibrationOffsetX:F3}\n";
                resultsText += $"   CalibrationOffsetY: {diagnostic.SuggestedSettings.CalibrationOffsetY:F3}\n";
            }
            
            ResultsText.Text = resultsText;
            ResultsPanel.Visibility = Visibility.Visible;
            
            // Activer boutons
            StartCalibrationBtn.IsEnabled = true;
            CancelCalibrationBtn.IsEnabled = false;
            ApplySettingsBtn.IsEnabled = true;
            
            // Message de fin
            var messageType = hasIssues ? MessageBoxImage.Warning : MessageBoxImage.Information;
            var messageTitle = hasIssues ? "⚠️ Problèmes Détectés" : "✅ Calibration Réussie";
            var messageText = hasIssues 
                ? $"Stick défectueux détecté !\n\n{diagnostic.Issues.Length} problème(s) identifié(s).\n\nCliquez sur APPLIQUER pour corriger automatiquement."
                : "Stick en parfait état !\n\nVous pouvez appliquer les paramètres optimaux.";
            
            MessageBox.Show(messageText, messageTitle, MessageBoxButton.OK, messageType);
        }
        
        /// <summary>
        /// Application des paramètres suggérés
        /// </summary>
        private void ApplySettings_Click(object sender, RoutedEventArgs e)
        {
            if (_lastDiagnostic == null)
                return;
            
            var settings = _lastDiagnostic.SuggestedSettings;
            
            // Appliquer au service gamepad
            _gamepadService.UpdateLeftStickSettings(settings);
            
            // Mettre à jour les sliders de l'interface (si présents)
            // DeadZoneSlider.Value = settings.DeadZone;
            // SensitivitySlider.Value = settings.Sensitivity;
            // etc.
            
            // Sauvegarder dans la configuration
            var settingsManager = SettingsManager.Instance;
            settingsManager.SaveSettings(new AppSettings
            {
                LeftStick = settings,
                // ... autres paramètres
            });
            
            MessageBox.Show(
                "✅ Paramètres appliqués avec succès !\n\n" +
                $"DeadZone: {settings.DeadZone:F2}\n" +
                $"Sensitivity: {settings.Sensitivity:F2}",
                "Succès",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
            
            ApplySettingsBtn.IsEnabled = false;
        }
    }
}
```

---

### 3️⃣ Ajouter le Namespace dans MainWindow.xaml

En haut du fichier XAML, ajouter :

```xml
<Window x:Class="GamePadControllerPro.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:controls="clr-namespace:GamePadControllerPro.Controls"
        ...>
```

---

### 4️⃣ Créer un Style de Bouton Moderne (Optionnel)

Dans `App.xaml` ou `MainWindow.xaml.Resources` :

```xml
<Style x:Key="ModernButton" TargetType="Button">
    <Setter Property="Background" Value="#00ff41"/>
    <Setter Property="Foreground" Value="#000000"/>
    <Setter Property="FontWeight" Value="Bold"/>
    <Setter Property="BorderThickness" Value="0"/>
    <Setter Property="Cursor" Value="Hand"/>
    <Setter Property="Template">
        <Setter.Value>
            <ControlTemplate TargetType="Button">
                <Border Background="{TemplateBinding Background}"
                       CornerRadius="5"
                       Padding="10">
                    <ContentPresenter HorizontalAlignment="Center"
                                     VerticalAlignment="Center"/>
                </Border>
                <ControlTemplate.Triggers>
                    <Trigger Property="IsMouseOver" Value="True">
                        <Setter Property="Background" Value="#00dd38"/>
                    </Trigger>
                    <Trigger Property="IsPressed" Value="True">
                        <Setter Property="Background" Value="#00bb30"/>
                    </Trigger>
                    <Trigger Property="IsEnabled" Value="False">
                        <Setter Property="Background" Value="#555555"/>
                        <Setter Property="Foreground" Value="#888888"/>
                    </Trigger>
                </ControlTemplate.Triggers>
            </ControlTemplate>
        </Setter.Value>
    </Setter>
</Style>
```

---

## 🔄 Workflow Complet

```
1. User clique "🎯 DÉMARRER"
   ↓
2. MessageBox avec instructions
   ↓
3. Timer démarre (60 FPS)
   ↓
4. Loop:
   - Lit stick gamepad
   - Ajoute échantillon
   - Met à jour visualiseur
   - Vérifie si 6 tours complets
   ↓
5. Diagnostic terminé
   ↓
6. Affiche résultats + suggestions
   ↓
7. User clique "✅ APPLIQUER"
   ↓
8. Paramètres appliqués et sauvegardés
```

---

## 📦 Dépendances Requises

```csharp
// Déjà installées
✅ SharpDX.XInput (lecture gamepad)
✅ System.Windows (WPF)
✅ System.Windows.Threading (DispatcherTimer)

// Vos services
✅ CalibrationService (avec nouvelles méthodes)
✅ GamepadService
✅ SettingsManager
```

---

## 🎯 Points Clés d'Intégration

### Timer à 60 FPS
```csharp
// Essentiel pour une visualisation fluide
Interval = TimeSpan.FromMilliseconds(16) // 16ms ≈ 60 FPS
```

### Normalisation des Valeurs
```csharp
// XInput retourne [-32768, 32767]
// Calibration attend [-1, 1]
float x = gamepad.LeftThumbX / 32768f;
float y = gamepad.LeftThumbY / 32768f;
```

### Gestion des États
```csharp
// Boutons activés/désactivés selon l'état
StartCalibrationBtn.IsEnabled = !calibrating;
CancelCalibrationBtn.IsEnabled = calibrating;
ApplySettingsBtn.IsEnabled = hasResults;
```

---

## 🐛 Gestion d'Erreurs

```csharp
// Manette déconnectée pendant calibration
if (!controller.IsConnected)
{
    _calibrationTimer.Stop();
    MessageBox.Show("❌ Manette déconnectée !");
    CancelCalibration_Click(null, null);
    return;
}

// Calibration incomplète
var diagnostic = _calibrationService.CompleteDiagnostic();
if (diagnostic == null)
{
    // Pas encore fini, continue...
}
```

---

## 🎨 Personnalisation

### Changer les Couleurs
```csharp
// Dans StickCalibrationVisualizer.xaml
Stroke="#00ff41"  ← Vert Matrix
Stroke="#00ddff"  ← Bleu cyan
Stroke="#ff4444"  ← Rouge erreur

// Adapter à ton thème Cyberpunk/Neon/etc.
```

### Ajuster la Taille
```xml
<controls:StickCalibrationVisualizer 
    Width="400"    ← Plus grand
    Height="400"/>
```

### Ajouter des Métriques
```csharp
// Dans CalibrationTimer_Tick
StickVisualizer.UpdateDeadZone(currentDeadzone);
StickVisualizer.ShowAxisValues(x, y);
// etc.
```

---

## ✅ Checklist d'Intégration

```
□ Ajouter namespace "controls" dans MainWindow.xaml
□ Ajouter StickCalibrationVisualizer dans l'UI
□ Créer les 3 boutons (Démarrer, Annuler, Appliquer)
□ Ajouter le code-behind dans MainWindow.xaml.cs
□ Créer le DispatcherTimer (60 FPS)
□ Implémenter StartCalibration_Click
□ Implémenter CancelCalibration_Click
□ Implémenter CalibrationTimer_Tick
□ Implémenter OnCalibrationComplete
□ Implémenter ApplySettings_Click
□ Tester avec une manette connectée
□ Vérifier les animations
□ Tester les 6 tours complets
□ Vérifier l'affichage des résultats
□ Tester l'application des paramètres
```

---

## 🚀 Résultat Final

Ton utilisateur aura maintenant :

```
✨ Interface professionnelle
✨ Visualisation en temps réel
✨ Instructions étape par étape
✨ Diagnostic précis du stick
✨ Correction automatique
✨ Animations fluides 60 FPS
✨ Expérience comme Gamepad Tester
```

---

**Temps d'intégration:** ~30 minutes  
**Difficulté:** Moyenne (copier-coller + adaptations)  
**Impact:** Énorme amélioration UX ! 🎮✨

**Bon codage !** 🚀
