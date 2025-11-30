using System;
using System.IO;
using System.Windows;

namespace GamePadControllerPro
{
    public partial class App : Application
    {
        private static string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug.log");

        private void Log(string message)
        {
            try
            {
                File.AppendAllText(logPath, $"[{DateTime.Now:HH:mm:ss.fff}] {message}\n");
            }
            catch { }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            Log("=== APP STARTUP BEGIN ===");
            
            try
            {
                Log("Calling base.OnStartup()...");
                base.OnStartup(e);
                Log("base.OnStartup() OK");
                
                Log("Loading settings...");
                Services.SettingsManager.Instance.LoadSettings();
                Log("Settings loaded OK");
                
                Log("=== APP STARTUP SUCCESS ===");
            }
            catch (Exception ex)
            {
                Log($"ERREUR STARTUP: {ex.GetType().Name}");
                Log($"Message: {ex.Message}");
                Log($"StackTrace: {ex.StackTrace}");
                
                MessageBox.Show($"Erreur startup:\n\n{ex.Message}\n\nVoir debug.log", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Log("=== APP EXIT BEGIN ===");
            try
            {
                Services.SettingsManager.Instance.SaveSettings();
                Services.GamepadService.Instance.Dispose();
            }
            catch (Exception ex)
            {
                Log($"ERREUR EXIT: {ex.Message}");
            }
            
            base.OnExit(e);
            Log("=== APP EXIT SUCCESS ===");
        }
    }
}
