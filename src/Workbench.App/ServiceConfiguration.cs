using Microsoft.Extensions.DependencyInjection;
using Workbench.Core.Interfaces;
using Workbench.Services;
using Workbench.Terminal;
using Workbench.ViewModels;

namespace Workbench.App;

public static class ServiceConfiguration
{
    public static IServiceProvider Configure()
    {
        var services = new ServiceCollection();

        // Core services
        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<IFileSystemService, FileSystemService>();
        services.AddSingleton<IGitService, GitService>();
        services.AddSingleton<ISearchService, SearchService>();
        services.AddSingleton<IShellDetector, ShellDetector>();
        services.AddSingleton<IThemeService, ThemeService>();

        // Terminal service (transient - each terminal gets its own instance)
        services.AddTransient<ITerminalService, PtyTerminalService>();
        services.AddTransient<IClaudeCodeDetector, ClaudeCodeDetector>();
        services.AddTransient<IFileWatcherService, FileWatcherService>();

        // Factory delegates for terminal session creation
        services.AddSingleton<Func<ITerminalService>>(sp => () => sp.GetRequiredService<ITerminalService>());
        services.AddSingleton<Func<IClaudeCodeDetector>>(sp => () => sp.GetRequiredService<IClaudeCodeDetector>());

        // Diagnostics providers (transient - each is a lightweight analyzer)
        services.AddTransient<IDiagnosticsProvider, JsonDiagnosticsProvider>();
        services.AddTransient<IDiagnosticsProvider, XmlDiagnosticsProvider>();
        services.AddTransient<IDiagnosticsProvider, TodoDiagnosticsProvider>();
        services.AddSingleton<IDiagnosticsAggregator, DiagnosticsAggregator>();

        // ViewModels
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<StatusBarViewModel>();

        return services.BuildServiceProvider();
    }
}
