using System;
using System.IO;
using Newtonsoft.Json;
using GamePadControllerPro.Models;
using GamePadControllerPro.Core;

namespace GamePadControllerPro.Services
{
    public class SettingsManager
    {
        private static readonly Lazy<SettingsManager> _instance = new(() => new SettingsManager());
        public static SettingsManager Instance => _instance.Value;

        private readonly string _settingsPath;
        public AppSettings CurrentSettings { get; private set; }

        private SettingsManager()
        {
            _settingsPath = AppConfiguration.Instance.GetSettingsFilePath();
            
            var directory = Path.GetDirectoryName(_settingsPath);
            if (directory != null)
            {
                Directory.CreateDirectory(directory);
            }
            
            CurrentSettings = new AppSettings();
            Logger.Instance.Info($"Settings file path: {_settingsPath}");
        }

        public void LoadSettings()
        {
            try
            {
                if (File.Exists(_settingsPath))
                {
                    var json = File.ReadAllText(_settingsPath);
                    CurrentSettings = JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
                    Logger.Instance.Info("Settings loaded successfully");
                }
                else
                {
                    Logger.Instance.Info("No settings file found, using defaults");
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.Error("Failed to load settings", ex);
                CurrentSettings = new AppSettings();
            }
        }

        public void SaveSettings()
        {
            try
            {
                var json = JsonConvert.SerializeObject(CurrentSettings, Formatting.Indented);
                File.WriteAllText(_settingsPath, json);
                Logger.Instance.Debug("Settings saved successfully");
            }
            catch (Exception ex)
            {
                Logger.Instance.Error("Failed to save settings", ex);
            }
        }

        public void UpdateSettings(AppSettings settings)
        {
            CurrentSettings = settings;
            SaveSettings();
        }
    }
}
