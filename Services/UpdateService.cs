using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace GamePadControllerPro.Services
{
    public class UpdateInfo
    {
        public string Version { get; set; } = string.Empty;
        public string DownloadUrl { get; set; } = string.Empty;
        public string ReleaseNotes { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public bool IsRequired { get; set; }
    }

    public class UpdateService
    {
        private static UpdateService? _instance;
        public static UpdateService Instance => _instance ??= new UpdateService();

        private const string UpdateCheckUrl = "https://api.github.com/repos/xerox3elite/GamePadControllerPro/releases/latest";
        private const string CurrentVersion = "2.1.0";
        private readonly HttpClient _httpClient;

        private UpdateService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "GamePadControllerPro");
        }

        /// <summary>
        /// Vérifie si une mise à jour est disponible
        /// </summary>
        public async Task<UpdateInfo?> CheckForUpdatesAsync()
        {
            try
            {
                var response = await _httpClient.GetStringAsync(UpdateCheckUrl);
                var json = JsonDocument.Parse(response);
                var root = json.RootElement;

                var latestVersion = root.GetProperty("tag_name").GetString()?.TrimStart('v') ?? CurrentVersion;
                var downloadUrl = root.GetProperty("assets")[0].GetProperty("browser_download_url").GetString() ?? "";
                var releaseNotes = root.GetProperty("body").GetString() ?? "";
                var publishedAt = root.GetProperty("published_at").GetDateTime();

                // Comparer les versions
                if (IsNewerVersion(latestVersion, CurrentVersion))
                {
                    return new UpdateInfo
                    {
                        Version = latestVersion,
                        DownloadUrl = downloadUrl,
                        ReleaseNotes = releaseNotes,
                        ReleaseDate = publishedAt,
                        IsRequired = false
                    };
                }

                return null; // Pas de mise à jour disponible
            }
            catch (Exception ex)
            {
                // Log l'erreur mais ne crash pas l'application
                Debug.WriteLine($"Update check failed: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Télécharge et installe la mise à jour
        /// </summary>
        public async Task<bool> DownloadAndInstallUpdateAsync(UpdateInfo updateInfo, IProgress<int>? progress = null)
        {
            try
            {
                var tempPath = Path.Combine(Path.GetTempPath(), "GamePadControllerPro_Update.exe");

                // Télécharger le fichier
                using (var response = await _httpClient.GetAsync(updateInfo.DownloadUrl, HttpCompletionOption.ResponseHeadersRead))
                {
                    response.EnsureSuccessStatusCode();

                    var totalBytes = response.Content.Headers.ContentLength ?? 0;
                    var downloadedBytes = 0L;

                    using (var contentStream = await response.Content.ReadAsStreamAsync())
                    using (var fileStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
                    {
                        var buffer = new byte[8192];
                        int bytesRead;

                        while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                        {
                            await fileStream.WriteAsync(buffer, 0, bytesRead);
                            downloadedBytes += bytesRead;

                            if (totalBytes > 0)
                            {
                                var percentComplete = (int)((downloadedBytes * 100) / totalBytes);
                                progress?.Report(percentComplete);
                            }
                        }
                    }
                }

                // Créer un script batch pour remplacer l'exe après fermeture
                var batchPath = Path.Combine(Path.GetTempPath(), "update_gamepad.bat");
                var currentExe = Process.GetCurrentProcess().MainModule?.FileName ?? "";
                var batchContent = $@"
@echo off
timeout /t 2 /nobreak > nul
move /y ""{tempPath}"" ""{currentExe}""
start """" ""{currentExe}""
del ""%~f0""
";
                File.WriteAllText(batchPath, batchContent);

                // Lancer le script et fermer l'application
                Process.Start(new ProcessStartInfo
                {
                    FileName = batchPath,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                });

                Application.Current.Shutdown();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Update installation failed: {ex.Message}");
                MessageBox.Show(
                    $"Échec de l'installation de la mise à jour:\n{ex.Message}\n\nVeuillez télécharger manuellement depuis GitHub.",
                    "Erreur de mise à jour",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return false;
            }
        }

        /// <summary>
        /// Compare deux versions (format: X.Y.Z)
        /// </summary>
        private bool IsNewerVersion(string latest, string current)
        {
            try
            {
                var latestParts = latest.Split('.');
                var currentParts = current.Split('.');

                for (int i = 0; i < Math.Min(latestParts.Length, currentParts.Length); i++)
                {
                    if (int.TryParse(latestParts[i], out int latestNum) &&
                        int.TryParse(currentParts[i], out int currentNum))
                    {
                        if (latestNum > currentNum) { return true; }
                        if (latestNum < currentNum) { return false; }
                    }
                }

                return latestParts.Length > currentParts.Length;
            }
            catch
            {
                return false;
            }
        }

        public string GetCurrentVersion() => CurrentVersion;
    }
}
