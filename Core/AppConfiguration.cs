using System;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace GamePadControllerPro.Core
{
    public class AppConfiguration
    {
        private static readonly Lazy<AppConfiguration> _instance = new(() => new AppConfiguration());
        public static AppConfiguration Instance => _instance.Value;

        private JObject? _config;
        private readonly string _configPath;

        private AppConfiguration()
        {
            // Get config path relative to executable
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _configPath = Path.Combine(baseDir, "..", "..", "config", "appsettings.json");
            _configPath = Path.GetFullPath(_configPath);
            
            LoadConfiguration();
        }

        private void LoadConfiguration()
        {
            try
            {
                if (File.Exists(_configPath))
                {
                    var json = File.ReadAllText(_configPath);
                    _config = JObject.Parse(json);
                }
                else
                {
                    // Create default config if missing
                    _config = CreateDefaultConfig();
                    SaveConfiguration();
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Failed to load configuration: {ex.Message}");
                _config = CreateDefaultConfig();
            }
        }

        private void SaveConfiguration()
        {
            try
            {
                var directory = Path.GetDirectoryName(_configPath);
                if (directory != null && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var json = _config?.ToString(Formatting.Indented);
                if (json != null)
                {
                    File.WriteAllText(_configPath, json);
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.Error($"Failed to save configuration: {ex.Message}");
            }
        }

        private JObject CreateDefaultConfig()
        {
            return new JObject
            {
                ["Application"] = new JObject
                {
                    ["Name"] = "GamePad Controller Pro",
                    ["Version"] = "1.0.0",
                    ["DefaultTheme"] = "CyberpunkBlue"
                },
                ["Gamepad"] = new JObject
                {
                    ["PollingRateHz"] = 60,
                    ["DefaultDeadZone"] = 0.15,
                    ["DefaultSensitivity"] = 1.0,
                    ["DefaultResponseCurve"] = 1.0,
                    ["DefaultSaturation"] = 1.0
                },
                ["Logging"] = new JObject
                {
                    ["Enabled"] = true,
                    ["LogLevel"] = "Information",
                    ["MaxLogFileSizeMB"] = 10,
                    ["MaxLogFiles"] = 5
                }
            };
        }

        // Generic getter with default value
        public T Get<T>(string path, T defaultValue)
        {
            try
            {
                var token = _config?.SelectToken(path);
                if (token != null)
                {
                    return token.ToObject<T>() ?? defaultValue;
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.Warning($"Failed to get config value '{path}': {ex.Message}");
            }
            return defaultValue;
        }

        // Specific getters for common types
        public string GetString(string path, string defaultValue = "") => Get(path, defaultValue);
        public int GetInt(string path, int defaultValue = 0) => Get(path, defaultValue);
        public float GetFloat(string path, float defaultValue = 0f) => Get(path, defaultValue);
        public bool GetBool(string path, bool defaultValue = false) => Get(path, defaultValue);

        // Application paths
        public string GetUserDataPath()
        {
            var path = GetString("Paths.UserDataFolder", "%APPDATA%\\GamePadControllerPro");
            return Environment.ExpandEnvironmentVariables(path);
        }

        public string GetLogsPath()
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var logsFolder = GetString("Paths.LogsFolder", "logs");
            var path = Path.Combine(baseDir, "..", "..", logsFolder);
            return Path.GetFullPath(path);
        }

        public string GetTempPath()
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var tempFolder = GetString("Paths.TempFolder", "temp");
            var path = Path.Combine(baseDir, "..", "..", tempFolder);
            return Path.GetFullPath(path);
        }

        public string GetSettingsFilePath()
        {
            var userDataPath = GetUserDataPath();
            var settingsFile = GetString("Paths.SettingsFile", "settings.json");
            return Path.Combine(userDataPath, settingsFile);
        }
    }
}
