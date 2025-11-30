using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using GamePadControllerPro.Models;
using GamePadControllerPro.Services;

namespace GamePadControllerPro
{
    public partial class MainWindow : Window
    {
        private static string logPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug.log");
        private readonly DispatcherTimer _updateTimer;
        private readonly DispatcherTimer _backgroundAnimationTimer;
        private readonly Random _random = new Random();
        private readonly List<Ellipse> _particles = new List<Ellipse>();
        private readonly CalibrationService _calibrationService;
        private DispatcherTimer? _calibrationTimer;
        private bool _isCalibrating = false;
        private bool _isLoading = true; // NOUVEAU: flag pour empêcher events pendant Init
        private ControllerOverlay? _overlayWindow = null; // NOUVEAU: Fenêtre overlay
        private StickDiagnostic? _lastDiagnostic;
        private double _backgroundAnimationAngle = 0;

        private void Log(string message)
        {
            try
            {
                File.AppendAllText(logPath, $"[{DateTime.Now:HH:mm:ss.fff}] MainWindow: {message}\n");
            }
            catch { }
        }

        public MainWindow()
        {
            Log("Constructor BEGIN");
            
            try
            {
                Log("Calling InitializeComponent()...");
                InitializeComponent();
                Log("InitializeComponent() OK");

                Log("Creating CalibrationService...");
                _calibrationService = new CalibrationService();
                Log("CalibrationService OK");

                Log("Creating DispatcherTimer...");
                _updateTimer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(16) // ~60 FPS
                };
                _updateTimer.Tick += UpdateTimer_Tick;
                _updateTimer.Start();
                Log("DispatcherTimer OK");

                Log("Subscribing to GamepadService...");
                GamepadService.Instance.StateUpdated += OnGamepadStateUpdated;
                Log("GamepadService subscription OK");

                Log("Loading settings...");
                LoadSettings();
                Log("Settings loaded OK");
                
                _isLoading = false; // NOUVEAU: Init terminé, events OK
                
                // Démarrer le service de bibliothèque de jeux
                Log("Starting GameLibraryService...");
                GameLibraryService.Instance.Start();
                Log("GameLibraryService started");
                
                // Initialiser les animations du background
                Log("Starting background animations...");
                InitializeBackgroundAnimations();
                _backgroundAnimationTimer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(50) // 20 FPS pour le background
                };
                _backgroundAnimationTimer.Tick += BackgroundAnimation_Tick;
                _backgroundAnimationTimer.Start();
                Log("Background animations started");
                
                // Vérifier les mises à jour au démarrage si activé
                if (AutoUpdateToggle.IsChecked ?? true)
                {
                    _ = CheckForUpdatesOnStartup();
                }
                
                Log("Constructor SUCCESS");
            }
            catch (Exception ex)
            {
                Log($"ERREUR Constructor: {ex.GetType().Name}");
                Log($"Message: {ex.Message}");
                Log($"StackTrace: {ex.StackTrace}");
                throw;
            }
        }

        private void InitializeBackgroundAnimations()
        {
            // Créer particules flottantes
            for (int i = 0; i < 30; i++)
            {
                var particle = new Ellipse
                {
                    Width = _random.Next(2, 6),
                    Height = _random.Next(2, 6),
                    Fill = new SolidColorBrush(Color.FromArgb(
                        (byte)_random.Next(30, 80),
                        (byte)_random.Next(0, 255),
                        (byte)_random.Next(200, 255),
                        (byte)_random.Next(200, 255)
                    ))
                };
                
                Canvas.SetLeft(particle, _random.Next(0, 1400));
                Canvas.SetTop(particle, _random.Next(0, 900));
                
                particle.RenderTransform = new TranslateTransform();
                ParticlesCanvas.Children.Add(particle);
                _particles.Add(particle);
            }
            
            // Animer les cercles de gradient
            AnimateGradientCircle(AnimatedCircle1, 20, 15, -200, -150, -250, -180);
            AnimateGradientCircle(AnimatedCircle2, 25, 18, 0, -100, -200, -200);
            AnimateGradientCircle(AnimatedCircle3, 30, 22, 0, 0, 100, 100);
        }
        
        private void AnimateGradientCircle(Ellipse circle, double duration1, double duration2, 
                                          double fromX, double fromY, double toX, double toY)
        {
            var animation = new DoubleAnimation
            {
                From = fromX,
                To = toX,
                Duration = TimeSpan.FromSeconds(duration1),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            };
            
            var animation2 = new DoubleAnimation
            {
                From = fromY,
                To = toY,
                Duration = TimeSpan.FromSeconds(duration2),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            };
            
            var transform = new TranslateTransform();
            circle.RenderTransform = transform;
            
            transform.BeginAnimation(TranslateTransform.XProperty, animation);
            transform.BeginAnimation(TranslateTransform.YProperty, animation2);
        }
        
        private void BackgroundAnimation_Tick(object? sender, EventArgs e)
        {
            _backgroundAnimationAngle += 0.02;
            
            // Animer les particules
            for (int i = 0; i < _particles.Count; i++)
            {
                var particle = _particles[i];
                var transform = (TranslateTransform)particle.RenderTransform;
                
                // Mouvement sinusoïdal
                var offsetX = Math.Sin(_backgroundAnimationAngle + i * 0.5) * 2;
                var offsetY = Math.Cos(_backgroundAnimationAngle * 0.7 + i * 0.3) * 2;
                
                transform.X += offsetX;
                transform.Y += offsetY;
                
                // Reboucler si la particule sort de l'écran
                var left = Canvas.GetLeft(particle) + transform.X;
                var top = Canvas.GetTop(particle) + transform.Y;
                
                if (left < -10) transform.X = 1410 - Canvas.GetLeft(particle);
                if (left > 1410) transform.X = -10 - Canvas.GetLeft(particle);
                if (top < -10) transform.Y = 910 - Canvas.GetTop(particle);
                if (top > 910) transform.Y = -10 - Canvas.GetTop(particle);
            }
            
            // Animer le gradient radial du fond
            if (BackgroundGradient != null)
            {
                var centerX = 0.5 + Math.Sin(_backgroundAnimationAngle * 0.3) * 0.2;
                var centerY = 0.5 + Math.Cos(_backgroundAnimationAngle * 0.4) * 0.2;
                BackgroundGradient.Center = new Point(centerX, centerY);
                BackgroundGradient.GradientOrigin = new Point(centerX, centerY);
            }
        }

        private async System.Threading.Tasks.Task CheckForUpdatesOnStartup()
        {
            try
            {
                await System.Threading.Tasks.Task.Delay(2000); // Attendre 2s après le démarrage
                var updateInfo = await UpdateService.Instance.CheckForUpdatesAsync();
                
                if (updateInfo != null)
                {
                    // Mise à jour disponible - afficher la fenêtre
                    Dispatcher.Invoke(() =>
                    {
                        var updateWindow = new UpdateWindow(updateInfo);
                        updateWindow.Owner = this;
                        updateWindow.ShowDialog();
                    });
                }
            }
            catch
            {
                // Ignorer les erreurs silencieuses au démarrage
            }
        }

        private void LoadSettings()
        {
            var settings = SettingsManager.Instance.CurrentSettings;

            // Load theme
            ThemeSelector.SelectedIndex = (int)settings.Theme;

            // Load gamepad enabled state
            MasterToggle.IsChecked = settings.GamepadEnabled;

            // Load left stick settings
            LeftDeadzoneSlider.Value = settings.LeftJoystick.DeadZone;
            LeftSensitivitySlider.Value = settings.LeftJoystick.Sensitivity;
            LeftCurveSlider.Value = settings.LeftJoystick.ResponseCurve;
            LeftSaturationSlider.Value = settings.LeftJoystick.Saturation;
            LeftInvertXCheck.IsChecked = settings.LeftJoystick.InvertX;
            LeftInvertYCheck.IsChecked = settings.LeftJoystick.InvertY;

            // Load startup setting
            StartupToggle.IsChecked = StartupManager.IsStartupEnabled();
        }

        private void UpdateTimer_Tick(object? sender, EventArgs e)
        {
            var state = GamepadService.Instance.GetCurrentState();
            bool isEnabled = GamepadService.Instance.IsEnabled;

            // Update connection status avec logique améliorée
            if (!state.IsConnected)
            {
                // Manette physiquement déconnectée
                StatusIndicator.Fill = (SolidColorBrush)FindResource("DangerBrush");
                StatusText.Text = "Disconnected";
                StatusText.Foreground = (SolidColorBrush)FindResource("DangerBrush");
            }
            else if (!isEnabled)
            {
                // Manette connectée mais désactivée par l'utilisateur
                StatusIndicator.Fill = new SolidColorBrush(Color.FromRgb(255, 165, 0)); // Orange
                StatusText.Text = "Disabled";
                StatusText.Foreground = new SolidColorBrush(Color.FromRgb(255, 165, 0));
            }
            else
            {
                // Manette connectée ET activée
                StatusIndicator.Fill = (SolidColorBrush)FindResource("SuccessBrush");
                StatusText.Text = "Connected";
                StatusText.Foreground = (SolidColorBrush)FindResource("SuccessBrush");
            }

            // Update precision data only (visual is handled by ControllerVisualizer)
            UpdateStickData(state.LeftStick, true);
            UpdateStickData(state.RightStick, false);

            // Update calibration if in progress
            if (_isCalibrating)
            {
                _calibrationService.AddSample(state.LeftStick.RawX, state.LeftStick.RawY);
                
                var progress = _calibrationService.Progress;
                CalibrateButton.Content = $"🎯 CALIBRATING... {progress}%";

                if (progress >= 100)
                {
                    CompleteCalibration();
                }
            }
        }

        private void UpdateStickData(JoystickState stick, bool isLeft)
        {
            var valueText = isLeft ? LeftStickValues : RightStickValues;
            var rawText = isLeft ? LeftStickRaw : RightStickRaw;
            var magnitudeText = isLeft ? LeftStickMagnitude : RightStickMagnitude;

            // Update value texts with MAXIMUM PRECISION (5 decimals)
            valueText.Text = $"X: {stick.X:F5} | Y: {stick.Y:F5}";
            rawText.Text = $"Raw: {stick.RawX:F5}, {stick.RawY:F5}";
            magnitudeText.Text = $"Mag: {stick.Magnitude:F5} | Angle: {stick.Angle:F1}°";
        }

        private void OnGamepadStateUpdated(object? sender, GamepadState state)
        {
            // This event is raised from a background thread, so we need to marshal to UI thread
            Dispatcher.Invoke(() =>
            {
                // Updates are handled in UpdateTimer_Tick
            });
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void OverlayToggle_Checked(object sender, RoutedEventArgs e)
        {
            if (_overlayWindow == null || !_overlayWindow.IsVisible)
            {
                _overlayWindow = new ControllerOverlay();
                _overlayWindow.Closed += (s, args) => {
                    // Quand l'overlay se ferme, décocher le toggle
                    OverlayToggle.IsChecked = false;
                };
                _overlayWindow.Show();
            }
        }

        private void OverlayToggle_Unchecked(object sender, RoutedEventArgs e)
        {
            if (_overlayWindow != null && _overlayWindow.IsVisible)
            {
                _overlayWindow.Close();
                _overlayWindow = null;
            }
        }

        private void ShowOverlay_Click(object sender, RoutedEventArgs e)
        {
            if (_overlayWindow == null || !_overlayWindow.IsVisible)
            {
                _overlayWindow = new ControllerOverlay();
                _overlayWindow.Show();
            }
            else
            {
                _overlayWindow.Activate();
            }
        }

        private void MasterToggle_Changed(object sender, RoutedEventArgs e)
        {
            bool enabled = MasterToggle.IsChecked ?? false;
            GamepadService.Instance.SetEnabled(enabled);
            
            var settings = SettingsManager.Instance.CurrentSettings;
            settings.GamepadEnabled = enabled;
            SettingsManager.Instance.SaveSettings();
        }

        private void ThemeSelector_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (ThemeSelector.SelectedIndex < 0) return;

            var theme = (AppTheme)ThemeSelector.SelectedIndex;
            ThemeManager.Instance.ApplyTheme(theme);

            var settings = SettingsManager.Instance.CurrentSettings;
            settings.Theme = theme;
            SettingsManager.Instance.SaveSettings();
        }

        private void LeftSettings_Changed(object sender, RoutedEventArgs e)
        {
            if (_isLoading) return; // NOUVEAU: ignore events pendant Init
            UpdateLeftStickSettings();
        }

        private void UpdateLeftStickSettings()
        {
            if (_isLoading) return; // NOUVEAU: protection supplémentaire
            
            var settings = SettingsManager.Instance.CurrentSettings.LeftJoystick;

            // Update deadzone
            settings.DeadZone = (float)LeftDeadzoneSlider.Value;
            LeftDeadzoneValue.Text = $"{settings.DeadZone * 100:F0}%";
            
            // Deadzone circle visualization removed (now in ControllerVisualizer)
            // double deadzoneRadius = settings.DeadZone * 300;
            // LeftDeadzoneCircle.Width = deadzoneRadius;
            // LeftDeadzoneCircle.Height = deadzoneRadius;
            // Canvas.SetLeft(LeftDeadzoneCircle, 150 - deadzoneRadius / 2);
            // Canvas.SetTop(LeftDeadzoneCircle, 150 - deadzoneRadius / 2);

            // Update sensitivity
            settings.Sensitivity = (float)LeftSensitivitySlider.Value;
            LeftSensitivityValue.Text = $"{settings.Sensitivity:F2}x";

            // Update response curve
            settings.ResponseCurve = (float)LeftCurveSlider.Value;
            LeftCurveValue.Text = $"{settings.ResponseCurve:F2}";

            // Update saturation
            settings.Saturation = (float)LeftSaturationSlider.Value;
            LeftSaturationValue.Text = $"{settings.Saturation * 100:F0}%";

            // Update inversion
            settings.InvertX = LeftInvertXCheck.IsChecked ?? false;
            settings.InvertY = LeftInvertYCheck.IsChecked ?? false;

            SettingsManager.Instance.SaveSettings();
        }

        private void StartupToggle_Changed(object sender, RoutedEventArgs e)
        {
            bool enabled = StartupToggle.IsChecked ?? false;
            StartupManager.SetStartup(enabled);

            var settings = SettingsManager.Instance.CurrentSettings;
            settings.StartWithWindows = enabled;
            SettingsManager.Instance.SaveSettings();
        }

        private async void CheckUpdateButton_Click(object sender, RoutedEventArgs e)
        {
            CheckUpdateButton.IsEnabled = false;
            CheckUpdateButton.Content = "🔄 VÉRIFICATION...";

            try
            {
                var updateInfo = await UpdateService.Instance.CheckForUpdatesAsync();
                
                if (updateInfo != null)
                {
                    // Mise à jour disponible
                    var updateWindow = new UpdateWindow(updateInfo);
                    updateWindow.Owner = this;
                    updateWindow.ShowDialog();
                }
                else
                {
                    // Déjà à jour
                    MessageBox.Show(
                        $"Vous utilisez déjà la dernière version ({UpdateService.Instance.GetCurrentVersion()}).",
                        "Aucune mise à jour",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur lors de la vérification des mises à jour:\n{ex.Message}",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
            finally
            {
                CheckUpdateButton.Content = "🔄 VÉRIFIER LES MISES À JOUR";
                CheckUpdateButton.IsEnabled = true;
            }
        }

        private void CalibrateButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isCalibrating)
            {
                StartCalibration();
            }
            else
            {
                CancelCalibration();
            }
        }

        private void StartCalibration()
        {
            _isCalibrating = true;
            _calibrationService.StartDiagnostic();
            StickVisualizer.Reset();
            ResultsPanel.Visibility = Visibility.Collapsed;
            
            // Afficher le visualiseur
            StickVisualizer.Visibility = Visibility.Visible;
            
            // Activer/Désactiver boutons
            CalibrateButton.IsEnabled = false;
            CancelCalibrationButton.IsEnabled = true;
            
            // Démarrer le timer de mise à jour (60 FPS)
            if (_calibrationTimer == null)
            {
                _calibrationTimer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(16) // ~60 FPS
                };
                _calibrationTimer.Tick += CalibrationTimer_Tick;
            }
            _calibrationTimer.Start();
            
            MessageBox.Show(
                "🔄 Faites 6 tours complets avec le stick gauche:\n\n" +
                "Tours 1-3: Sens HORAIRE ➡️\n" +
                "Tours 4-6: Sens ANTI-HORAIRE ⬅️\n\n" +
                "Regardez les instructions à l'écran !",
                "Calibration Démarrée",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void OnCalibrationComplete(StickDiagnostic diagnostic)
        {
            _lastDiagnostic = diagnostic;
            _isCalibrating = false;
            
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
            CalibrateButton.IsEnabled = true;
            CancelCalibrationButton.IsEnabled = false;
            
            // Message de fin
            var messageType = hasIssues ? MessageBoxImage.Warning : MessageBoxImage.Information;
            var messageTitle = hasIssues ? "⚠️ Problèmes Détectés" : "✅ Calibration Réussie";
            var messageText = hasIssues 
                ? $"Stick défectueux détecté !\n\n{diagnostic.Issues.Length} problème(s) identifié(s).\n\nCliquez sur APPLIQUER pour corriger automatiquement."
                : "Stick en parfait état !\n\nVous pouvez appliquer les paramètres optimaux.";
            
            MessageBox.Show(messageText, messageTitle, MessageBoxButton.OK, messageType);
        }
        
        private void ApplyCalibration_Click(object sender, RoutedEventArgs e)
        {
            if (_lastDiagnostic == null)
                return;
            
            var settings = _lastDiagnostic.SuggestedSettings;
            var leftSettings = SettingsManager.Instance.CurrentSettings.LeftJoystick;
            
            // Appliquer les paramètres
            leftSettings.DeadZone = settings.DeadZone;
            leftSettings.Sensitivity = settings.Sensitivity;
            leftSettings.CalibrationOffsetX = settings.CalibrationOffsetX;
            leftSettings.CalibrationOffsetY = settings.CalibrationOffsetY;
            
            // Mettre à jour les sliders
            LeftDeadzoneSlider.Value = settings.DeadZone;
            LeftSensitivitySlider.Value = settings.Sensitivity;
            
            // Sauvegarder
            SettingsManager.Instance.SaveSettings();
            
            MessageBox.Show(
                "✅ Paramètres appliqués avec succès !\n\n" +
                $"DeadZone: {settings.DeadZone:F2}\n" +
                $"Sensitivity: {settings.Sensitivity:F2}",
                "Succès",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        
        private void CalibrationTimer_Tick(object? sender, EventArgs e)
        {
            if (!_isCalibrating)
                return;
            
            var state = GamepadService.Instance.GetCurrentState();
            if (!state.IsConnected)
            {
                _calibrationTimer?.Stop();
                MessageBox.Show("❌ Manette déconnectée !", "Erreur", 
                               MessageBoxButton.OK, MessageBoxImage.Error);
                CancelCalibration();
                return;
            }
            
            // Récupérer les valeurs brutes du stick gauche
            float x = state.LeftStick.RawX;
            float y = state.LeftStick.RawY;
            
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
                _calibrationTimer?.Stop();
                OnCalibrationComplete(diagnostic);
            }
        }
        
        private void CompleteCalibration()
        {
            // Ancienne méthode - ne devrait plus être appelée
            var result = _calibrationService.CompleteCalibration();
            _isCalibrating = false;

            if (result.HasValue)
            {
                var settings = SettingsManager.Instance.CurrentSettings.LeftJoystick;
                settings.CalibrationOffsetX = result.Value.offsetX;
                settings.CalibrationOffsetY = result.Value.offsetY;

                // Ask user if they want to apply suggested deadzone
                var msgResult = MessageBox.Show(
                    $"Calibration complete!\n\n" +
                    $"Detected offset:\n" +
                    $"X: {result.Value.offsetX:F4}\n" +
                    $"Y: {result.Value.offsetY:F4}\n\n" +
                    $"Suggested deadzone: {result.Value.suggestedDeadzone * 100:F1}%\n\n" +
                    $"Would you like to apply the suggested deadzone?",
                    "Calibration Complete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (msgResult == MessageBoxResult.Yes)
                {
                    settings.DeadZone = result.Value.suggestedDeadzone;
                    LeftDeadzoneSlider.Value = settings.DeadZone;
                }

                SettingsManager.Instance.SaveSettings();
            }
            else
            {
                MessageBox.Show(
                    "Calibration failed. Please try again.",
                    "Calibration Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                
                CalibrateButton.Content = "🎯 CALIBRATE LEFT STICK";
            }
        }

        private void CancelCalibration()
        {
            _calibrationTimer?.Stop();
            _isCalibrating = false;
            StickVisualizer.Reset();
            StickVisualizer.Visibility = Visibility.Collapsed;
            
            // Réinitialiser boutons
            CalibrateButton.IsEnabled = true;
            CancelCalibrationButton.IsEnabled = false;
            ResultsPanel.Visibility = Visibility.Collapsed;
        }
        
        private void CancelCalibration_Click(object sender, RoutedEventArgs e)
        {
            CancelCalibration();
        }

        // RIGHT STICK SETTINGS HANDLERS
        private void RightSettings_Changed(object sender, RoutedEventArgs e)
        {
            if (_isLoading) return;
            UpdateRightStickSettings();
        }

        private void UpdateRightStickSettings()
        {
            if (_isLoading) { return; }

            var settings = SettingsManager.Instance.CurrentSettings.RightJoystick;

            // Right Deadzone Circle visualization removed (now in ControllerVisualizer)
            // double deadzoneRadius = settings.DeadZone * 300;
            // RightDeadzoneCircle.Width = deadzoneRadius;
            // RightDeadzoneCircle.Height = deadzoneRadius;
            // Canvas.SetLeft(RightDeadzoneCircle, 150 - deadzoneRadius / 2);
            // Canvas.SetTop(RightDeadzoneCircle, 150 - deadzoneRadius / 2);

            // Update sliders from settings
            RightDeadzoneSlider.Value = settings.DeadZone;
            RightSensitivitySlider.Value = settings.Sensitivity;
            RightCurveSlider.Value = settings.ResponseCurve;
            RightSaturationSlider.Value = settings.Saturation;
            RightInvertXCheck.IsChecked = settings.InvertX;
            RightInvertYCheck.IsChecked = settings.InvertY;
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            _updateTimer?.Stop();
            GamepadService.Instance.StateUpdated -= OnGamepadStateUpdated;
            base.OnClosing(e);
        }
    }
}
