using System;
using System.Collections.Generic;
using System.Linq;
using GamePadControllerPro.Models;

namespace GamePadControllerPro.Services
{
    /// <summary>
    /// Résultat du diagnostic de stick
    /// </summary>
    public class StickDiagnostic
    {
        public bool HasDrift { get; set; }
        public float DriftMagnitude { get; set; }
        public float DriftAngle { get; set; }
        public bool HasDeadZoneIssue { get; set; }
        public bool HasStickyAxis { get; set; }
        public string[] Issues { get; set; } = Array.Empty<string>();
        public JoystickSettings SuggestedSettings { get; set; } = new();
    }

    public class CalibrationService
    {
        private List<(float x, float y)> _samples = new();
        private const int RequiredSamples = 60; // 1 second at 60fps
        
        // Pour le diagnostic avancé avec rotation complète
        private readonly List<(float x, float y, DateTime time)> _diagnosticSamples = new();
        private DateTime _diagnosticStartTime;
        private const int MinDiagnosticSamples = 360; // ~6 secondes à 60fps pour 6 tours complets
        private int _completedRotations = 0;
        private float _lastAngle = 0f;
        private float _totalAngleChange = 0f;

        public bool IsCalibrating { get; private set; }
        public bool IsDiagnosing { get; private set; }
        public int Progress => IsCalibrating 
            ? Math.Min(100, (_samples.Count * 100) / RequiredSamples)
            : Math.Min(100, (_completedRotations * 100) / 6); // 6 tours requis
        
        public int CompletedRotations => _completedRotations;
        public string DiagnosticInstructions => _completedRotations < 3 
            ? $"🔄 Tour {_completedRotations + 1}/3 - Tournez dans le SENS HORAIRE ➡️"
            : _completedRotations < 6
                ? $"🔄 Tour {_completedRotations - 2}/3 - Tournez dans le SENS ANTI-HORAIRE ⬅️"
                : "✅ Tours terminés ! Analyse en cours...";

        public void StartCalibration()
        {
            IsCalibrating = true;
            _samples.Clear();
        }

        public void AddSample(float x, float y)
        {
            if (!IsCalibrating) return;
            
            _samples.Add((x, y));
        }

        public (float offsetX, float offsetY, float suggestedDeadzone)? CompleteCalibration()
        {
            if (!IsCalibrating || _samples.Count < RequiredSamples)
                return null;

            IsCalibrating = false;

            // Calculate average position (this is the "zero point" drift)
            float avgX = _samples.Average(s => s.x);
            float avgY = _samples.Average(s => s.y);

            // Calculate standard deviation to suggest deadzone
            float varianceX = (float)_samples.Average(s => Math.Pow(s.x - avgX, 2));
            float varianceY = (float)_samples.Average(s => Math.Pow(s.y - avgY, 2));
            float stdDev = (float)Math.Sqrt((varianceX + varianceY) / 2);

            // Suggest deadzone as 3 * standard deviation (covers 99.7% of noise)
            float suggestedDeadzone = Math.Min(0.5f, stdDev * 3 + 0.05f);

            _samples.Clear();
            return (avgX, avgY, suggestedDeadzone);
        }

        public void CancelCalibration()
        {
            IsCalibrating = false;
            _samples.Clear();
        }

        /// <summary>
        /// NOUVEAU: Démarre un diagnostic intelligent du stick
        /// Demande 6 tours complets (3 horaires + 3 anti-horaires)
        /// Détecte les défaillances et propose une configuration optimale
        /// </summary>
        public void StartDiagnostic()
        {
            IsDiagnosing = true;
            _diagnosticSamples.Clear();
            _diagnosticStartTime = DateTime.Now;
            _completedRotations = 0;
            _lastAngle = 0f;
            _totalAngleChange = 0f;
        }

        /// <summary>
        /// NOUVEAU: Ajoute un échantillon pour le diagnostic et détecte les rotations
        /// </summary>
        public void AddDiagnosticSample(float x, float y)
        {
            if (!IsDiagnosing) return;
            
            _diagnosticSamples.Add((x, y, DateTime.Now));
            
            // Calcul de l'angle actuel du stick
            float currentAngle = (float)Math.Atan2(y, x);
            
            if (_diagnosticSamples.Count > 1)
            {
                // Différence d'angle depuis le dernier échantillon
                float angleDiff = currentAngle - _lastAngle;
                
                // Normaliser la différence d'angle entre -PI et PI
                if (angleDiff > Math.PI) angleDiff -= 2 * (float)Math.PI;
                if (angleDiff < -Math.PI) angleDiff += 2 * (float)Math.PI;
                
                _totalAngleChange += angleDiff;
                
                // Détection d'un tour complet (360° = 2*PI radians)
                float absTotal = Math.Abs(_totalAngleChange);
                if (absTotal >= 2 * Math.PI)
                {
                    _completedRotations++;
                    _totalAngleChange = 0f; // Reset pour le prochain tour
                }
            }
            
            _lastAngle = currentAngle;
        }

        /// <summary>
        /// NOUVEAU: Complète le diagnostic et retourne les résultats
        /// Nécessite 6 tours complets pour une calibration précise
        /// </summary>
        public StickDiagnostic? CompleteDiagnostic()
        {
            if (!IsDiagnosing || _completedRotations < 6 || _diagnosticSamples.Count < MinDiagnosticSamples)
                return null;

            IsDiagnosing = false;

            var diagnostic = new StickDiagnostic();
            var issues = new List<string>();

            // Filtrer les échantillons au repos (magnitude < 0.3) et en mouvement (magnitude >= 0.3)
            var restSamples = _diagnosticSamples.Where(s => Math.Sqrt(s.x * s.x + s.y * s.y) < 0.3f).ToList();
            var movementSamples = _diagnosticSamples.Where(s => Math.Sqrt(s.x * s.x + s.y * s.y) >= 0.3f).ToList();

            // 1. Détection du drift (calculé uniquement sur les positions au repos)
            if (restSamples.Any())
            {
                var avgX = restSamples.Average(s => s.x);
                var avgY = restSamples.Average(s => s.y);
                var driftMagnitude = (float)Math.Sqrt(avgX * avgX + avgY * avgY);

                diagnostic.DriftMagnitude = driftMagnitude;
                diagnostic.DriftAngle = (float)(Math.Atan2(avgY, avgX) * 180.0 / Math.PI);

                if (driftMagnitude > 0.08f)
                {
                    diagnostic.HasDrift = true;
                    issues.Add($"⚠️ Drift détecté: {driftMagnitude * 100:F1}% à {diagnostic.DriftAngle:F0}° (stick ne revient pas à zéro)");
                    
                    // Suggestion: offset de calibration
                    diagnostic.SuggestedSettings.CalibrationOffsetX = -avgX; // Inverser pour corriger
                    diagnostic.SuggestedSettings.CalibrationOffsetY = -avgY;
                }

                // 2. Détection de la variance (stick "tremble" au repos)
                var varianceX = (float)restSamples.Average(s => Math.Pow(s.x - avgX, 2));
                var varianceY = (float)restSamples.Average(s => Math.Pow(s.y - avgY, 2));
                var noise = (float)Math.Sqrt((varianceX + varianceY) / 2);

                if (noise > 0.04f)
                {
                    diagnostic.HasDeadZoneIssue = true;
                    issues.Add($"⚠️ Bruit détecté: {noise * 100:F1}% (stick instable au repos)");
                    
                    // Suggestion: deadzone augmentée
                    var suggestedDeadzone = Math.Min(0.5f, noise * 4 + driftMagnitude + 0.02f);
                    diagnostic.SuggestedSettings.DeadZone = suggestedDeadzone;
                }
                else
                {
                    // Stick stable, deadzone minimale mais couvrant le drift
                    diagnostic.SuggestedSettings.DeadZone = Math.Max(0.05f, driftMagnitude + 0.02f);
                }
            }
            else
            {
                // Pas d'échantillons au repos - utiliser deadzone par défaut
                diagnostic.SuggestedSettings.DeadZone = 0.15f;
            }

            // 3. Détection d'axe collant et analyse de la plage complète
            if (movementSamples.Any())
            {
                var xRange = movementSamples.Max(s => s.x) - movementSamples.Min(s => s.x);
                var yRange = movementSamples.Max(s => s.y) - movementSamples.Min(s => s.y);
                var maxX = movementSamples.Max(s => Math.Abs(s.x));
                var maxY = movementSamples.Max(s => Math.Abs(s.y));

                // Vérifier si les tours complets ont bien couvert toute la plage
                if (maxX < 0.7f)
                {
                    issues.Add($"⚠️ Axe X n'atteint que {maxX * 100:F0}% - Stick défectueux ou tours incomplets");
                }
                if (maxY < 0.7f)
                {
                    issues.Add($"⚠️ Axe Y n'atteint que {maxY * 100:F0}% - Stick défectueux ou tours incomplets");
                }

                if (xRange < 0.5f && yRange > 1.2f)
                {
                    diagnostic.HasStickyAxis = true;
                    issues.Add("⚠️ Axe X semble bloqué (plage de mouvement très réduite)");
                }
                else if (yRange < 0.5f && xRange > 1.2f)
                {
                    diagnostic.HasStickyAxis = true;
                    issues.Add("⚠️ Axe Y semble bloqué (plage de mouvement très réduite)");
                }

                // 4. Analyse de la forme des tours (détection de zones mortes)
                AnalyzeCircularityAndDeadSpots(movementSamples, issues);
            }

            // 5. Analyse de la réactivité
            var movementSpeed = AnalyzeMovementSpeed();
            if (movementSpeed < 0.5f)
            {
                issues.Add("⚠️ Stick lent à réagir - Sensibilité augmentée recommandée");
                diagnostic.SuggestedSettings.Sensitivity = 1.3f;
            }
            else if (movementSpeed > 2.0f)
            {
                issues.Add("ℹ️ Stick très réactif - Sensibilité réduite recommandée");
                diagnostic.SuggestedSettings.Sensitivity = 0.8f;
            }
            else
            {
                diagnostic.SuggestedSettings.Sensitivity = 1.0f;
            }

            // 5. Configuration par défaut pour les autres paramètres
            diagnostic.SuggestedSettings.ResponseCurve = 1.0f;
            diagnostic.SuggestedSettings.Saturation = 1.0f;

            diagnostic.Issues = issues.ToArray();
            _diagnosticSamples.Clear();

            return diagnostic;
        }

        /// <summary>
        /// Analyse la forme circulaire des tours pour détecter des zones mortes ou irrégularités
        /// </summary>
        private void AnalyzeCircularityAndDeadSpots(List<(float x, float y, DateTime time)> samples, List<string> issues)
        {
            // Diviser le cercle en 8 secteurs (0°, 45°, 90°, 135°, 180°, 225°, 270°, 315°)
            var sectorCounts = new int[8];
            var sectorMaxMagnitudes = new float[8];

            foreach (var sample in samples)
            {
                float angle = (float)Math.Atan2(sample.y, sample.x);
                float magnitude = (float)Math.Sqrt(sample.x * sample.x + sample.y * sample.y);
                
                // Convertir angle de [-PI, PI] vers [0, 2*PI]
                if (angle < 0) angle += 2 * (float)Math.PI;
                
                // Déterminer le secteur (0-7)
                int sector = (int)(angle / (Math.PI / 4)) % 8;
                
                sectorCounts[sector]++;
                if (magnitude > sectorMaxMagnitudes[sector])
                {
                    sectorMaxMagnitudes[sector] = magnitude;
                }
            }

            // Vérifier si certains secteurs sont sous-représentés (zone morte potentielle)
            var avgCount = sectorCounts.Average();
            var sectorNames = new[] { "Droite", "Haut-Droite", "Haut", "Haut-Gauche", "Gauche", "Bas-Gauche", "Bas", "Bas-Droite" };
            
            for (int i = 0; i < 8; i++)
            {
                if (sectorCounts[i] < avgCount * 0.3f && avgCount > 10)
                {
                    issues.Add($"⚠️ Zone morte détectée en direction {sectorNames[i]}");
                }
                
                // Vérifier les magnitudes maximales par secteur
                if (sectorMaxMagnitudes[i] < 0.6f && sectorCounts[i] > 5)
                {
                    issues.Add($"⚠️ Plage réduite en direction {sectorNames[i]} ({sectorMaxMagnitudes[i] * 100:F0}%)");
                }
            }
        }

        private float AnalyzeMovementSpeed()
        {
            if (_diagnosticSamples.Count < 10)
                return 1.0f;

            var speeds = new List<float>();
            for (int i = 1; i < _diagnosticSamples.Count; i++)
            {
                var prev = _diagnosticSamples[i - 1];
                var curr = _diagnosticSamples[i];
                
                var dx = curr.x - prev.x;
                var dy = curr.y - prev.y;
                var distance = (float)Math.Sqrt(dx * dx + dy * dy);
                
                var dt = (curr.time - prev.time).TotalSeconds;
                if (dt > 0)
                {
                    speeds.Add(distance / (float)dt);
                }
            }

            return speeds.Any() ? speeds.Average() : 1.0f;
        }

        public void CancelDiagnostic()
        {
            IsDiagnosing = false;
            _diagnosticSamples.Clear();
        }
    }
}
