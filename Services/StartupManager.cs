using Microsoft.Win32;
using System;
using System.IO;
using System.Reflection;

namespace GamePadControllerPro.Services
{
    public class StartupManager
    {
        private const string AppName = "GamePadControllerPro";
        private const string RegistryKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

        public static bool IsStartupEnabled()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryKey, false);
                return key?.GetValue(AppName) != null;
            }
            catch
            {
                return false;
            }
        }

        public static void SetStartup(bool enable)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryKey, true);
                if (key == null) return;

                if (enable)
                {
                    var exePath = Assembly.GetExecutingAssembly().Location.Replace(".dll", ".exe");
                    key.SetValue(AppName, $"\"{exePath}\"");
                }
                else
                {
                    key.DeleteValue(AppName, false);
                }
            }
            catch
            {
                // Handle error silently
            }
        }
    }
}
