using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace GamePadControllerPro.Controls
{
    public partial class StickCalibrationVisualizer : UserControl
    {
        private readonly List<Point> _trajectoryPoints = new();
        private const int MaxTrajectoryPoints = 500;
        private const double CircleRadius = 75.0; // Rayon du cercle de référence
        private readonly Point _center = new(150, 150);
        
        private double _totalError = 0;
        private int _errorSamples = 0;
        
        public StickCalibrationVisualizer()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // Démarrer l'animation de pulsation
            var storyboard = (Storyboard)Resources["PulseAnimation"];
            storyboard.Begin();
        }

        /// <summary>
        /// Met à jour la position actuelle du stick
        /// </summary>
        public void UpdatePosition(float x, float y)
        {
            // Convertir les coordonnées du stick [-1, 1] vers Canvas [0, 300]
            double canvasX = _center.X + (x * CircleRadius);
            double canvasY = _center.Y - (y * CircleRadius); // Inverser Y (haut = positif dans le stick)

            // Mettre à jour la position actuelle
            Canvas.SetLeft(CurrentPosition, canvasX - 6);
            Canvas.SetTop(CurrentPosition, canvasY - 6);

            // Ajouter à la trajectoire
            var point = new Point(canvasX, canvasY);
            _trajectoryPoints.Add(point);

            // Limiter le nombre de points
            if (_trajectoryPoints.Count > MaxTrajectoryPoints)
            {
                _trajectoryPoints.RemoveAt(0);
            }

            // Mettre à jour la polyline
            TrajectoryLine.Points = new PointCollection(_trajectoryPoints);

            // Calculer l'erreur de circularité si le stick est en mouvement
            double magnitude = Math.Sqrt(x * x + y * y);
            if (magnitude > 0.3) // Seulement si on est loin du centre
            {
                // Distance par rapport au cercle parfait de rayon 1
                double error = Math.Abs(magnitude - 1.0);
                _totalError += error;
                _errorSamples++;
                
                // Mettre à jour l'affichage de l'erreur moyenne
                double avgError = (_totalError / _errorSamples) * 100;
                ErrorText.Text = $"Avg Error: {avgError:F1}%";
                
                // Changer la couleur selon l'erreur
                if (avgError < 10)
                    ErrorText.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 65));
                else if (avgError < 20)
                    ErrorText.Foreground = new SolidColorBrush(Color.FromRgb(255, 200, 0));
                else
                    ErrorText.Foreground = new SolidColorBrush(Color.FromRgb(255, 68, 68));
            }

            // Ajouter un point visuel avec fade out
            AddTrajectoryDot(canvasX, canvasY);
        }

        /// <summary>
        /// Ajoute un point sur la trajectoire avec effet de fade
        /// </summary>
        private void AddTrajectoryDot(double x, double y)
        {
            var dot = new Ellipse
            {
                Width = 4,
                Height = 4,
                Fill = new SolidColorBrush(Color.FromRgb(0, 221, 255)),
                Opacity = 0.8
            };

            Canvas.SetLeft(dot, x - 2);
            Canvas.SetTop(dot, y - 2);
            TrajectoryPoints.Children.Add(dot);

            // Animation de fade out
            var fadeOut = new DoubleAnimation
            {
                From = 0.8,
                To = 0,
                Duration = TimeSpan.FromSeconds(2)
            };

            fadeOut.Completed += (s, e) =>
            {
                TrajectoryPoints.Children.Remove(dot);
            };

            dot.BeginAnimation(OpacityProperty, fadeOut);
        }

        /// <summary>
        /// Met à jour les informations de rotation
        /// </summary>
        public void UpdateRotationInfo(int completedRotations, string instruction)
        {
            RotationText.Text = $"Tours: {completedRotations}/6";
            InstructionText.Text = instruction;

            // Mettre à jour l'indicateur de direction
            if (completedRotations < 3)
            {
                DirectionText.Text = "🔄"; // Sens horaire
                DirectionText.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 65));
            }
            else if (completedRotations < 6)
            {
                DirectionText.Text = "🔃"; // Sens anti-horaire
                DirectionText.Foreground = new SolidColorBrush(Color.FromRgb(255, 200, 0));
            }
            else
            {
                DirectionText.Text = "✅"; // Terminé
                DirectionText.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 65));
            }

            // Animer la progression
            if (completedRotations > 0 && completedRotations % 1 == 0)
            {
                AnimateRotationComplete();
            }
        }

        /// <summary>
        /// Animation lors de la complétion d'un tour
        /// </summary>
        private void AnimateRotationComplete()
        {
            var scaleTransform = new ScaleTransform(1, 1, _center.X, _center.Y);
            ActiveCircle.RenderTransform = scaleTransform;

            var scaleUp = new DoubleAnimation
            {
                From = 1.0,
                To = 1.1,
                Duration = TimeSpan.FromMilliseconds(200),
                AutoReverse = true
            };

            scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleUp);
            scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleUp);
        }

        /// <summary>
        /// Met à jour la deadzone visuelle
        /// </summary>
        public void UpdateDeadZone(float deadzone)
        {
            double radius = deadzone * CircleRadius * 2;
            DeadZoneCircle.Width = radius;
            DeadZoneCircle.Height = radius;
            Canvas.SetLeft(DeadZoneCircle, _center.X - radius / 2);
            Canvas.SetTop(DeadZoneCircle, _center.Y - radius / 2);
        }

        /// <summary>
        /// Réinitialise la visualisation
        /// </summary>
        public void Reset()
        {
            _trajectoryPoints.Clear();
            TrajectoryLine.Points.Clear();
            TrajectoryPoints.Children.Clear();
            _totalError = 0;
            _errorSamples = 0;
            ErrorText.Text = "Avg Error: 0.0%";
            RotationText.Text = "Tours: 0/6";
            DirectionText.Text = "🔄";
            InstructionText.Text = "Tournez le stick en cercle";
        }

        /// <summary>
        /// Affiche les résultats finaux
        /// </summary>
        public void ShowResults(double avgError, bool hasIssues)
        {
            if (hasIssues)
            {
                ErrorText.Foreground = new SolidColorBrush(Color.FromRgb(255, 68, 68));
                InstructionText.Text = "⚠️ Problèmes détectés";
            }
            else
            {
                ErrorText.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 65));
                InstructionText.Text = "✅ Stick OK !";
            }

            DirectionText.Text = "✅";
            DirectionText.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 65));
        }
    }
}
