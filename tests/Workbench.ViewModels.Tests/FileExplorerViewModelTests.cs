using NSubstitute;
using Workbench.Core.Enums;
using Workbench.Core.Events;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;
using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class FileExplorerViewModelTests
{
    private readonly IFileSystemService _fs;
    private readonly IFileWatcherService _watcher;
    private readonly FileExplorerViewModel _vm;

    public FileExplorerViewModelTests()
    {
        _fs = Substitute.For<IFileSystemService>();
        _watcher = Substitute.For<IFileWatcherService>();
        _vm = new FileExplorerViewModel(_fs, _watcher);
    }

    [Fact]
    public void LoadDirectory_PopulatesRootNodes()
    {
        var children = new List<FileNode>
        {
            new() { Name = "src", FullPath = "/root/src", IsDirectory = true, HasChildren = true },
            new() { Name = "readme.md", FullPath = "/root/readme.md" }
        };
        _fs.GetDirectoryChildren("/root", Arg.Any<IEnumerable<string>>()).Returns(children);

        _vm.LoadDirectory("/root");

        Assert.Equal(2, _vm.RootNodes.Count);
        Assert.Equal("src", _vm.RootNodes[0].Name);
        Assert.True(_vm.RootNodes[0].IsDirectory);
    }

    [Fact]
    public void LoadDirectory_StartsFileWatcher()
    {
        _fs.GetDirectoryChildren(Arg.Any<string>(), Arg.Any<IEnumerable<string>>())
            .Returns(new List<FileNode>());

        _vm.LoadDirectory("/root", new[] { ".git" });

        _watcher.Received(1).StartWatching("/root", Arg.Any<IEnumerable<string>>());
    }

    [Fact]
    public void SelectFile_RaisesFileSelectedForFile()
    {
        string? selected = null;
        _vm.FileSelected += (_, path) => selected = path;

        var node = new FileNodeViewModel { Name = "test.cs", FullPath = "/root/test.cs", IsDirectory = false };
        _vm.SelectFile(node);

        Assert.Equal("/root/test.cs", selected);
    }

    [Fact]
    public void SelectFile_DoesNotRaiseForDirectory()
    {
        string? selected = null;
        _vm.FileSelected += (_, path) => selected = path;

        var node = new FileNodeViewModel { Name = "src", FullPath = "/root/src", IsDirectory = true };
        _vm.SelectFile(node);

        Assert.Null(selected);
    }

    [Fact]
    public void CreateFile_DelegatesToService()
    {
        _vm.CreateFile("/root/new.txt");
        _fs.Received(1).CreateFile("/root/new.txt");
    }

    [Fact]
    public void CreateDirectory_DelegatesToService()
    {
        _vm.CreateDirectory("/root/newdir");
        _fs.Received(1).CreateDirectory("/root/newdir");
    }

    [Fact]
    public void DeleteItem_DelegatesToService()
    {
        _vm.DeleteItem("/root/old.txt");
        _fs.Received(1).Delete("/root/old.txt");
    }

    // === Filter/search tests ===

    [Fact]
    public void FilterText_FiltersRootNodes()
    {
        var children = new List<FileNode>
        {
            new() { Name = "src", FullPath = "/root/src", IsDirectory = true },
            new() { Name = "readme.md", FullPath = "/root/readme.md" },
            new() { Name = "license.txt", FullPath = "/root/license.txt" }
        };
        _fs.GetDirectoryChildren("/root", Arg.Any<IEnumerable<string>>()).Returns(children);
        _vm.LoadDirectory("/root");

        _vm.FilterText = "readme";

        Assert.Single(_vm.FilteredRootNodes);
        Assert.Equal("readme.md", _vm.FilteredRootNodes[0].Name);
    }

    [Fact]
    public void FilterText_Empty_ShowsAllNodes()
    {
        var children = new List<FileNode>
        {
            new() { Name = "src", FullPath = "/root/src", IsDirectory = true },
            new() { Name = "readme.md", FullPath = "/root/readme.md" }
        };
        _fs.GetDirectoryChildren("/root", Arg.Any<IEnumerable<string>>()).Returns(children);
        _vm.LoadDirectory("/root");

        _vm.FilterText = "";

        Assert.Equal(2, _vm.FilteredRootNodes.Count);
    }

    [Fact]
    public void FilterText_MatchesChildNodes()
    {
        // Load root with a "src" directory that has children
        var rootChildren = new List<FileNode>
        {
            new() { Name = "src", FullPath = "/root/src", IsDirectory = true, HasChildren = true },
            new() { Name = "readme.md", FullPath = "/root/readme.md" }
        };
        _fs.GetDirectoryChildren("/root", Arg.Any<IEnumerable<string>>()).Returns(rootChildren);
        _vm.LoadDirectory("/root");

        // Load src children (simulate expansion)
        var srcChildren = new List<FileNode>
        {
            new() { Name = "app.cs", FullPath = "/root/src/app.cs" }
        };
        _fs.GetDirectoryChildren("/root/src", Arg.Any<IEnumerable<string>>()).Returns(srcChildren);
        _vm.LoadChildren(_vm.RootNodes[0]);

        _vm.FilterText = "app";

        // The "src" directory should be visible because it contains "app.cs"
        Assert.Single(_vm.FilteredRootNodes);
        Assert.Equal("src", _vm.FilteredRootNodes[0].Name);
        Assert.True(_vm.FilteredRootNodes[0].IsDirectory);
        Assert.Single(_vm.FilteredRootNodes[0].Children);
        Assert.Equal("app.cs", _vm.FilteredRootNodes[0].Children[0].Name);
    }

    // === Show hidden files tests ===

    [Fact]
    public void ToggleShowHidden_RefreshesTree()
    {
        _fs.GetDirectoryChildren("/root", Arg.Any<IEnumerable<string>>()).Returns(new List<FileNode>());
        _vm.LoadDirectory("/root", new[] { ".git", "node_modules" });

        // Reset call count after initial load
        _fs.ClearReceivedCalls();

        _vm.ToggleShowHiddenFilesCommand.Execute(null);

        // Should have called GetDirectoryChildren again (refresh)
        _fs.Received(1).GetDirectoryChildren("/root", Arg.Any<IEnumerable<string>?>());
    }

    [Fact]
    public void ShowHiddenFiles_WhenTrue_IncludesHiddenDirs()
    {
        _fs.GetDirectoryChildren(Arg.Any<string>(), Arg.Any<IEnumerable<string>?>()).Returns(new List<FileNode>());
        _vm.LoadDirectory("/root", new[] { ".git", "node_modules" });

        _vm.ToggleShowHiddenFilesCommand.Execute(null);

        Assert.True(_vm.ShowHiddenFiles);
        // When hidden files are shown, should call with null patterns (no filtering)
        _fs.Received().GetDirectoryChildren("/root", null);
    }

    // === Git status indicator tests ===

    [Fact]
    public void RefreshGitStatus_SetsStatusOnModifiedFiles()
    {
        var children = new List<FileNode>
        {
            new() { Name = "file1.cs", FullPath = "/root/file1.cs" },
            new() { Name = "file2.cs", FullPath = "/root/file2.cs" }
        };
        _fs.GetDirectoryChildren("/root", Arg.Any<IEnumerable<string>>()).Returns(children);
        _vm.LoadDirectory("/root");

        var gitService = Substitute.For<IGitService>();
        gitService.GetStatus("/root").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/root/file1.cs", RelativePath = "file1.cs", Status = GitFileStatusKind.Modified }
        });

        _vm.RefreshGitStatus(gitService, "/root");

        Assert.Equal("M", _vm.RootNodes[0].GitStatusIndicator);
        Assert.Equal("", _vm.RootNodes[1].GitStatusIndicator);
    }

    [Fact]
    public void RefreshGitStatus_ClearsStatusWhenNoChanges()
    {
        var children = new List<FileNode>
        {
            new() { Name = "file1.cs", FullPath = "/root/file1.cs" }
        };
        _fs.GetDirectoryChildren("/root", Arg.Any<IEnumerable<string>>()).Returns(children);
        _vm.LoadDirectory("/root");

        // First set a status
        var gitService = Substitute.For<IGitService>();
        gitService.GetStatus("/root").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/root/file1.cs", RelativePath = "file1.cs", Status = GitFileStatusKind.Modified }
        });
        _vm.RefreshGitStatus(gitService, "/root");
        Assert.Equal("M", _vm.RootNodes[0].GitStatusIndicator);

        // Now clear
        gitService.GetStatus("/root").Returns(new List<GitFileStatus>());
        _vm.RefreshGitStatus(gitService, "/root");

        Assert.Equal("", _vm.RootNodes[0].GitStatusIndicator);
    }

    [Fact]
    public void FileNodeViewModel_GitStatusIndicator_DefaultsToEmpty()
    {
        var node = new FileNodeViewModel { Name = "test.cs", FullPath = "/test.cs" };
        Assert.Equal("", node.GitStatusIndicator);
    }

    [Fact]
    public void RefreshGitStatus_SetsStatusOnNestedFiles()
    {
        // Load root with src dir
        var rootChildren = new List<FileNode>
        {
            new() { Name = "src", FullPath = "/root/src", IsDirectory = true, HasChildren = true }
        };
        _fs.GetDirectoryChildren("/root", Arg.Any<IEnumerable<string>>()).Returns(rootChildren);
        _vm.LoadDirectory("/root");

        // Load src children
        var srcChildren = new List<FileNode>
        {
            new() { Name = "app.cs", FullPath = "/root/src/app.cs" }
        };
        _fs.GetDirectoryChildren("/root/src", Arg.Any<IEnumerable<string>>()).Returns(srcChildren);
        _vm.LoadChildren(_vm.RootNodes[0]);

        var gitService = Substitute.For<IGitService>();
        gitService.GetStatus("/root").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/root/src/app.cs", RelativePath = "src/app.cs", Status = GitFileStatusKind.Added }
        });

        _vm.RefreshGitStatus(gitService, "/root");

        Assert.Equal("A", _vm.RootNodes[0].Children[0].GitStatusIndicator);
    }

    [Fact]
    public void RefreshGitStatus_MapsAllStatusKinds()
    {
        var children = new List<FileNode>
        {
            new() { Name = "mod.cs", FullPath = "/root/mod.cs" },
            new() { Name = "add.cs", FullPath = "/root/add.cs" },
            new() { Name = "del.cs", FullPath = "/root/del.cs" },
            new() { Name = "unt.cs", FullPath = "/root/unt.cs" }
        };
        _fs.GetDirectoryChildren("/root", Arg.Any<IEnumerable<string>>()).Returns(children);
        _vm.LoadDirectory("/root");

        var gitService = Substitute.For<IGitService>();
        gitService.GetStatus("/root").Returns(new List<GitFileStatus>
        {
            new() { FilePath = "/root/mod.cs", RelativePath = "mod.cs", Status = GitFileStatusKind.Modified },
            new() { FilePath = "/root/add.cs", RelativePath = "add.cs", Status = GitFileStatusKind.Added },
            new() { FilePath = "/root/del.cs", RelativePath = "del.cs", Status = GitFileStatusKind.Deleted },
            new() { FilePath = "/root/unt.cs", RelativePath = "unt.cs", Status = GitFileStatusKind.Untracked }
        });

        _vm.RefreshGitStatus(gitService, "/root");

        Assert.Equal("M", _vm.RootNodes[0].GitStatusIndicator);
        Assert.Equal("A", _vm.RootNodes[1].GitStatusIndicator);
        Assert.Equal("D", _vm.RootNodes[2].GitStatusIndicator);
        Assert.Equal("U", _vm.RootNodes[3].GitStatusIndicator);
    }

    // --- Lazy loading tests ---

    [Fact]
    public void LoadDirectory_LoadsOnlyRootChildren()
    {
        var children = new List<FileNode>
        {
            new() { Name = "src", FullPath = "/root/src", IsDirectory = true, HasChildren = true },
            new() { Name = "readme.md", FullPath = "/root/readme.md" }
        };
        _fs.GetDirectoryChildren("/root", Arg.Any<IEnumerable<string>>()).Returns(children);

        _vm.LoadDirectory("/root");

        Assert.Equal(2, _vm.RootNodes.Count);
        // Directory has a loading placeholder but children not fully loaded
        Assert.True(_vm.RootNodes[0].HasChildren);
        Assert.Single(_vm.RootNodes[0].Children); // Loading placeholder
        Assert.False(_vm.RootNodes[0].IsChildrenLoaded);
    }

    [Fact]
    public void ExpandNode_LoadsChildren()
    {
        var rootChildren = new List<FileNode>
        {
            new() { Name = "src", FullPath = "/root/src", IsDirectory = true, HasChildren = true }
        };
        _fs.GetDirectoryChildren("/root", Arg.Any<IEnumerable<string>>()).Returns(rootChildren);
        _vm.LoadDirectory("/root");

        var srcChildren = new List<FileNode>
        {
            new() { Name = "app.cs", FullPath = "/root/src/app.cs" },
            new() { Name = "lib", FullPath = "/root/src/lib", IsDirectory = true, HasChildren = true }
        };
        _fs.GetDirectoryChildren("/root/src", Arg.Any<IEnumerable<string>>()).Returns(srcChildren);

        _vm.LoadChildren(_vm.RootNodes[0]);

        Assert.Equal(2, _vm.RootNodes[0].Children.Count);
        Assert.Equal("app.cs", _vm.RootNodes[0].Children[0].Name);
        Assert.Equal("lib", _vm.RootNodes[0].Children[1].Name);
        Assert.True(_vm.RootNodes[0].IsChildrenLoaded);
    }

    [Fact]
    public void ExpandNode_AlreadyLoaded_DoesNotReload()
    {
        var rootChildren = new List<FileNode>
        {
            new() { Name = "src", FullPath = "/root/src", IsDirectory = true, HasChildren = true }
        };
        _fs.GetDirectoryChildren("/root", Arg.Any<IEnumerable<string>>()).Returns(rootChildren);
        _vm.LoadDirectory("/root");

        var srcChildren = new List<FileNode>
        {
            new() { Name = "app.cs", FullPath = "/root/src/app.cs" }
        };
        _fs.GetDirectoryChildren("/root/src", Arg.Any<IEnumerable<string>>()).Returns(srcChildren);

        _vm.LoadChildren(_vm.RootNodes[0]);
        _fs.ClearReceivedCalls();

        // Load again — should not call service
        _vm.LoadChildren(_vm.RootNodes[0]);

        _fs.DidNotReceive().GetDirectoryChildren("/root/src", Arg.Any<IEnumerable<string>>());
    }

    [Fact]
    public void NodeExpansion_TriggersChildLoad()
    {
        var rootChildren = new List<FileNode>
        {
            new() { Name = "src", FullPath = "/root/src", IsDirectory = true, HasChildren = true }
        };
        _fs.GetDirectoryChildren("/root", Arg.Any<IEnumerable<string>>()).Returns(rootChildren);
        _vm.LoadDirectory("/root");

        var srcChildren = new List<FileNode>
        {
            new() { Name = "app.cs", FullPath = "/root/src/app.cs" }
        };
        _fs.GetDirectoryChildren("/root/src", Arg.Any<IEnumerable<string>>()).Returns(srcChildren);

        // Simulating tree expansion
        _vm.RootNodes[0].IsExpanded = true;

        Assert.True(_vm.RootNodes[0].IsChildrenLoaded);
        Assert.Single(_vm.RootNodes[0].Children);
        Assert.Equal("app.cs", _vm.RootNodes[0].Children[0].Name);
    }
}
