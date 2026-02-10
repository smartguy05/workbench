using NSubstitute;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;
using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class ProjectTabViewModelTests
{
    private readonly IFileSystemService _fileSystemService;
    private readonly IFileWatcherService _fileWatcherService;
    private readonly IGitService _gitService;
    private readonly ISearchService _searchService;
    private readonly IDiagnosticsAggregator _diagnosticsAggregator;
    private readonly ProjectInfo _projectInfo;

    public ProjectTabViewModelTests()
    {
        _fileSystemService = Substitute.For<IFileSystemService>();
        _fileWatcherService = Substitute.For<IFileWatcherService>();
        _gitService = Substitute.For<IGitService>();
        _searchService = Substitute.For<ISearchService>();
        _diagnosticsAggregator = Substitute.For<IDiagnosticsAggregator>();
        _diagnosticsAggregator.GetDiagnosticsAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new List<DiagnosticEntry>());
        _projectInfo = new ProjectInfo { Name = "TestProject", RootPath = "/test/path" };

        // Setup default directory tree (legacy) and children (lazy loading)
        _fileSystemService.GetDirectoryTree(Arg.Any<string>(), Arg.Any<IEnumerable<string>>())
            .Returns(new FileNode { Name = "TestProject", FullPath = "/test/path", IsDirectory = true });
        _fileSystemService.GetDirectoryChildren(Arg.Any<string>(), Arg.Any<IEnumerable<string>>())
            .Returns(new List<FileNode>());
    }

    [Fact]
    public void Constructor_SetsProjectInfo()
    {
        var vm = CreateViewModel();

        Assert.Equal(_projectInfo, vm.ProjectInfo);
    }

    [Fact]
    public void Constructor_CreatesAllChildViewModels()
    {
        var vm = CreateViewModel();

        Assert.NotNull(vm.FileExplorer);
        Assert.NotNull(vm.Editor);
        Assert.NotNull(vm.TerminalPanel);
        Assert.NotNull(vm.SearchPanel);
        Assert.NotNull(vm.GitPanel);
    }

    [Fact]
    public void Constructor_SetsSearchPanelRootPath()
    {
        var vm = CreateViewModel();

        Assert.Equal("/test/path", vm.SearchPanel.RootPath);
    }

    [Fact]
    public void Constructor_LoadsDirectoryTree()
    {
        var vm = CreateViewModel();

        _fileSystemService.Received(1).GetDirectoryChildren(
            "/test/path",
            Arg.Any<IEnumerable<string>>());
    }

    [Fact]
    public void Constructor_InitializesGitPanel()
    {
        _gitService.IsGitRepository("/test/path").Returns(true);

        var vm = CreateViewModel();

        _gitService.Received().IsGitRepository("/test/path");
    }

    [Fact]
    public void Constructor_SkipsGitStatusWhenNotGitRepo()
    {
        _gitService.IsGitRepository("/test/path").Returns(false);

        var vm = CreateViewModel();

        _gitService.DidNotReceive().GetStatus(Arg.Any<string>());
    }

    [Fact]
    public void Constructor_WiresTerminalSessionFactory()
    {
        var terminalService = Substitute.For<ITerminalService>();
        var claudeDetector = Substitute.For<IClaudeCodeDetector>();
        Func<TerminalSessionViewModel> factory = () =>
        {
            var session = new TerminalSessionViewModel(terminalService, claudeDetector);
            return session;
        };

        var vm = CreateViewModel(factory);
        vm.TerminalPanel.CreateTab();

        // Initial auto-created tab + manually created tab
        Assert.Equal(2, vm.TerminalPanel.Tabs.Count);
    }

    [Fact]
    public void Constructor_WithFactory_AutoCreatesInitialTerminalTab()
    {
        var terminalService = Substitute.For<ITerminalService>();
        var claudeDetector = Substitute.For<IClaudeCodeDetector>();
        Func<TerminalSessionViewModel> factory = () =>
            new TerminalSessionViewModel(terminalService, claudeDetector);

        var vm = CreateViewModel(factory);

        Assert.Single(vm.TerminalPanel.Tabs);
        Assert.NotNull(vm.TerminalPanel.ActiveTab);
    }

    [Fact]
    public void Constructor_WithNullFactory_TerminalCreateTabDoesNothing()
    {
        var vm = CreateViewModel(terminalSessionFactory: null);
        vm.TerminalPanel.CreateTab();

        Assert.Empty(vm.TerminalPanel.Tabs);
    }

    private ProjectTabViewModel CreateViewModel(Func<TerminalSessionViewModel>? terminalSessionFactory = null)
    {
        return new ProjectTabViewModel(
            _projectInfo,
            _fileSystemService,
            _fileWatcherService,
            _gitService,
            _searchService,
            _diagnosticsAggregator,
            terminalSessionFactory);
    }
}
