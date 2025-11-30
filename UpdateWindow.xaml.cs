using System;
using System.Windows;
using GamePadControllerPro.Services;

namespace GamePadControllerPro
{
    public partial class UpdateWindow : Window
    {
        private readonly UpdateInfo _updateInfo;

        public UpdateWindow(UpdateInfo updateInfo)
        {
            InitializeComponent();
            _updateInfo = updateInfo;
            
            // Afficher les informations
            VersionText.Text = $"Version {UpdateService.Instance.GetCurrentVersion()} → {updateInfo.Version}";
            ReleaseDateText.Text = $"Publiée le: {updateInfo.ReleaseDate:dd MMMM yyyy}";
            ReleaseNotesText.Text = updateInfo.ReleaseNotes;
        }

        private async void InstallButton_Click(object sender, RoutedEventArgs e)
        {
            // Désactiver les boutons
            InstallButton.IsEnabled = false;
            LaterButton.IsEnabled = false;
            
            // Afficher la barre de progression
            ProgressPanel.Visibility = Visibility.Visible;
            ButtonPanel.Visibility = Visibility.Collapsed;
            
            // Progress handler
            var progress = new Progress<int>(percent =>
            {
                DownloadProgress.Value = percent;
                ProgressPercentText.Text = $"{percent}%";
                ProgressText.Text = percent < 100 
                    ? $"Téléchargement... {percent}%" 
                    : "Installation...";
            });
            
            // Télécharger et installer
            var success = await UpdateService.Instance.DownloadAndInstallUpdateAsync(_updateInfo, progress);
            
            if (!success)
            {
                // Réactiver les boutons en cas d'échec
                InstallButton.IsEnabled = true;
                LaterButton.IsEnabled = true;
                ProgressPanel.Visibility = Visibility.Collapsed;
                ButtonPanel.Visibility = Visibility.Visible;
            }
            // Si succès, l'application se fermera automatiquement
        }

        private void LaterButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
