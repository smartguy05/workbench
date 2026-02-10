using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;

namespace Workbench.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IFileSystemService _fileSystemService;
    private readonly IFileWatcherService _fileWatcherService;
    private readonly IGitService _gitService;
    private readonly ISearchService _searchService;
    private readonly ISettingsService _settingsService;
    private readonly IDiagnosticsAggregator _diagnosticsAggregator;
    private readonly IShellDetector _shellDetector;
    private readonly Func<ITerminalService> _terminalServiceFactory;
    private readonly Func<IClaudeCodeDetector> _claudeCodeDetectorFactory;

    [ObservableProperty]
    private ProjectTabViewModel? _activeProject;

    [ObservableProperty]
    private bool _isFileExplorerVisible = true;

    [ObservableProperty]
    private bool _isTerminalPanelVisible = true;

    [ObservableProperty]
    private bool _isGitPanelVisible;

    public ObservableCollection<ProjectTabViewModel> Projects { get; } = new();
    public StatusBarViewModel StatusBar { get; }

    public MainWindowViewModel(
        IFileSystemService fileSystemService,
        IFileWatcherService fileWatcherService,
        IGitService gitService,
        ISearchService searchService,
        ISettingsService settingsService,
        IDiagnosticsAggregator diagnosticsAggregator,
        IShellDetector shellDetector,
        Func<ITerminalService> terminalServiceFactory,
        Func<IClaudeCodeDetector> claudeCodeDetectorFactory)
    {
        _fileSystemService = fileSystemService;
        _fileWatcherService = fileWatcherService;
        _gitService = gitService;
        _searchService = searchService;
        _settingsService = settingsService;
        _diagnosticsAggregator = diagnosticsAggregator;
        _shellDetector = shellDetector;
        _terminalServiceFactory = terminalServiceFactory;
        _claudeCodeDetectorFactory = claudeCodeDetectorFactory;
        StatusBar = new StatusBarViewModel();
    }

    [RelayCommand]
    public void OpenProject(string folderPath)
    {
        if (string.IsNullOrWhiteSpace(folderPath)) return;

        var existing = Projects.FirstOrDefault(p =>
            string.Equals(p.ProjectInfo.RootPath, folderPath, StringComparison.OrdinalIgnoreCase));

        if (existing != null)
        {
            ActiveProject = existing;
            return;
        }

        var info = new ProjectInfo
        {
            Name = new DirectoryInfo(folderPath).Name,
            RootPath = folderPath
        };

        TerminalSessionViewModel CreateTerminalSession()
        {
            var terminalService = _terminalServiceFactory();
            var claudeDetector = _claudeCodeDetectorFactory();
            var session = new TerminalSessionViewModel(terminalService, claudeDetector);
            var shellPath = _shellDetector.GetDefaultShell();
            session.DeferStart(info.RootPath, shellPath);
            return session;
        }

        var tab = new ProjectTabViewModel(info, _fileSystemService, _fileWatcherService, _gitService, _searchService, _diagnosticsAggregator, CreateTerminalSession);
        Projects.Add(tab);
        ActiveProject = tab;

        // Update status bar branch
        var branch = _gitService.GetCurrentBranch(folderPath);
        if (branch != null)
        {
            StatusBar.BranchName = branch;
        }
    }

    [RelayCommand]
    public void CloseProject(ProjectTabViewModel project)
    {
        var index = Projects.IndexOf(project);
        Projects.Remove(project);

        if (ActiveProject == project)
        {
            ActiveProject = Projects.Count > 0
                ? Projects[Math.Min(index, Projects.Count - 1)]
                : null;
        }
    }

    [RelayCommand]
    public void SwitchProject(ProjectTabViewModel project)
    {
        ActiveProject = project;
    }

    [RelayCommand]
    public void ToggleFileExplorer() => IsFileExplorerVisible = !IsFileExplorerVisible;

    [RelayCommand]
    public void ToggleTerminalPanel() => IsTerminalPanelVisible = !IsTerminalPanelVisible;

    [RelayCommand]
    public void ToggleGitPanel() => IsGitPanelVisible = !IsGitPanelVisible;

    public void RestoreSession()
    {
        var settings = _settingsService.CurrentSettings;

        if (settings.OpenProjectPaths.Count == 0)
            return;

        // Restore panel visibility from settings
        IsFileExplorerVisible = settings.IsFileExplorerVisible;
        IsTerminalPanelVisible = settings.IsTerminalPanelVisible;
        IsGitPanelVisible = settings.IsGitPanelVisible;

        // Open each saved project, skipping paths that no longer exist
        foreach (var path in settings.OpenProjectPaths)
        {
            if (_fileSystemService.DirectoryExists(path))
            {
                OpenProject(path);
            }
        }

        // Restore active project index
        if (Projects.Count > 0)
        {
            var index = Math.Clamp(settings.ActiveProjectIndex, 0, Projects.Count - 1);
            ActiveProject = Projects[index];
        }
    }

    public async Task SaveSessionAsync()
    {
        var settings = _settingsService.CurrentSettings;

        // Save open project paths
        settings.OpenProjectPaths = Projects
            .Select(p => p.ProjectInfo.RootPath)
            .ToList();

        // Save active project index
        settings.ActiveProjectIndex = ActiveProject != null
            ? Projects.IndexOf(ActiveProject)
            : 0;

        // Save panel visibility
        settings.IsFileExplorerVisible = IsFileExplorerVisible;
        settings.IsTerminalPanelVisible = IsTerminalPanelVisible;
        settings.IsGitPanelVisible = IsGitPanelVisible;

        await _settingsService.SaveAsync(settings);
    }

    partial void OnActiveProjectChanged(ProjectTabViewModel? value)
    {
        if (value != null)
        {
            var branch = _gitService.GetCurrentBranch(value.ProjectInfo.RootPath);
            StatusBar.BranchName = branch ?? "";
        }
        else
        {
            StatusBar.BranchName = "";
        }
    }
}
