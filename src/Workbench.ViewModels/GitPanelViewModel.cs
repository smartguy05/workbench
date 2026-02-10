using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Workbench.Core.Events;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;

namespace Workbench.ViewModels;

public partial class GitPanelViewModel : ViewModelBase
{
    private readonly IGitService _gitService;
    private readonly IFileWatcherService _fileWatcherService;

    [ObservableProperty]
    private string _branchName = string.Empty;

    [ObservableProperty]
    private string _rootPath = string.Empty;

    [ObservableProperty]
    private bool _isGitRepository;

    public ObservableCollection<GitFileStatusViewModel> StagedChanges { get; } = new();
    public ObservableCollection<GitFileStatusViewModel> UnstagedChanges { get; } = new();

    public event EventHandler<string>? ViewDiffRequested;

    public GitPanelViewModel(IGitService gitService, IFileWatcherService fileWatcherService)
    {
        _gitService = gitService;
        _fileWatcherService = fileWatcherService;

        _fileWatcherService.FileChanged += OnFileChanged;
    }

    private void OnFileChanged(object? sender, FileChangedEventArgs e)
    {
        Refresh();
    }

    public void SetRepository(string rootPath)
    {
        RootPath = rootPath;
        IsGitRepository = _gitService.IsGitRepository(rootPath);
        if (IsGitRepository)
        {
            Refresh();
        }
    }

    [RelayCommand]
    public void Refresh()
    {
        if (!IsGitRepository || string.IsNullOrEmpty(RootPath)) return;

        BranchName = _gitService.GetCurrentBranch(RootPath) ?? "";

        StagedChanges.Clear();
        UnstagedChanges.Clear();

        var statuses = _gitService.GetStatus(RootPath);
        foreach (var status in statuses)
        {
            var vm = new GitFileStatusViewModel(status);
            if (status.IsStaged)
                StagedChanges.Add(vm);
            else
                UnstagedChanges.Add(vm);
        }
    }

    [RelayCommand]
    private void StageFile(GitFileStatusViewModel? file)
    {
        if (file == null || string.IsNullOrEmpty(RootPath)) return;

        _gitService.Stage(RootPath, file.RelativePath);
        Refresh();
    }

    [RelayCommand]
    private void UnstageFile(GitFileStatusViewModel? file)
    {
        if (file == null || string.IsNullOrEmpty(RootPath)) return;

        _gitService.Unstage(RootPath, file.RelativePath);
        Refresh();
    }

    [RelayCommand]
    private void DiscardChanges(GitFileStatusViewModel? file)
    {
        if (file == null || string.IsNullOrEmpty(RootPath)) return;

        _gitService.DiscardChanges(RootPath, file.RelativePath);
        Refresh();
    }

    public void ViewDiff(string filePath)
    {
        ViewDiffRequested?.Invoke(this, filePath);
    }
}
