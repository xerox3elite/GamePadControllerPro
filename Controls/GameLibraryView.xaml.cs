using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GamePadControllerPro.Models;
using GamePadControllerPro.Services;
using Microsoft.Win32;

namespace GamePadControllerPro.Controls
{
    public partial class GameLibraryView : UserControl
    {
        private readonly GameLibraryService _libraryService;

        public GameLibraryView()
        {
            InitializeComponent();
            _libraryService = GameLibraryService.Instance;

            // S'abonner aux événements
            _libraryService.LibraryUpdated += OnLibraryUpdated;
            _libraryService.GameStarted += OnGameStarted;
            _libraryService.GameStopped += OnGameStopped;

            // Charger l'état initial
            LoadLibrary();
        }

        private void LoadLibrary()
        {
            var settings = _libraryService.GetSettings();
            RootFolderTextBox.Text = settings.RootFolder ?? "Non configuré";

            RefreshGamesList();
        }

        private void BrowseFolderButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "Sélectionnez le dossier où vous installez vos jeux",
                Multiselect = false
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _libraryService.SetRootFolder(dialog.FolderName);
                    RootFolderTextBox.Text = dialog.FolderName;
                    
                    MessageBox.Show(
                        "Scan du dossier en cours...\nCela peut prendre quelques secondes.",
                        "Scan en cours",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Erreur lors de la configuration du dossier:\n{ex.Message}",
                        "Erreur",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshButton.Content = "⏳ SCAN...";
            RefreshButton.IsEnabled = false;

            // Lancer le scan en arrière-plan
            System.Threading.Tasks.Task.Run(() =>
            {
                _libraryService.ScanLibrary();
                
                Dispatcher.Invoke(() =>
                {
                    RefreshButton.Content = "🔄 SCANNER";
                    RefreshButton.IsEnabled = true;
                });
            });
        }

        private void OnLibraryUpdated(object? sender, EventArgs e)
        {
            Dispatcher.Invoke(() => RefreshGamesList());
        }

        private void OnGameStarted(object? sender, GameEntry game)
        {
            Dispatcher.Invoke(() =>
            {
                UpdateGameCard(game);
                UpdateStatistics();
            });
        }

        private void OnGameStopped(object? sender, GameEntry game)
        {
            Dispatcher.Invoke(() =>
            {
                UpdateGameCard(game);
                UpdateStatistics();
            });
        }

        private void RefreshGamesList()
        {
            GamesListPanel.Children.Clear();
            
            var games = _libraryService.GetGames();
            
            if (!games.Any())
            {
                EmptyStateText.Visibility = Visibility.Visible;
            }
            else
            {
                EmptyStateText.Visibility = Visibility.Collapsed;
                
                foreach (var game in games.OrderBy(g => g.Name))
                {
                    var card = CreateGameCard(game);
                    GamesListPanel.Children.Add(card);
                }
            }

            UpdateStatistics();
        }

        private Border CreateGameCard(GameEntry game)
        {
            var card = new Border
            {
                Style = (Style)FindResource("GameCard"),
                Tag = game.Id
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Colonne gauche: Info du jeu
            var infoStack = new StackPanel();
            
            var namePanel = new StackPanel { Orientation = Orientation.Horizontal };
            var statusIndicator = new TextBlock
            {
                Name = $"Status_{game.Id}",
                Text = game.IsRunning ? "▶️ " : "⚪ ",
                FontSize = 14,
                Margin = new Thickness(0, 0, 8, 0)
            };
            namePanel.Children.Add(statusIndicator);
            
            var nameText = new TextBlock
            {
                Text = game.Name,
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00d9ff"))
            };
            namePanel.Children.Add(nameText);
            infoStack.Children.Add(namePanel);

            var pathText = new TextBlock
            {
                Text = game.ExecutablePath,
                FontSize = 10,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#888888")),
                Margin = new Thickness(22, 2, 0, 0),
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            infoStack.Children.Add(pathText);

            // Profil actif
            if (game.Profile.OverrideSettings || game.Profile.DisableController)
            {
                var profileText = new TextBlock
                {
                    Text = game.Profile.DisableController ? "🚫 Manette désactivée" : "⚙️ Profil personnalisé actif",
                    FontSize = 11,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00ff88")),
                    Margin = new Thickness(22, 4, 0, 0)
                };
                infoStack.Children.Add(profileText);
            }

            grid.Children.Add(infoStack);

            // Colonne droite: Bouton de configuration
            var configButton = new Button
            {
                Content = "⚙️ CONFIG",
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#252540")),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                Padding = new Thickness(12, 6, 12, 6),
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00d9ff")),
                BorderThickness = new Thickness(1),
                Tag = game
            };
            configButton.Click += ConfigButton_Click;
            Grid.SetColumn(configButton, 1);
            grid.Children.Add(configButton);

            card.Child = grid;
            return card;
        }

        private void UpdateGameCard(GameEntry game)
        {
            // Rechercher et mettre à jour la carte du jeu
            foreach (Border card in GamesListPanel.Children)
            {
                if (card.Tag?.ToString() == game.Id)
                {
                    // Recréer la carte
                    var newCard = CreateGameCard(game);
                    var index = GamesListPanel.Children.IndexOf(card);
                    GamesListPanel.Children.RemoveAt(index);
                    GamesListPanel.Children.Insert(index, newCard);
                    break;
                }
            }
        }

        private void ConfigButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var game = (GameEntry)button.Tag;

            // Ouvrir une fenêtre de configuration pour ce jeu
            var configWindow = new GameProfileWindow(game);
            configWindow.Owner = Window.GetWindow(this);
            if (configWindow.ShowDialog() == true)
            {
                // Rafraîchir la carte du jeu
                UpdateGameCard(game);
            }
        }

        private void UpdateStatistics()
        {
            var games = _libraryService.GetGames();
            TotalGamesText.Text = $"{games.Count} jeux détectés";
            
            var running = games.Count(g => g.IsRunning);
            RunningGamesText.Text = $"{running} en cours";
        }
    }
}
