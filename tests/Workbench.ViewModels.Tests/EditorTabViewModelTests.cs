using Workbench.Core.Enums;
using Workbench.Core.Models;
using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class EditorTabViewModelTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "content");

        Assert.Equal("/path/file.cs", tab.FilePath);
        Assert.Equal("file.cs", tab.FileName);
        Assert.Equal("content", tab.Content);
        Assert.Equal("C#", tab.DetectedLanguage);
        Assert.False(tab.IsDirty);
    }

    [Fact]
    public void UpdateContent_SetsDirtyWhenChanged()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "original");

        tab.UpdateContent("modified");

        Assert.True(tab.IsDirty);
        Assert.Equal("modified", tab.Content);
    }

    [Fact]
    public void UpdateContent_NotDirtyWhenSameAsOriginal()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "original");

        tab.UpdateContent("original");

        Assert.False(tab.IsDirty);
    }

    [Fact]
    public void MarkSaved_ClearsDirty()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "original");
        tab.UpdateContent("modified");
        Assert.True(tab.IsDirty);

        tab.MarkSaved();

        Assert.False(tab.IsDirty);
    }

    [Fact]
    public void ReloadContent_ReplacesContentAndClearsDirty()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "original");
        tab.UpdateContent("user edit");
        Assert.True(tab.IsDirty);

        tab.ReloadContent("new external content");

        Assert.Equal("new external content", tab.Content);
        Assert.False(tab.IsDirty);
    }

    [Fact]
    public void MarkSaved_ThenEdit_TracksNewBaseline()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "v1");
        tab.UpdateContent("v2");
        tab.MarkSaved();

        tab.UpdateContent("v2");
        Assert.False(tab.IsDirty);

        tab.UpdateContent("v3");
        Assert.True(tab.IsDirty);
    }

    [Fact]
    public void IsLargeFile_DefaultsFalse()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "content");

        Assert.False(tab.IsLargeFile);
    }

    [Fact]
    public void IsLargeFile_CanBeSet()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "content");

        tab.IsLargeFile = true;

        Assert.True(tab.IsLargeFile);
    }

    // --- Diagnostics tests ---

    [Fact]
    public void Diagnostics_DefaultsToEmpty()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "content");

        Assert.NotNull(tab.Diagnostics);
        Assert.Empty(tab.Diagnostics);
        Assert.Equal(0, tab.DiagnosticCount);
        Assert.False(tab.HasDiagnostics);
    }

    [Fact]
    public void UpdateDiagnostics_PopulatesCollection()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "content");
        var entries = new List<DiagnosticEntry>
        {
            new() { FilePath = "/path/file.cs", Line = 1, Message = "Error 1", Severity = DiagnosticSeverity.Error, Source = "Test" },
            new() { FilePath = "/path/file.cs", Line = 5, Message = "Warning 1", Severity = DiagnosticSeverity.Warning, Source = "Test" }
        };

        tab.UpdateDiagnostics(entries);

        Assert.Equal(2, tab.Diagnostics.Count);
        Assert.Equal(2, tab.DiagnosticCount);
        Assert.True(tab.HasDiagnostics);
    }

    [Fact]
    public void UpdateDiagnostics_ReplacesExisting()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "content");
        tab.UpdateDiagnostics(new List<DiagnosticEntry>
        {
            new() { FilePath = "/path/file.cs", Line = 1, Message = "Old", Severity = DiagnosticSeverity.Error, Source = "Test" }
        });

        tab.UpdateDiagnostics(new List<DiagnosticEntry>
        {
            new() { FilePath = "/path/file.cs", Line = 10, Message = "New", Severity = DiagnosticSeverity.Warning, Source = "Test" }
        });

        Assert.Single(tab.Diagnostics);
        Assert.Equal("New", tab.Diagnostics[0].Message);
        Assert.Equal(1, tab.DiagnosticCount);
    }

    [Fact]
    public void UpdateDiagnostics_EmptyList_ClearsDiagnostics()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "content");
        tab.UpdateDiagnostics(new List<DiagnosticEntry>
        {
            new() { FilePath = "/path/file.cs", Line = 1, Message = "Error", Severity = DiagnosticSeverity.Error, Source = "Test" }
        });
        Assert.True(tab.HasDiagnostics);

        tab.UpdateDiagnostics(new List<DiagnosticEntry>());

        Assert.Empty(tab.Diagnostics);
        Assert.Equal(0, tab.DiagnosticCount);
        Assert.False(tab.HasDiagnostics);
    }

    // --- IsActive tests ---

    [Fact]
    public void IsActive_DefaultsFalse()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "content");

        Assert.False(tab.IsActive);
    }

    [Fact]
    public void IsActive_CanBeSet()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "content");

        tab.IsActive = true;

        Assert.True(tab.IsActive);
    }

    // --- Markdown tests ---

    [Fact]
    public void IsMarkdown_TrueForMdFiles()
    {
        var tab = new EditorTabViewModel("/path/readme.md", "# Hello");

        Assert.True(tab.IsMarkdown);
    }

    [Fact]
    public void IsMarkdown_TrueForMarkdownFiles()
    {
        var tab = new EditorTabViewModel("/path/readme.markdown", "# Hello");

        Assert.True(tab.IsMarkdown);
    }

    [Fact]
    public void IsMarkdown_FalseForOtherFiles()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "content");

        Assert.False(tab.IsMarkdown);
    }

    [Fact]
    public void MarkdownViewMode_DefaultsToSource()
    {
        var tab = new EditorTabViewModel("/path/readme.md", "# Hello");

        Assert.Equal(0, tab.MarkdownViewMode); // 0 = Source
    }

    [Fact]
    public void SetMarkdownViewMode_ChangesMode()
    {
        var tab = new EditorTabViewModel("/path/readme.md", "# Hello");

        tab.SetMarkdownViewModeCommand.Execute("1"); // Preview

        Assert.Equal(1, tab.MarkdownViewMode);
    }

    // --- IsCodeFile tests ---

    [Fact]
    public void IsCodeFile_TrueForCodeFiles()
    {
        var tab = new EditorTabViewModel("/path/file.cs", "content");

        Assert.True(tab.IsCodeFile);
    }

    [Fact]
    public void IsCodeFile_FalseForImages()
    {
        var tab = new EditorTabViewModel("/path/image.png", "");

        Assert.False(tab.IsCodeFile);
    }

    [Fact]
    public void IsCodeFile_FalseForMarkdown()
    {
        var tab = new EditorTabViewModel("/path/readme.md", "# Hello");

        Assert.False(tab.IsCodeFile);
    }
}
