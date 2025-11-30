using System.Windows;
using GamePadControllerPro.Models;

namespace GamePadControllerPro.Controls
{
    public partial class GameProfileWindow : Window
    {
        private readonly GameEntry _game;

        public GameProfileWindow(GameEntry game)
        {
            InitializeComponent();
            _game = game;
            
            GameNameText.Text = $"⚙️ {game.Name}";
            LoadProfile();
        }

        private void LoadProfile()
        {
            var profile = _game.Profile;
            
            DisableControllerCheck.IsChecked = profile.DisableController;
            CustomSettingsCheck.IsChecked = profile.OverrideSettings;
            
            if (profile.OverrideSettings)
            {
                LeftDeadzoneSlider.Value = profile.CustomLeftStick.DeadZone;
                LeftSensitivitySlider.Value = profile.CustomLeftStick.Sensitivity;
                UpdateSliderValues();
            }
        }

        private void DisableControllerCheck_Changed(object sender, RoutedEventArgs e)
        {
            // Si on désactive la manette, on désactive aussi les settings custom
            if (DisableControllerCheck.IsChecked == true)
            {
                CustomSettingsCheck.IsChecked = false;
                CustomSettingsCheck.IsEnabled = false;
            }
            else
            {
                CustomSettingsCheck.IsEnabled = true;
            }
        }

        private void CustomSettingsCheck_Changed(object sender, RoutedEventArgs e)
        {
            CustomSettingsPanel.Visibility = CustomSettingsCheck.IsChecked == true 
                ? Visibility.Visible 
                : Visibility.Collapsed;
        }

        private void UpdateSliderValues()
        {
            LeftDeadzoneValue.Text = $"{LeftDeadzoneSlider.Value * 100:F0}%";
            LeftSensitivityValue.Text = $"{LeftSensitivitySlider.Value:F2}x";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var profile = _game.Profile;
            
            profile.DisableController = DisableControllerCheck.IsChecked == true;
            profile.OverrideSettings = CustomSettingsCheck.IsChecked == true;
            
            if (profile.OverrideSettings)
            {
                profile.CustomLeftStick.DeadZone = (float)LeftDeadzoneSlider.Value;
                profile.CustomLeftStick.Sensitivity = (float)LeftSensitivitySlider.Value;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
