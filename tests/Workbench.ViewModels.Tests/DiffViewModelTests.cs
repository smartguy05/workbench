using Workbench.Core.Enums;
using Workbench.Core.Models;
using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class DiffViewModelTests
{
    [Fact]
    public void Constructor_SetsFilePath()
    {
        var result = CreateDiffResult("test.cs");

        var vm = new DiffViewModel(result);

        Assert.Equal("test.cs", vm.FilePath);
    }

    [Fact]
    public void Constructor_SetsOldAndNewContent()
    {
        var result = CreateDiffResult();
        result.OldContent = "old content";
        result.NewContent = "new content";

        var vm = new DiffViewModel(result);

        Assert.Equal("old content", vm.OldContent);
        Assert.Equal("new content", vm.NewContent);
    }

    [Fact]
    public void Constructor_PopulatesHunks()
    {
        var result = CreateDiffResult();
        result.Hunks.Add(new DiffHunk
        {
            Header = "@@ -1,3 +1,4 @@",
            Lines = new List<DiffLine>
            {
                new() { Type = DiffLineType.Context, Content = "line1" },
                new() { Type = DiffLineType.Added, Content = "new line" },
            }
        });
        result.Hunks.Add(new DiffHunk
        {
            Header = "@@ -10,3 +11,3 @@",
            Lines = new List<DiffLine>()
        });

        var vm = new DiffViewModel(result);

        Assert.Equal(2, vm.Hunks.Count);
        Assert.Equal("@@ -1,3 +1,4 @@", vm.Hunks[0].Header);
        Assert.Equal(2, vm.Hunks[0].Lines.Count);
    }

    [Fact]
    public void Constructor_EmptyHunks_CreatesEmptyCollection()
    {
        var result = CreateDiffResult();

        var vm = new DiffViewModel(result);

        Assert.Empty(vm.Hunks);
    }

    private static GitDiffResult CreateDiffResult(string filePath = "file.cs")
    {
        return new GitDiffResult
        {
            FilePath = filePath,
            OldContent = "",
            NewContent = ""
        };
    }
}

public class DiffHunkViewModelTests
{
    [Fact]
    public void Constructor_SetsHeader()
    {
        var hunk = new DiffHunk
        {
            Header = "@@ -1,5 +1,6 @@",
            Lines = new List<DiffLine>()
        };

        var vm = new DiffHunkViewModel(hunk);

        Assert.Equal("@@ -1,5 +1,6 @@", vm.Header);
    }

    [Fact]
    public void Constructor_PopulatesLines()
    {
        var hunk = new DiffHunk
        {
            Header = "@@ -1,2 +1,3 @@",
            Lines = new List<DiffLine>
            {
                new() { Type = DiffLineType.Context, Content = "unchanged", OldLineNumber = 1, NewLineNumber = 1 },
                new() { Type = DiffLineType.Deleted, Content = "old line", OldLineNumber = 2 },
                new() { Type = DiffLineType.Added, Content = "new line", NewLineNumber = 2 },
            }
        };

        var vm = new DiffHunkViewModel(hunk);

        Assert.Equal(3, vm.Lines.Count);
        Assert.Equal(DiffLineType.Context, vm.Lines[0].Type);
        Assert.Equal(DiffLineType.Deleted, vm.Lines[1].Type);
        Assert.Equal(DiffLineType.Added, vm.Lines[2].Type);
    }

    [Fact]
    public void Constructor_EmptyHunk_HasNoLines()
    {
        var hunk = new DiffHunk
        {
            Header = "@@ -0,0 +0,0 @@",
            Lines = new List<DiffLine>()
        };

        var vm = new DiffHunkViewModel(hunk);

        Assert.Empty(vm.Lines);
    }
}
