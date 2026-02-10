using NSubstitute;
using Workbench.Core.Enums;
using Workbench.Core.Events;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;
using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class GitPanelViewModelTests
{
    private readonly IGitService _gitService;
    private readonly IFileWatcherService _fileWatcherService;
    private readonly GitPanelViewModel _vm;

    public GitPanelViewModelTests()
    {
        _gitService = Substitute.For<IGitService>();
        _fileWatcherService = Substitute.For<IFileWatcherService>();
        _vm = new GitPanelViewModel(_gitService, _fileWatcherService);
    }

    [Fact]
    public void SetRepository_DetectsGitRepo()
    {
        _gitService.IsGitRepository("/repo").Returns(true);
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>());

        _vm.SetRepository("/repo");

        Assert.True(_vm.IsGitRepository);
        Assert.Equal("main", _vm.BranchName);
    }

    [Fact]
    public void SetRepository_NonGitRepo()
    {
        _gitService.IsGitRepository("/notgit").Returns(false);

        _vm.SetRepository("/notgit");

        Assert.False(_vm.IsGitRepository);
    }

    [Fact]
    public void Refresh_PopulatesStagedAndUnstaged()
    {
        _gitService.IsGitRepository("/repo").Returns(true);
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/repo/staged.cs", RelativePath = "staged.cs", Status = GitFileStatusKind.Added, IsStaged = true },
            new() { FilePath = "/repo/modified.cs", RelativePath = "modified.cs", Status = GitFileStatusKind.Modified, IsStaged = false },
            new() { FilePath = "/repo/new.cs", RelativePath = "new.cs", Status = GitFileStatusKind.Untracked, IsStaged = false },
        });

        _vm.SetRepository("/repo");

        Assert.Single(_vm.StagedChanges);
        Assert.Equal(2, _vm.UnstagedChanges.Count);
    }

    [Fact]
    public void Refresh_ClearsPreviousResults()
    {
        _gitService.IsGitRepository("/repo").Returns(true);
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/repo/a.cs", RelativePath = "a.cs", Status = GitFileStatusKind.Modified, IsStaged = false }
        });

        _vm.SetRepository("/repo");
        Assert.Single(_vm.UnstagedChanges);

        // Second refresh with empty status
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>());
        _vm.Refresh();

        Assert.Empty(_vm.UnstagedChanges);
    }

    [Fact]
    public void ViewDiff_RaisesEvent()
    {
        string? requested = null;
        _vm.ViewDiffRequested += (_, path) => requested = path;

        _vm.ViewDiff("/repo/file.cs");

        Assert.Equal("/repo/file.cs", requested);
    }

    // ---- Auto-refresh on file changes ----

    [Fact]
    public void FileChanged_InGitRepo_RefreshesStatus()
    {
        _gitService.IsGitRepository("/repo").Returns(true);
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>());

        _vm.SetRepository("/repo");

        // Clear call counts from initial SetRepository
        _gitService.ClearReceivedCalls();

        // Now setup a new status to verify refresh happens
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/repo/changed.cs", RelativePath = "changed.cs", Status = GitFileStatusKind.Modified, IsStaged = false }
        });

        // Simulate file change event
        _fileWatcherService.FileChanged += Raise.EventWith(
            _fileWatcherService,
            new FileChangedEventArgs("/repo/changed.cs", FileChangeKind.Modified));

        // Verify refresh was called (status was re-fetched)
        _gitService.Received(1).GetStatus("/repo");
        Assert.Single(_vm.UnstagedChanges);
    }

    [Fact]
    public void FileChanged_InGitDir_RefreshesStatus()
    {
        _gitService.IsGitRepository("/repo").Returns(true);
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>());

        _vm.SetRepository("/repo");
        _gitService.ClearReceivedCalls();

        _gitService.GetCurrentBranch("/repo").Returns("develop");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>());

        // Simulate file change in .git directory (e.g., branch switch)
        _fileWatcherService.FileChanged += Raise.EventWith(
            _fileWatcherService,
            new FileChangedEventArgs("/repo/.git/HEAD", FileChangeKind.Modified));

        _gitService.Received(1).GetStatus("/repo");
        Assert.Equal("develop", _vm.BranchName);
    }

    [Fact]
    public void FileChanged_WhenNotGitRepo_DoesNotRefresh()
    {
        _gitService.IsGitRepository("/notgit").Returns(false);

        _vm.SetRepository("/notgit");
        _gitService.ClearReceivedCalls();

        // Simulate file change
        _fileWatcherService.FileChanged += Raise.EventWith(
            _fileWatcherService,
            new FileChangedEventArgs("/notgit/file.cs", FileChangeKind.Modified));

        // Refresh should NOT be called since it's not a git repo
        _gitService.DidNotReceive().GetStatus(Arg.Any<string>());
    }

    // ---- Stage/Unstage/Discard commands ----

    [Fact]
    public void StageFile_CallsGitServiceStage()
    {
        _gitService.IsGitRepository("/repo").Returns(true);
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/repo/file.cs", RelativePath = "file.cs", Status = GitFileStatusKind.Modified, IsStaged = false }
        });

        _vm.SetRepository("/repo");

        var fileVm = _vm.UnstagedChanges[0];
        _vm.StageFileCommand.Execute(fileVm);

        _gitService.Received(1).Stage("/repo", "file.cs");
    }

    [Fact]
    public void UnstageFile_CallsGitServiceUnstage()
    {
        _gitService.IsGitRepository("/repo").Returns(true);
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/repo/file.cs", RelativePath = "file.cs", Status = GitFileStatusKind.Added, IsStaged = true }
        });

        _vm.SetRepository("/repo");

        var fileVm = _vm.StagedChanges[0];
        _vm.UnstageFileCommand.Execute(fileVm);

        _gitService.Received(1).Unstage("/repo", "file.cs");
    }

    [Fact]
    public void DiscardChanges_CallsGitServiceDiscard()
    {
        _gitService.IsGitRepository("/repo").Returns(true);
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/repo/file.cs", RelativePath = "file.cs", Status = GitFileStatusKind.Modified, IsStaged = false }
        });

        _vm.SetRepository("/repo");

        var fileVm = _vm.UnstagedChanges[0];
        _vm.DiscardChangesCommand.Execute(fileVm);

        _gitService.Received(1).DiscardChanges("/repo", "file.cs");
    }

    [Fact]
    public void StageFile_RefreshesAfterStaging()
    {
        _gitService.IsGitRepository("/repo").Returns(true);
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/repo/file.cs", RelativePath = "file.cs", Status = GitFileStatusKind.Modified, IsStaged = false }
        });

        _vm.SetRepository("/repo");
        _gitService.ClearReceivedCalls();

        // After staging, the file should appear as staged
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/repo/file.cs", RelativePath = "file.cs", Status = GitFileStatusKind.Modified, IsStaged = true }
        });

        var fileVm = _vm.UnstagedChanges[0];
        _vm.StageFileCommand.Execute(fileVm);

        // Verify refresh happened (GetStatus was called again)
        _gitService.Received(1).GetStatus("/repo");
        Assert.Single(_vm.StagedChanges);
        Assert.Empty(_vm.UnstagedChanges);
    }

    [Fact]
    public void UnstageFile_RefreshesAfterUnstaging()
    {
        _gitService.IsGitRepository("/repo").Returns(true);
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/repo/file.cs", RelativePath = "file.cs", Status = GitFileStatusKind.Added, IsStaged = true }
        });

        _vm.SetRepository("/repo");
        _gitService.ClearReceivedCalls();

        // After unstaging, the file should appear as unstaged
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/repo/file.cs", RelativePath = "file.cs", Status = GitFileStatusKind.Added, IsStaged = false }
        });

        var fileVm = _vm.StagedChanges[0];
        _vm.UnstageFileCommand.Execute(fileVm);

        _gitService.Received(1).GetStatus("/repo");
        Assert.Empty(_vm.StagedChanges);
        Assert.Single(_vm.UnstagedChanges);
    }

    [Fact]
    public void DiscardChanges_RefreshesAfterDiscard()
    {
        _gitService.IsGitRepository("/repo").Returns(true);
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/repo/file.cs", RelativePath = "file.cs", Status = GitFileStatusKind.Modified, IsStaged = false }
        });

        _vm.SetRepository("/repo");
        _gitService.ClearReceivedCalls();

        // After discard, the file should be gone
        _gitService.GetCurrentBranch("/repo").Returns("main");
        _gitService.GetStatus("/repo").Returns(new List<GitFileStatus>());

        var fileVm = _vm.UnstagedChanges[0];
        _vm.DiscardChangesCommand.Execute(fileVm);

        _gitService.Received(1).GetStatus("/repo");
        Assert.Empty(_vm.StagedChanges);
        Assert.Empty(_vm.UnstagedChanges);
    }
}
