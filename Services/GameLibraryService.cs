using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GamePadControllerPro.Models;
using GamePadControllerPro.Core;

namespace GamePadControllerPro.Services
{
    /// <summary>
    /// Service de gestion de la bibliothèque de jeux
    /// Détecte automatiquement les jeux, surveille leur exécution, et applique les profils
    /// </summary>
    public class GameLibraryService : IDisposable
    {
        private static readonly Lazy<GameLibraryService> _instance = new(() => new GameLibraryService());
        public static GameLibraryService Instance => _instance.Value;

        private GameLibrarySettings _settings = new();
        private Timer? _scanTimer;
        private Timer? _processMonitorTimer;
        private readonly object _lockObject = new();
        private string? _currentActiveGameId;

        public event EventHandler<GameEntry>? GameDetected;
        public event EventHandler<GameEntry>? GameStarted;
        public event EventHandler<GameEntry>? GameStopped;
        public event EventHandler? LibraryUpdated;

        private GameLibraryService()
        {
            LoadSettings();
        }

        /// <summary>
        /// Démarre le service de scan automatique
        /// </summary>
        public void Start()
        {
            if (string.IsNullOrEmpty(_settings.RootFolder) || !Directory.Exists(_settings.RootFolder))
            {
                Logger.Instance.Warning("Game library root folder not configured or doesn't exist");
                return;
            }

            // Scan initial
            Task.Run(() => ScanLibrary());

            // Démarre le timer de scan périodique
            if (_settings.AutoScanEnabled)
            {
                var intervalMs = _settings.ScanIntervalMinutes * 60 * 1000;
                _scanTimer = new Timer(_ => ScanLibrary(), null, intervalMs, intervalMs);
                Logger.Instance.Info($"Game library auto-scan started (every {_settings.ScanIntervalMinutes} minutes)");
            }

            // Démarre le monitoring des processus
            if (_settings.MonitorRunningGames)
            {
                _processMonitorTimer = new Timer(_ => MonitorRunningGames(), null, 1000, 2000);
                Logger.Instance.Info("Game process monitoring started");
            }
        }

        /// <summary>
        /// Configure le dossier racine de la bibliothèque
        /// </summary>
        public void SetRootFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"Folder not found: {folderPath}");
            }

            _settings.RootFolder = folderPath;
            SaveSettings();
            
            Logger.Instance.Info($"Game library root folder set to: {folderPath}");
            
            // Rescan immédiatement
            Task.Run(() => ScanLibrary());
        }

        /// <summary>
        /// Scanne le dossier racine pour détecter les jeux
        /// </summary>
        public void ScanLibrary()
        {
            if (string.IsNullOrEmpty(_settings.RootFolder))
                return;

            lock (_lockObject)
            {
                Logger.Instance.Info("Starting game library scan...");
                var sw = Stopwatch.StartNew();

                try
                {
                    var newGames = new List<GameEntry>();
                    var existingGames = _settings.Games.ToDictionary(g => g.Id);

                    // Scan récursif des exécutables
                    ScanDirectory(_settings.RootFolder, newGames, existingGames);

                    // Mise à jour de la liste
                    _settings.Games = newGames;
                    SaveSettings();

                    sw.Stop();
                    Logger.Instance.Info($"Game library scan completed in {sw.ElapsedMilliseconds}ms - Found {newGames.Count} games");

                    LibraryUpdated?.Invoke(this, EventArgs.Empty);
                }
                catch (Exception ex)
                {
                    Logger.Instance.Error($"Error scanning game library: {ex.Message}");
                }
            }
        }

        private void ScanDirectory(string directory, List<GameEntry> games, Dictionary<string, GameEntry> existingGames)
        {
            try
            {
                // Vérifier si le dossier est exclu
                var dirName = Path.GetFileName(directory);
                if (_settings.ExcludedFolders.Any(ex => dirName.Contains(ex, StringComparison.OrdinalIgnoreCase)))
                {
                    return;
                }

                // Chercher les exécutables dans ce dossier
                foreach (var ext in _settings.ExecutableExtensions)
                {
                    var files = Directory.GetFiles(directory, $"*{ext}", SearchOption.TopDirectoryOnly);
                    
                    foreach (var file in files)
                    {
                        var fileName = Path.GetFileNameWithoutExtension(file);
                        
                        // Ignorer certains exécutables système
                        if (IsSystemExecutable(fileName))
                            continue;

                        var gameId = GenerateGameId(file);
                        
                        // Récupérer le jeu existant ou créer un nouveau
                        if (existingGames.TryGetValue(gameId, out var existingGame))
                        {
                            // Mettre à jour la date de détection
                            existingGame.LastDetected = DateTime.Now;
                            existingGame.ExecutablePath = file;
                            games.Add(existingGame);
                        }
                        else
                        {
                            // Nouveau jeu détecté
                            var newGame = new GameEntry
                            {
                                Id = gameId,
                                Name = GetGameName(file),
                                ExecutablePath = file,
                                FolderPath = directory,
                                FirstDetected = DateTime.Now,
                                LastDetected = DateTime.Now
                            };

                            games.Add(newGame);
                            Logger.Instance.Info($"New game detected: {newGame.Name} ({file})");
                            GameDetected?.Invoke(this, newGame);
                        }
                    }
                }

                // Scanner les sous-dossiers
                var subDirs = Directory.GetDirectories(directory);
                foreach (var subDir in subDirs)
                {
                    ScanDirectory(subDir, games, existingGames);
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Ignorer les dossiers sans permission
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Error scanning directory {directory}: {ex.Message}");
            }
        }

        private bool IsSystemExecutable(string fileName)
        {
            var systemNames = new[]
            {
                "unins", "setup", "install", "update", "launcher", "crash", "report",
                "config", "settings", "benchmark", "test", "dx", "redist", "vcredist",
                "unity", "unreal", "steamapi"
            };

            return systemNames.Any(s => fileName.Contains(s, StringComparison.OrdinalIgnoreCase));
        }

        private string GenerateGameId(string executablePath)
        {
            // Utilise le hash du chemin complet pour garantir l'unicité
            var fileName = Path.GetFileNameWithoutExtension(executablePath).ToLowerInvariant();
            var folderName = Path.GetFileName(Path.GetDirectoryName(executablePath) ?? "").ToLowerInvariant();
            return $"{folderName}_{fileName}";
        }

        private string GetGameName(string executablePath)
        {
            try
            {
                // Tenter d'obtenir le nom depuis les propriétés du fichier
                var versionInfo = FileVersionInfo.GetVersionInfo(executablePath);
                if (!string.IsNullOrEmpty(versionInfo.ProductName))
                    return versionInfo.ProductName;
                
                if (!string.IsNullOrEmpty(versionInfo.FileDescription))
                    return versionInfo.FileDescription;
            }
            catch { }

            // Fallback: utiliser le nom du fichier
            var fileName = Path.GetFileNameWithoutExtension(executablePath);
            
            // Nettoyer le nom (remplacer _ et - par espaces, mettre en title case)
            fileName = fileName.Replace('_', ' ').Replace('-', ' ');
            return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(fileName.ToLower());
        }

        /// <summary>
        /// Surveille les processus en cours pour détecter les jeux lancés
        /// </summary>
        private void MonitorRunningGames()
        {
            try
            {
                var runningProcesses = Process.GetProcesses()
                    .Where(p => !string.IsNullOrEmpty(p.MainWindowTitle))
                    .ToList();

                foreach (var game in _settings.Games)
                {
                    var exeName = Path.GetFileNameWithoutExtension(game.ExecutablePath);
                    var isRunning = runningProcesses.Any(p => 
                        p.ProcessName.Equals(exeName, StringComparison.OrdinalIgnoreCase));

                    if (isRunning && !game.IsRunning)
                    {
                        // Jeu vient de démarrer
                        game.IsRunning = true;
                        Logger.Instance.Info($"Game started: {game.Name}");
                        GameStarted?.Invoke(this, game);

                        // Appliquer le profil si activé
                        if (_settings.AutoApplyProfiles)
                        {
                            ApplyGameProfile(game);
                        }
                    }
                    else if (!isRunning && game.IsRunning)
                    {
                        // Jeu vient de se fermer
                        game.IsRunning = false;
                        Logger.Instance.Info($"Game stopped: {game.Name}");
                        GameStopped?.Invoke(this, game);

                        // Restaurer les paramètres globaux
                        if (_currentActiveGameId == game.Id)
                        {
                            RestoreGlobalSettings();
                            _currentActiveGameId = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Error monitoring game processes: {ex.Message}");
            }
        }

        /// <summary>
        /// Applique le profil de configuration pour un jeu
        /// </summary>
        private void ApplyGameProfile(GameEntry game)
        {
            var profile = game.Profile;
            
            if (profile.DisableController)
            {
                Logger.Instance.Info($"Disabling controller for {game.Name}");
                GamepadService.Instance.SetEnabled(false);
            }
            else if (profile.OverrideSettings)
            {
                Logger.Instance.Info($"Applying custom profile for {game.Name}");
                
                var settings = SettingsManager.Instance.CurrentSettings;
                
                // Sauvegarder les paramètres actuels si ce n'est pas déjà fait
                if (_currentActiveGameId == null)
                {
                    _savedGlobalSettings = new AppSettings
                    {
                        LeftJoystick = CloneJoystickSettings(settings.LeftJoystick),
                        RightJoystick = CloneJoystickSettings(settings.RightJoystick),
                        GamepadEnabled = settings.GamepadEnabled
                    };
                }

                // Appliquer les paramètres du jeu
                settings.LeftJoystick = CloneJoystickSettings(profile.CustomLeftStick);
                settings.RightJoystick = CloneJoystickSettings(profile.CustomRightStick);
                
                // Ne pas sauvegarder dans le fichier settings.json
                // (on veut juste appliquer temporairement)
            }

            _currentActiveGameId = game.Id;
        }

        private AppSettings? _savedGlobalSettings;

        private void RestoreGlobalSettings()
        {
            if (_savedGlobalSettings != null)
            {
                Logger.Instance.Info("Restoring global settings");
                var settings = SettingsManager.Instance.CurrentSettings;
                settings.LeftJoystick = CloneJoystickSettings(_savedGlobalSettings.LeftJoystick);
                settings.RightJoystick = CloneJoystickSettings(_savedGlobalSettings.RightJoystick);
                settings.GamepadEnabled = _savedGlobalSettings.GamepadEnabled;
                GamepadService.Instance.SetEnabled(settings.GamepadEnabled);
                _savedGlobalSettings = null;
            }
        }

        private JoystickSettings CloneJoystickSettings(JoystickSettings source)
        {
            return new JoystickSettings
            {
                DeadZone = source.DeadZone,
                Sensitivity = source.Sensitivity,
                ResponseCurve = source.ResponseCurve,
                Saturation = source.Saturation,
                InvertX = source.InvertX,
                InvertY = source.InvertY,
                CalibrationOffsetX = source.CalibrationOffsetX,
                CalibrationOffsetY = source.CalibrationOffsetY,
                EnableAntiDeadzone = source.EnableAntiDeadzone,
                AntiDeadzone = source.AntiDeadzone
            };
        }

        public GameLibrarySettings GetSettings() => _settings;
        public List<GameEntry> GetGames() => _settings.Games;

        private void LoadSettings()
        {
            // TODO: Charger depuis un fichier JSON séparé
            // Pour l'instant, on utilise les valeurs par défaut
        }

        private void SaveSettings()
        {
            // TODO: Sauvegarder dans un fichier JSON
        }

        public void Dispose()
        {
            _scanTimer?.Dispose();
            _processMonitorTimer?.Dispose();
        }
    }
}
