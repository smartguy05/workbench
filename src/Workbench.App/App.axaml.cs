using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Workbench.App.Views;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;
using Workbench.ViewModels;

namespace Workbench.App;

public class App : Application
{
    public static IServiceProvider? Services { get; private set; }

    private IThemeService? _themeService;
    private ResourceDictionary? _currentThemeResources;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        Services = ServiceConfiguration.Configure();

        // Set up theme service
        _themeService = Services.GetRequiredService<IThemeService>();
        _themeService.ThemeChanged += OnThemeChanged;

        // Load and apply saved theme
        var settings = Services.GetRequiredService<ISettingsService>();
        var savedThemeName = settings.CurrentSettings.Theme;
        _themeService.ApplyTheme(savedThemeName);
    }

    private void OnThemeChanged(object? sender, ThemeDefinition theme)
    {
        // Remove old theme resources
        if (_currentThemeResources != null && Resources.MergedDictionaries.Contains(_currentThemeResources))
        {
            Resources.MergedDictionaries.Remove(_currentThemeResources);
        }

        // Apply new theme resources
        _currentThemeResources = ThemeResourceGenerator.CreateResourceDictionary(theme);
        Resources.MergedDictionaries.Add(_currentThemeResources);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainVm = Services!.GetRequiredService<MainWindowViewModel>();
            desktop.MainWindow = new MainWindow
            {
                DataContext = mainVm
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
