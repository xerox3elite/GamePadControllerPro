using System;
using System.IO;
using System.Text;

namespace GamePadControllerPro.Core
{
    public enum LogLevel
    {
        Trace,
        Debug,
        Information,
        Warning,
        Error,
        Critical
    }

    public class Logger
    {
        private static readonly Lazy<Logger> _instance = new(() => new Logger());
        public static Logger Instance => _instance.Value;

        private readonly object _lock = new();
        private string? _currentLogFile;
        private LogLevel _minLogLevel = LogLevel.Information;
        private bool _enabled = true;

        private Logger()
        {
            Initialize();
        }

        private void Initialize()
        {
            try
            {
                var config = AppConfiguration.Instance;
                _enabled = config.GetBool("Logging.Enabled", true);
                
                var logLevelStr = config.GetString("Logging.LogLevel", "Information");
                Enum.TryParse(logLevelStr, out _minLogLevel);

                if (_enabled)
                {
                    var logsPath = config.GetLogsPath();
                    Directory.CreateDirectory(logsPath);

                    var today = DateTime.Now.ToString("yyyy-MM-dd");
                    _currentLogFile = Path.Combine(logsPath, $"GamePadController_{today}.log");

                    CleanupOldLogs(logsPath);
                }
            }
            catch
            {
                // If logging setup fails, disable it
                _enabled = false;
            }
        }

        private void CleanupOldLogs(string logsPath)
        {
            try
            {
                var maxFiles = AppConfiguration.Instance.GetInt("Logging.MaxLogFiles", 5);
                var logFiles = Directory.GetFiles(logsPath, "GamePadController_*.log");
                
                if (logFiles.Length > maxFiles)
                {
                    Array.Sort(logFiles);
                    for (int i = 0; i < logFiles.Length - maxFiles; i++)
                    {
                        File.Delete(logFiles[i]);
                    }
                }
            }
            catch
            {
                // Ignore cleanup errors
            }
        }

        private void Log(LogLevel level, string message, Exception? exception = null)
        {
            if (!_enabled || level < _minLogLevel || _currentLogFile == null)
                return;

            lock (_lock)
            {
                try
                {
                    var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    var levelStr = level.ToString().ToUpper().PadRight(11);
                    
                    var sb = new StringBuilder();
                    sb.AppendLine($"[{timestamp}] [{levelStr}] {message}");
                    
                    if (exception != null)
                    {
                        sb.AppendLine($"Exception: {exception.GetType().Name}");
                        sb.AppendLine($"Message: {exception.Message}");
                        sb.AppendLine($"StackTrace: {exception.StackTrace}");
                    }

                    File.AppendAllText(_currentLogFile, sb.ToString());

                    // Check file size and rotate if needed
                    CheckAndRotateLog();
                }
                catch
                {
                    // Don't throw exceptions from logger
                }
            }
        }

        private void CheckAndRotateLog()
        {
            try
            {
                if (_currentLogFile == null || !File.Exists(_currentLogFile))
                    return;

                var maxSizeMB = AppConfiguration.Instance.GetInt("Logging.MaxLogFileSizeMB", 10);
                var fileInfo = new FileInfo(_currentLogFile);
                
                if (fileInfo.Length > maxSizeMB * 1024 * 1024)
                {
                    // Rotate log file
                    var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HHmmss");
                    var newName = _currentLogFile.Replace(".log", $"_{timestamp}.log");
                    File.Move(_currentLogFile, newName);
                    
                    // Clean up old logs after rotation
                    var logsPath = Path.GetDirectoryName(_currentLogFile);
                    if (logsPath != null)
                    {
                        CleanupOldLogs(logsPath);
                    }
                }
            }
            catch
            {
                // Ignore rotation errors
            }
        }

        public void Trace(string message) => Log(LogLevel.Trace, message);
        public void Debug(string message) => Log(LogLevel.Debug, message);
        public void Info(string message) => Log(LogLevel.Information, message);
        public void Warning(string message) => Log(LogLevel.Warning, message);
        public void Error(string message, Exception? ex = null) => Log(LogLevel.Error, message, ex);
        public void Critical(string message, Exception? ex = null) => Log(LogLevel.Critical, message, ex);
    }
}
