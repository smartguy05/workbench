using NSubstitute;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;
using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class MainWindowViewModelTests
{
    private readonly IFileSystemService _fs;
    private readonly IFileWatcherService _watcher;
    private readonly IGitService _git;
    private readonly ISearchService _search;
    private readonly ISettingsService _settings;
    private readonly IDiagnosticsAggregator _diagnostics;
    private readonly IShellDetector _shellDetector;
    private readonly MainWindowViewModel _vm;

    public MainWindowViewModelTests()
    {
        _fs = Substitute.For<IFileSystemService>();
        _watcher = Substitute.For<IFileWatcherService>();
        _git = Substitute.For<IGitService>();
        _search = Substitute.For<ISearchService>();
        _settings = Substitute.For<ISettingsService>();
        _settings.CurrentSettings.Returns(new AppSettings());
        _diagnostics = Substitute.For<IDiagnosticsAggregator>();
        _diagnostics.GetDiagnosticsAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new List<DiagnosticEntry>());
        _shellDetector = Substitute.For<IShellDetector>();
        _shellDetector.GetDefaultShell().Returns("cmd.exe");

        // FileExplorer needs a tree to load (legacy + lazy loading)
        _fs.GetDirectoryTree(Arg.Any<string>(), Arg.Any<IEnumerable<string>>())
            .Returns(new FileNode { Name = "root", IsDirectory = true });
        _fs.GetDirectoryChildren(Arg.Any<string>(), Arg.Any<IEnumerable<string>>())
            .Returns(new List<FileNode>());

        _vm = new MainWindowViewModel(_fs, _watcher, _git, _search, _settings, _diagnostics,
            _shellDetector,
            () => Substitute.For<ITerminalService>(),
            () => Substitute.For<IClaudeCodeDetector>());
    }

    [Fact]
    public void OpenProject_AddsProjectTab()
    {
        _vm.OpenProject("/path/project");

        Assert.Single(_vm.Projects);
        Assert.NotNull(_vm.ActiveProject);
        Assert.Equal("project", _vm.ActiveProject!.ProjectInfo.Name);
    }

    [Fact]
    public void OpenProject_SamePathTwice_ReusesTab()
    {
        _vm.OpenProject("/path/project");
        _vm.OpenProject("/path/project");

        Assert.Single(_vm.Projects);
    }

    [Fact]
    public void OpenProject_MultipleProjects()
    {
        _vm.OpenProject("/path/p1");
        _vm.OpenProject("/path/p2");

        Assert.Equal(2, _vm.Projects.Count);
        Assert.Equal("p2", _vm.ActiveProject!.ProjectInfo.Name);
    }

    [Fact]
    public void CloseProject_RemovesTab()
    {
        _vm.OpenProject("/path/project");
        var project = _vm.Projects[0];

        _vm.CloseProject(project);

        Assert.Empty(_vm.Projects);
        Assert.Null(_vm.ActiveProject);
    }

    [Fact]
    public void CloseProject_SetsAdjacentActive()
    {
        _vm.OpenProject("/path/p1");
        _vm.OpenProject("/path/p2");
        _vm.OpenProject("/path/p3");

        _vm.ActiveProject = _vm.Projects[1]; // p2
        _vm.CloseProject(_vm.Projects[1]);

        Assert.NotNull(_vm.ActiveProject);
        Assert.Equal(2, _vm.Projects.Count);
    }

    [Fact]
    public void ToggleFileExplorer_FlipsVisibility()
    {
        Assert.True(_vm.IsFileExplorerVisible);

        _vm.ToggleFileExplorer();
        Assert.False(_vm.IsFileExplorerVisible);

        _vm.ToggleFileExplorer();
        Assert.True(_vm.IsFileExplorerVisible);
    }

    [Fact]
    public void ToggleTerminalPanel_FlipsVisibility()
    {
        Assert.True(_vm.IsTerminalPanelVisible);

        _vm.ToggleTerminalPanel();
        Assert.False(_vm.IsTerminalPanelVisible);
    }

    [Fact]
    public void ToggleGitPanel_FlipsVisibility()
    {
        Assert.False(_vm.IsGitPanelVisible);

        _vm.ToggleGitPanel();
        Assert.True(_vm.IsGitPanelVisible);
    }

    [Fact]
    public void ToggleFileExplorerCommand_CanExecute_AndTogglesState()
    {
        Assert.True(_vm.ToggleFileExplorerCommand.CanExecute(null));
        Assert.True(_vm.IsFileExplorerVisible);

        _vm.ToggleFileExplorerCommand.Execute(null);

        Assert.False(_vm.IsFileExplorerVisible);
    }

    [Fact]
    public void ToggleTerminalPanelCommand_CanExecute_AndTogglesState()
    {
        Assert.True(_vm.ToggleTerminalPanelCommand.CanExecute(null));
        Assert.True(_vm.IsTerminalPanelVisible);

        _vm.ToggleTerminalPanelCommand.Execute(null);

        Assert.False(_vm.IsTerminalPanelVisible);
    }

    [Fact]
    public void ToggleGitPanelCommand_CanExecute_AndTogglesState()
    {
        Assert.True(_vm.ToggleGitPanelCommand.CanExecute(null));
        Assert.False(_vm.IsGitPanelVisible);

        _vm.ToggleGitPanelCommand.Execute(null);

        Assert.True(_vm.IsGitPanelVisible);
    }

    [Fact]
    public void OpenProject_UpdatesStatusBarBranch()
    {
        _git.GetCurrentBranch("/path/project").Returns("main");

        _vm.OpenProject("/path/project");

        Assert.Equal("main", _vm.StatusBar.BranchName);
    }

    [Fact]
    public void ActiveProjectChanged_UpdatesBranch()
    {
        _git.GetCurrentBranch("/path/p1").Returns("main");
        _git.GetCurrentBranch("/path/p2").Returns("feature");

        _vm.OpenProject("/path/p1");
        _vm.OpenProject("/path/p2");

        Assert.Equal("feature", _vm.StatusBar.BranchName);

        _vm.ActiveProject = _vm.Projects[0];
        Assert.Equal("main", _vm.StatusBar.BranchName);
    }

    [Fact]
    public void SwitchProject_SetsActiveProject()
    {
        _vm.OpenProject("/path/p1");
        _vm.OpenProject("/path/p2");
        Assert.Equal("p2", _vm.ActiveProject!.ProjectInfo.Name);

        _vm.SwitchProject(_vm.Projects[0]);

        Assert.Equal("p1", _vm.ActiveProject!.ProjectInfo.Name);
    }

    // --- Guard clause tests ---

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public void OpenProject_EmptyOrNullPath_DoesNothing(string? path)
    {
        _vm.OpenProject(path!);

        Assert.Empty(_vm.Projects);
        Assert.Null(_vm.ActiveProject);
    }

    // --- Session Restore Tests ---

    [Fact]
    public void RestoreSession_OpensProjectsFromSettings()
    {
        var settings = new AppSettings
        {
            OpenProjectPaths = new List<string> { "/path/p1", "/path/p2" },
            ActiveProjectIndex = 0
        };
        _settings.CurrentSettings.Returns(settings);
        _fs.DirectoryExists("/path/p1").Returns(true);
        _fs.DirectoryExists("/path/p2").Returns(true);

        _vm.RestoreSession();

        Assert.Equal(2, _vm.Projects.Count);
        Assert.Equal("p1", _vm.Projects[0].ProjectInfo.Name);
        Assert.Equal("p2", _vm.Projects[1].ProjectInfo.Name);
    }

    [Fact]
    public void RestoreSession_SetsActiveProjectFromSettings()
    {
        var settings = new AppSettings
        {
            OpenProjectPaths = new List<string> { "/path/p1", "/path/p2", "/path/p3" },
            ActiveProjectIndex = 2
        };
        _settings.CurrentSettings.Returns(settings);
        _fs.DirectoryExists(Arg.Any<string>()).Returns(true);

        _vm.RestoreSession();

        Assert.Equal(3, _vm.Projects.Count);
        Assert.NotNull(_vm.ActiveProject);
        Assert.Equal("p3", _vm.ActiveProject!.ProjectInfo.Name);
    }

    [Fact]
    public void RestoreSession_WithEmptyProjects_DoesNothing()
    {
        var settings = new AppSettings
        {
            OpenProjectPaths = new List<string>(),
            ActiveProjectIndex = 0
        };
        _settings.CurrentSettings.Returns(settings);

        _vm.RestoreSession();

        Assert.Empty(_vm.Projects);
        Assert.Null(_vm.ActiveProject);
    }

    [Fact]
    public void RestoreSession_WithInvalidPath_SkipsIt()
    {
        var settings = new AppSettings
        {
            OpenProjectPaths = new List<string> { "/path/valid", "/path/invalid", "/path/also-valid" },
            ActiveProjectIndex = 0
        };
        _settings.CurrentSettings.Returns(settings);
        _fs.DirectoryExists("/path/valid").Returns(true);
        _fs.DirectoryExists("/path/invalid").Returns(false);
        _fs.DirectoryExists("/path/also-valid").Returns(true);

        _vm.RestoreSession();

        Assert.Equal(2, _vm.Projects.Count);
        Assert.Equal("valid", _vm.Projects[0].ProjectInfo.Name);
        Assert.Equal("also-valid", _vm.Projects[1].ProjectInfo.Name);
    }

    // --- Session Save Tests ---

    [Fact]
    public async Task SaveSession_SavesOpenProjectPaths()
    {
        _vm.OpenProject("/path/p1");
        _vm.OpenProject("/path/p2");

        await _vm.SaveSessionAsync();

        await _settings.Received(1).SaveAsync(Arg.Is<AppSettings>(s =>
            s.OpenProjectPaths.Count == 2 &&
            s.OpenProjectPaths[0] == "/path/p1" &&
            s.OpenProjectPaths[1] == "/path/p2"));
    }

    [Fact]
    public async Task SaveSession_SavesActiveProjectIndex()
    {
        _vm.OpenProject("/path/p1");
        _vm.OpenProject("/path/p2");
        _vm.OpenProject("/path/p3");
        _vm.ActiveProject = _vm.Projects[1]; // p2

        await _vm.SaveSessionAsync();

        await _settings.Received(1).SaveAsync(Arg.Is<AppSettings>(s =>
            s.ActiveProjectIndex == 1));
    }

    [Fact]
    public async Task SaveSession_SavesPanelVisibility()
    {
        _vm.IsFileExplorerVisible = false;
        _vm.IsTerminalPanelVisible = false;
        _vm.IsGitPanelVisible = true;

        await _vm.SaveSessionAsync();

        await _settings.Received(1).SaveAsync(Arg.Is<AppSettings>(s =>
            s.IsFileExplorerVisible == false &&
            s.IsTerminalPanelVisible == false &&
            s.IsGitPanelVisible == true));
    }
}
