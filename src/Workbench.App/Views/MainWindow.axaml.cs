using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Platform.Storage;
using Microsoft.Extensions.DependencyInjection;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;
using Workbench.ViewModels;

namespace Workbench.App.Views;

public partial class MainWindow : Window
{
    private IThemeService? _themeService;
    private MenuItem? _themesMenu;

    public MainWindow()
    {
        InitializeComponent();

        Opened += OnOpened;
        Closing += OnClosing;

        var menuOpenFolder = this.FindControl<MenuItem>("MenuOpenFolder");
        var menuExit = this.FindControl<MenuItem>("MenuExit");
        var addProjectButton = this.FindControl<Button>("AddProjectButton");
        _themesMenu = this.FindControl<MenuItem>("ThemesMenu");

        if (menuOpenFolder != null)
            menuOpenFolder.Click += async (_, _) => await OpenFolderAsync();
        if (addProjectButton != null)
            addProjectButton.Click += async (_, _) => await OpenFolderAsync();
        if (menuExit != null)
            menuExit.Click += (_, _) => Close();

        KeyDown += OnKeyDown;

        // Set up theme service and populate themes menu
        _themeService = App.Services?.GetService<IThemeService>();
        if (_themeService != null)
        {
            _themeService.ThemeChanged += OnThemeChanged;
            PopulateThemesMenu();
        }
    }

    private void PopulateThemesMenu()
    {
        if (_themesMenu == null || _themeService == null) return;

        _themesMenu.ItemsSource = null;
        var themes = _themeService.GetAvailableThemes();
        var menuItems = themes.Select(theme =>
        {
            var item = new MenuItem
            {
                Header = theme.Name + (theme.IsBuiltIn ? "" : " *"),
                Tag = theme.Name
            };
            item.Click += (_, _) => ApplyTheme(theme.Name);

            // Mark current theme
            if (_themeService.CurrentTheme.Name == theme.Name)
            {
                item.Icon = new TextBlock { Text = "\u2713" }; // Checkmark
            }

            return item;
        }).ToList();

        _themesMenu.ItemsSource = menuItems;
    }

    private void ApplyTheme(string themeName)
    {
        _themeService?.ApplyTheme(themeName);

        // Save theme preference
        var settingsService = App.Services?.GetService<ISettingsService>();
        if (settingsService != null)
        {
            settingsService.CurrentSettings.Theme = themeName;
            _ = settingsService.SaveAsync(settingsService.CurrentSettings);
        }
    }

    private void OnThemeChanged(object? sender, ThemeDefinition theme)
    {
        PopulateThemesMenu(); // Refresh checkmarks
    }

    private async void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.O && e.KeyModifiers == KeyModifiers.Control)
        {
            e.Handled = true;
            await OpenFolderAsync();
        }
    }

    private async System.Threading.Tasks.Task OpenFolderAsync()
    {
        var result = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Open Project Folder",
            AllowMultiple = false
        });

        if (result.Count > 0)
        {
            var folderPath = result[0].Path.LocalPath;
            if (DataContext is MainWindowViewModel vm)
            {
                try
                {
                    vm.OpenProject(folderPath);
                }
                catch (Exception ex)
                {
                    // Show error without crashing
                    var dialog = new Window
                    {
                        Title = "Error Opening Folder",
                        Width = 450,
                        Height = 150,
                        WindowStartupLocation = WindowStartupLocation.CenterOwner,
                        Content = new TextBlock
                        {
                            Text = $"Could not open folder:\n{ex.Message}",
                            Margin = new Thickness(16),
                            TextWrapping = Avalonia.Media.TextWrapping.Wrap
                        }
                    };
                    await dialog.ShowDialog(this);
                }
            }
        }
    }

    private void OnOpened(object? sender, EventArgs e)
    {
        var settingsService = App.Services?.GetService<ISettingsService>();
        if (settingsService != null)
        {
            var settings = settingsService.CurrentSettings;

            // Restore window size
            Width = settings.WindowWidth;
            Height = settings.WindowHeight;

            // Restore window position if valid
            if (!double.IsNaN(settings.WindowX) && !double.IsNaN(settings.WindowY))
            {
                Position = new PixelPoint((int)settings.WindowX, (int)settings.WindowY);
            }
        }

        // Restore session (open projects, panel visibility)
        if (DataContext is MainWindowViewModel vm)
        {
            try
            {
                vm.RestoreSession();
            }
            catch
            {
                // Don't crash on startup if session restore fails
            }
        }
    }

    private async void OnClosing(object? sender, WindowClosingEventArgs e)
    {
        var settingsService = App.Services?.GetService<ISettingsService>();
        if (settingsService != null)
        {
            var settings = settingsService.CurrentSettings;

            // Save window size and position
            settings.WindowWidth = Width;
            settings.WindowHeight = Height;
            settings.WindowX = Position.X;
            settings.WindowY = Position.Y;
        }

        // Save session (open projects, active index, panel visibility)
        if (DataContext is MainWindowViewModel vm)
        {
            await vm.SaveSessionAsync();
        }
    }
}
