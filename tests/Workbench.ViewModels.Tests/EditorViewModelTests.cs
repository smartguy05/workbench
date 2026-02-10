using NSubstitute;
using Workbench.Core.Enums;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;
using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class EditorViewModelTests
{
    private readonly IFileSystemService _fs;
    private readonly IDiagnosticsAggregator _diagnostics;
    private readonly EditorViewModel _vm;

    public EditorViewModelTests()
    {
        _fs = Substitute.For<IFileSystemService>();
        _diagnostics = Substitute.For<IDiagnosticsAggregator>();
        _diagnostics.GetDiagnosticsAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new List<DiagnosticEntry>());
        _vm = new EditorViewModel(_fs, _diagnostics);
    }

    [Fact]
    public async Task OpenFileAsync_AddsTab()
    {
        _fs.ReadFileAsync("/path/file.cs").Returns("content");

        await _vm.OpenFileAsync("/path/file.cs");

        Assert.Single(_vm.Tabs);
        Assert.Equal("/path/file.cs", _vm.ActiveTab!.FilePath);
    }

    [Fact]
    public async Task OpenFileAsync_SameFileTwice_ReusesTab()
    {
        _fs.ReadFileAsync("/path/file.cs").Returns("content");

        await _vm.OpenFileAsync("/path/file.cs");
        await _vm.OpenFileAsync("/path/file.cs");

        Assert.Single(_vm.Tabs);
    }

    [Fact]
    public async Task OpenFileAsync_MultipleFiles_AddsMultipleTabs()
    {
        _fs.ReadFileAsync("/path/a.cs").Returns("a");
        _fs.ReadFileAsync("/path/b.cs").Returns("b");

        await _vm.OpenFileAsync("/path/a.cs");
        await _vm.OpenFileAsync("/path/b.cs");

        Assert.Equal(2, _vm.Tabs.Count);
        Assert.Equal("/path/b.cs", _vm.ActiveTab!.FilePath);
    }

    [Fact]
    public async Task CloseTab_RemovesTab()
    {
        _fs.ReadFileAsync("/path/file.cs").Returns("content");
        await _vm.OpenFileAsync("/path/file.cs");
        var tab = _vm.Tabs[0];

        _vm.CloseTab(tab);

        Assert.Empty(_vm.Tabs);
        Assert.Null(_vm.ActiveTab);
    }

    [Fact]
    public async Task CloseTab_SetsAdjacentAsActive()
    {
        _fs.ReadFileAsync("/path/a.cs").Returns("a");
        _fs.ReadFileAsync("/path/b.cs").Returns("b");
        _fs.ReadFileAsync("/path/c.cs").Returns("c");

        await _vm.OpenFileAsync("/path/a.cs");
        await _vm.OpenFileAsync("/path/b.cs");
        await _vm.OpenFileAsync("/path/c.cs");

        // Close middle tab while c is active
        _vm.ActiveTab = _vm.Tabs[1]; // b
        _vm.CloseTab(_vm.Tabs[1]); // close b

        Assert.Equal(2, _vm.Tabs.Count);
        Assert.NotNull(_vm.ActiveTab);
    }

    [Fact]
    public async Task SaveActiveTabAsync_WritesDirtyTab()
    {
        _fs.ReadFileAsync("/path/file.cs").Returns("original");
        await _vm.OpenFileAsync("/path/file.cs");
        _vm.ActiveTab!.UpdateContent("modified");

        await _vm.SaveActiveTabAsync();

        await _fs.Received(1).WriteFileAsync("/path/file.cs", "modified");
        Assert.False(_vm.ActiveTab.IsDirty);
    }

    [Fact]
    public async Task SaveActiveTabAsync_NothingToDo_WhenClean()
    {
        _fs.ReadFileAsync("/path/file.cs").Returns("content");
        await _vm.OpenFileAsync("/path/file.cs");

        await _vm.SaveActiveTabAsync();

        await _fs.DidNotReceive().WriteFileAsync(Arg.Any<string>(), Arg.Any<string>());
    }

    [Fact]
    public async Task HandleExternalFileChange_ReloadsCleanTab()
    {
        _fs.ReadFileAsync("/path/file.cs").Returns("original", "updated");
        await _vm.OpenFileAsync("/path/file.cs");

        _vm.HandleExternalFileChange("/path/file.cs");

        // Allow async reload
        await Task.Delay(100);
        Assert.Equal("updated", _vm.ActiveTab!.Content);
    }

    [Fact]
    public async Task TabActivated_EventFired()
    {
        _fs.ReadFileAsync("/path/file.cs").Returns("content");
        EditorTabViewModel? activated = null;
        _vm.TabActivated += (_, t) => activated = t;

        await _vm.OpenFileAsync("/path/file.cs");

        Assert.NotNull(activated);
    }

    [Fact]
    public async Task OpenFileAsync_LargeFile_SetsIsLargeFileFlag()
    {
        // 1MB = 1_048_576 bytes; simulate a file over 1MB
        _fs.GetFileSizeAsync("/path/large.txt").Returns(2_000_000L);
        _fs.ReadFileAsync("/path/large.txt").Returns("large content");

        await _vm.OpenFileAsync("/path/large.txt");

        Assert.True(_vm.ActiveTab!.IsLargeFile);
    }

    [Fact]
    public async Task OpenFileAsync_SmallFile_DoesNotSetIsLargeFileFlag()
    {
        _fs.GetFileSizeAsync("/path/small.txt").Returns(500L);
        _fs.ReadFileAsync("/path/small.txt").Returns("small content");

        await _vm.OpenFileAsync("/path/small.txt");

        Assert.False(_vm.ActiveTab!.IsLargeFile);
    }

    // --- Diagnostics tests ---

    [Fact]
    public async Task OpenFileAsync_RunsDiagnostics()
    {
        _fs.ReadFileAsync("/path/file.cs").Returns("content");
        var entries = new List<DiagnosticEntry>
        {
            new() { FilePath = "/path/file.cs", Line = 1, Message = "Test error", Severity = DiagnosticSeverity.Error, Source = "Test" }
        };
        _diagnostics.GetDiagnosticsAsync("/path/file.cs", "content", Arg.Any<CancellationToken>())
            .Returns(entries);

        await _vm.OpenFileAsync("/path/file.cs");

        Assert.Single(_vm.ActiveTab!.Diagnostics);
        Assert.Equal("Test error", _vm.ActiveTab.Diagnostics[0].Message);
        Assert.True(_vm.ActiveTab.HasDiagnostics);
    }

    [Fact]
    public async Task OpenFileAsync_NoDiagnostics_LeavesEmpty()
    {
        _fs.ReadFileAsync("/path/file.cs").Returns("content");
        _diagnostics.GetDiagnosticsAsync("/path/file.cs", "content", Arg.Any<CancellationToken>())
            .Returns(new List<DiagnosticEntry>());

        await _vm.OpenFileAsync("/path/file.cs");

        Assert.Empty(_vm.ActiveTab!.Diagnostics);
        Assert.False(_vm.ActiveTab.HasDiagnostics);
    }

    // --- IsActive tab tests ---

    [Fact]
    public async Task OpenFileAsync_SetsNewTabAsActive()
    {
        _fs.ReadFileAsync("/path/file.cs").Returns("content");

        await _vm.OpenFileAsync("/path/file.cs");

        Assert.True(_vm.ActiveTab!.IsActive);
    }

    [Fact]
    public async Task OpenFileAsync_DeactivatesPreviousTab()
    {
        _fs.ReadFileAsync("/path/a.cs").Returns("a");
        _fs.ReadFileAsync("/path/b.cs").Returns("b");

        await _vm.OpenFileAsync("/path/a.cs");
        var tabA = _vm.ActiveTab!;
        Assert.True(tabA.IsActive);

        await _vm.OpenFileAsync("/path/b.cs");

        Assert.False(tabA.IsActive);
        Assert.True(_vm.ActiveTab!.IsActive);
    }

    [Fact]
    public async Task SetActiveTab_UpdatesIsActiveOnTabs()
    {
        _fs.ReadFileAsync("/path/a.cs").Returns("a");
        _fs.ReadFileAsync("/path/b.cs").Returns("b");

        await _vm.OpenFileAsync("/path/a.cs");
        await _vm.OpenFileAsync("/path/b.cs");
        var tabA = _vm.Tabs[0];
        var tabB = _vm.Tabs[1];

        _vm.ActiveTab = tabA;

        Assert.True(tabA.IsActive);
        Assert.False(tabB.IsActive);
    }
}
