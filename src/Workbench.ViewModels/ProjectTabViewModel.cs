using CommunityToolkit.Mvvm.ComponentModel;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;

namespace Workbench.ViewModels;

public partial class ProjectTabViewModel : ViewModelBase
{
    public ProjectInfo ProjectInfo { get; }
    public FileExplorerViewModel FileExplorer { get; }
    public EditorViewModel Editor { get; }
    public TerminalPanelViewModel TerminalPanel { get; }
    public SearchPanelViewModel SearchPanel { get; }
    public GitPanelViewModel GitPanel { get; }

    public ProjectTabViewModel(
        ProjectInfo projectInfo,
        IFileSystemService fileSystemService,
        IFileWatcherService fileWatcherService,
        IGitService gitService,
        ISearchService searchService,
        IDiagnosticsAggregator diagnosticsAggregator,
        Func<TerminalSessionViewModel>? terminalSessionFactory = null)
    {
        ProjectInfo = projectInfo;

        FileExplorer = new FileExplorerViewModel(fileSystemService, fileWatcherService);
        Editor = new EditorViewModel(fileSystemService, diagnosticsAggregator);
        TerminalPanel = new TerminalPanelViewModel();

        if (terminalSessionFactory != null)
        {
            TerminalPanel.CreateSessionRequested += () => terminalSessionFactory();
            TerminalPanel.CreateTab();
        }
        SearchPanel = new SearchPanelViewModel(searchService) { RootPath = projectInfo.RootPath };
        GitPanel = new GitPanelViewModel(gitService, fileWatcherService);

        // Wire file explorer file selection to editor
        FileExplorer.FileSelected += async (_, filePath) =>
        {
            await Editor.OpenFileAsync(filePath);
        };

        // Load the directory tree
        try
        {
            FileExplorer.LoadDirectory(projectInfo.RootPath,
                new[] { ".git", "node_modules", "bin", "obj", ".vs", "__pycache__", ".idea", ".vscode" });
        }
        catch
        {
            // Directory may be inaccessible; explorer will be empty
        }

        // Initialize git panel
        try
        {
            GitPanel.SetRepository(projectInfo.RootPath);

            // Refresh git status indicators in file explorer
            if (gitService.IsGitRepository(projectInfo.RootPath))
            {
                FileExplorer.RefreshGitStatus(gitService, projectInfo.RootPath);
            }
        }
        catch
        {
            // Git initialization is non-critical
        }
    }
}
