using System;
using System.Windows;
using System.Windows.Media;
using GamePadControllerPro.Models;

namespace GamePadControllerPro.Services
{
    public class ThemeManager
    {
        private static readonly Lazy<ThemeManager> _instance = new(() => new ThemeManager());
        public static ThemeManager Instance => _instance.Value;

        private ThemeManager() { }

        public void ApplyTheme(AppTheme theme)
        {
            var app = Application.Current;
            if (app == null) return;

            var dictionaries = app.Resources.MergedDictionaries;
            dictionaries.Clear();

            var themeUri = theme switch
            {
                AppTheme.CyberpunkBlue => "Themes/CyberpunkBlue.xaml",
                AppTheme.NeonPurple => "Themes/NeonPurple.xaml",
                AppTheme.MatrixGreen => "Themes/MatrixGreen.xaml",
                AppTheme.DarkRed => "Themes/DarkRed.xaml",
                _ => "Themes/CyberpunkBlue.xaml"
            };

            var dictionary = new ResourceDictionary
            {
                Source = new Uri(themeUri, UriKind.Relative)
            };

            dictionaries.Add(dictionary);
        }
    }
}
