using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace GamePadControllerPro.Models
{
    /// <summary>
    /// Représente un profil de configuration pour un jeu spécifique
    /// </summary>
    public class GameProfile : INotifyPropertyChanged
    {
        private bool _overrideSettings;
        private JoystickSettings? _customLeftStick;
        private JoystickSettings? _customRightStick;
        private bool _disableController;

        public string GameId { get; set; } = string.Empty;
        
        /// <summary>
        /// Si true, utilise les paramètres custom au lieu des paramètres globaux
        /// </summary>
        public bool OverrideSettings
        {
            get => _overrideSettings;
            set
            {
                _overrideSettings = value;
                OnPropertyChanged(nameof(OverrideSettings));
            }
        }

        /// <summary>
        /// Configuration personnalisée du stick gauche pour ce jeu
        /// </summary>
        public JoystickSettings CustomLeftStick
        {
            get => _customLeftStick ??= new JoystickSettings();
            set => _customLeftStick = value;
        }

        /// <summary>
        /// Configuration personnalisée du stick droit pour ce jeu
        /// </summary>
        public JoystickSettings CustomRightStick
        {
            get => _customRightStick ??= new JoystickSettings();
            set => _customRightStick = value;
        }

        /// <summary>
        /// Désactive complètement la manette pour ce jeu
        /// Utile pour des jeux comme BF6 qui ont des conflits clavier/souris + manette
        /// </summary>
        public bool DisableController
        {
            get => _disableController;
            set
            {
                _disableController = value;
                OnPropertyChanged(nameof(DisableController));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// Représente un jeu détecté dans la bibliothèque
    /// </summary>
    public class GameEntry : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private string _executablePath = string.Empty;
        private DateTime _lastDetected;
        private bool _isRunning;
        private GameProfile? _profile;

        /// <summary>
        /// Identifiant unique du jeu (basé sur le nom de l'exe)
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Nom du jeu (détecté depuis le nom du fichier ou propriétés)
        /// </summary>
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        /// <summary>
        /// Chemin complet vers l'exécutable
        /// </summary>
        public string ExecutablePath
        {
            get => _executablePath;
            set
            {
                _executablePath = value;
                OnPropertyChanged(nameof(ExecutablePath));
            }
        }

        /// <summary>
        /// Chemin du dossier contenant le jeu
        /// </summary>
        public string FolderPath { get; set; } = string.Empty;

        /// <summary>
        /// Date de la dernière détection (mise à jour à chaque scan)
        /// </summary>
        public DateTime LastDetected
        {
            get => _lastDetected;
            set
            {
                _lastDetected = value;
                OnPropertyChanged(nameof(LastDetected));
            }
        }

        /// <summary>
        /// Date de première détection
        /// </summary>
        public DateTime FirstDetected { get; set; } = DateTime.Now;

        /// <summary>
        /// Indique si le jeu est actuellement en cours d'exécution
        /// </summary>
        public bool IsRunning
        {
            get => _isRunning;
            set
            {
                _isRunning = value;
                OnPropertyChanged(nameof(IsRunning));
                OnPropertyChanged(nameof(StatusColor));
            }
        }

        /// <summary>
        /// Profil de configuration pour ce jeu
        /// </summary>
        public GameProfile Profile
        {
            get => _profile ??= new GameProfile { GameId = Id };
            set => _profile = value;
        }

        /// <summary>
        /// Couleur de statut pour l'UI (binding)
        /// </summary>
        public string StatusColor => IsRunning ? "#00ff88" : "#888888";

        /// <summary>
        /// Icône du jeu (chemin vers l'icône extraite)
        /// </summary>
        public string? IconPath { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// Configuration de la bibliothèque de jeux
    /// </summary>
    public class GameLibrarySettings
    {
        /// <summary>
        /// Dossier racine où scanner les jeux (ex: A:\Games)
        /// </summary>
        public string RootFolder { get; set; } = string.Empty;

        /// <summary>
        /// Active le scan automatique en arrière-plan
        /// </summary>
        public bool AutoScanEnabled { get; set; } = true;

        /// <summary>
        /// Intervalle de scan en minutes
        /// </summary>
        public int ScanIntervalMinutes { get; set; } = 5;

        /// <summary>
        /// Active la détection des processus en cours
        /// </summary>
        public bool MonitorRunningGames { get; set; } = true;

        /// <summary>
        /// Active l'application automatique du profil quand un jeu démarre
        /// </summary>
        public bool AutoApplyProfiles { get; set; } = true;

        /// <summary>
        /// Liste des jeux détectés
        /// </summary>
        public List<GameEntry> Games { get; set; } = new();

        /// <summary>
        /// Dossiers à exclure du scan
        /// </summary>
        public List<string> ExcludedFolders { get; set; } = new()
        {
            "Redist",
            "CommonRedist",
            "_CommonRedist",
            "DirectX",
            "vcredist",
            "__Installer",
            "Extras"
        };

        /// <summary>
        /// Extensions d'exécutables à rechercher
        /// </summary>
        public List<string> ExecutableExtensions { get; set; } = new()
        {
            ".exe"
        };
    }
}
