using System;
using GamePadControllerPro.Models;

namespace GamePadControllerPro.Services
{
    /// <summary>
    /// Détecte le type exact de manette connectée via XInput
    /// </summary>
    public class ControllerDetectionService
    {
        private static readonly Lazy<ControllerDetectionService> _instance = new(() => new ControllerDetectionService());
        public static ControllerDetectionService Instance => _instance.Value;

        private ControllerInfo _currentController = new();
        
        public event EventHandler<ControllerInfo>? ControllerChanged;

        private ControllerDetectionService() { }

        /// <summary>
        /// Détecte le type de manette connectée
        /// Note: XInput ne donne pas accès au VendorID/ProductID, donc on fait une détection intelligente
        /// </summary>
        public ControllerInfo DetectController()
        {
            var state = GamepadService.Instance.GetCurrentState();
            
            if (!state.IsConnected)
            {
                _currentController = new ControllerInfo 
                { 
                    Type = ControllerType.Unknown,
                    DisplayName = "No Controller"
                };
                return _currentController;
            }

            // Détection basée sur les patterns de comportement
            // XInput convertit toutes les manettes en format Xbox, donc on détecte via:
            // 1. Présence de certains boutons
            // 2. Valeurs de triggers au repos
            // 3. Comportement des sticks

            var info = new ControllerInfo
            {
                Type = ControllerType.GenericXInput,
                DisplayName = "Xbox Controller",
                Manufacturer = "Microsoft",
                ButtonCount = 14,
                HasTouchpad = false,
                HasGyro = false,
                HasPaddles = false
            };

            // Pour l'instant, on détecte comme manette Xbox générique
            // TODO: Améliorer la détection avec des signatures spécifiques
            
            // Xbox Elite a des paddles (détectable si configuré)
            // PS4/PS5 via XInput se comportent comme Xbox mais peuvent avoir des patterns différents

            _currentController = info;
            ControllerChanged?.Invoke(this, info);
            
            return info;
        }

        public ControllerInfo CurrentController => _currentController;

        /// <summary>
        /// Force un type de manette pour la visualisation (pour tests)
        /// </summary>
        public void SetControllerType(ControllerType type)
        {
            _currentController = type switch
            {
                ControllerType.PS3_DualShock3 => new ControllerInfo 
                { 
                    Type = type, 
                    DisplayName = "DualShock 3", 
                    Manufacturer = "Sony",
                    ButtonCount = 17,
                    HasGyro = true
                },
                ControllerType.PS4_DualShock4 => new ControllerInfo 
                { 
                    Type = type, 
                    DisplayName = "DualShock 4", 
                    Manufacturer = "Sony",
                    ButtonCount = 17,
                    HasTouchpad = true,
                    HasGyro = true
                },
                ControllerType.PS5_DualSense => new ControllerInfo 
                { 
                    Type = type, 
                    DisplayName = "DualSense", 
                    Manufacturer = "Sony",
                    ButtonCount = 17,
                    HasTouchpad = true,
                    HasGyro = true
                },
                ControllerType.PS5_DualSenseEdge => new ControllerInfo 
                { 
                    Type = type, 
                    DisplayName = "DualSense Edge", 
                    Manufacturer = "Sony",
                    ButtonCount = 19,
                    HasTouchpad = true,
                    HasGyro = true,
                    HasPaddles = true
                },
                ControllerType.Xbox360 => new ControllerInfo 
                { 
                    Type = type, 
                    DisplayName = "Xbox 360", 
                    Manufacturer = "Microsoft",
                    ButtonCount = 14
                },
                ControllerType.XboxOne => new ControllerInfo 
                { 
                    Type = type, 
                    DisplayName = "Xbox One", 
                    Manufacturer = "Microsoft",
                    ButtonCount = 14
                },
                ControllerType.XboxSeriesX => new ControllerInfo 
                { 
                    Type = type, 
                    DisplayName = "Xbox Series X|S", 
                    Manufacturer = "Microsoft",
                    ButtonCount = 15 // +Share button
                },
                ControllerType.XboxElite => new ControllerInfo 
                { 
                    Type = type, 
                    DisplayName = "Xbox Elite", 
                    Manufacturer = "Microsoft",
                    ButtonCount = 18, // +4 paddles
                    HasPaddles = true
                },
                ControllerType.XboxElite2 => new ControllerInfo 
                { 
                    Type = type, 
                    DisplayName = "Xbox Elite Series 2", 
                    Manufacturer = "Microsoft",
                    ButtonCount = 18,
                    HasPaddles = true
                },
                ControllerType.XboxAdaptive => new ControllerInfo 
                { 
                    Type = type, 
                    DisplayName = "Xbox Adaptive", 
                    Manufacturer = "Microsoft",
                    ButtonCount = 20
                },
                _ => new ControllerInfo 
                { 
                    Type = ControllerType.GenericXInput, 
                    DisplayName = "Generic Controller", 
                    Manufacturer = "Unknown",
                    ButtonCount = 14
                }
            };

            ControllerChanged?.Invoke(this, _currentController);
        }
    }
}
