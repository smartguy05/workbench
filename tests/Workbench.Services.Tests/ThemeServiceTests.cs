using Workbench.Core.Models;
using Workbench.Services;

namespace Workbench.Services.Tests;

public class ThemeServiceTests : IDisposable
{
    private readonly string _tempDir;
    private readonly ThemeService _service;

    public ThemeServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "workbench_theme_tests_" + Guid.NewGuid());
        Directory.CreateDirectory(_tempDir);
        _service = new ThemeService(_tempDir);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, true);
        }
        catch { }
    }

    [Fact]
    public void GetAvailableThemes_ReturnsBuiltInThemes()
    {
        var themes = _service.GetAvailableThemes();

        Assert.True(themes.Count >= 10);
        Assert.Contains(themes, t => t.Name == "Dark");
        Assert.Contains(themes, t => t.Name == "Light");
        Assert.Contains(themes, t => t.Name == "Monokai");
        Assert.Contains(themes, t => t.Name == "Dracula");
        Assert.Contains(themes, t => t.Name == "Nord");
    }

    [Fact]
    public void GetTheme_ReturnsThemeByName()
    {
        var theme = _service.GetTheme("Dark");

        Assert.NotNull(theme);
        Assert.Equal("Dark", theme.Name);
        Assert.True(theme.IsBuiltIn);
    }

    [Fact]
    public void GetTheme_ReturnsNull_WhenNotFound()
    {
        var theme = _service.GetTheme("NonExistent");

        Assert.Null(theme);
    }

    [Fact]
    public void GetTheme_IsCaseInsensitive()
    {
        var theme = _service.GetTheme("DARK");

        Assert.NotNull(theme);
        Assert.Equal("Dark", theme.Name);
    }

    [Fact]
    public void ApplyTheme_SetsCurrentTheme()
    {
        _service.ApplyTheme("Monokai");

        Assert.Equal("Monokai", _service.CurrentTheme.Name);
    }

    [Fact]
    public void ApplyTheme_RaisesThemeChangedEvent()
    {
        ThemeDefinition? received = null;
        _service.ThemeChanged += (_, t) => received = t;

        _service.ApplyTheme("Dracula");

        Assert.NotNull(received);
        Assert.Equal("Dracula", received.Name);
    }

    [Fact]
    public void ApplyTheme_WithDefinition_SetsCurrentTheme()
    {
        var custom = new ThemeDefinition { Name = "Custom", EditorBackground = "#FF0000" };

        _service.ApplyTheme(custom);

        Assert.Equal("Custom", _service.CurrentTheme.Name);
        Assert.Equal("#FF0000", _service.CurrentTheme.EditorBackground);
    }

    [Fact]
    public async Task SaveCustomThemeAsync_AddsToAvailableThemes()
    {
        var custom = new ThemeDefinition { Name = "My Theme", EditorBackground = "#123456" };

        await _service.SaveCustomThemeAsync(custom);

        var themes = _service.GetAvailableThemes();
        Assert.Contains(themes, t => t.Name == "My Theme");
    }

    [Fact]
    public async Task SaveCustomThemeAsync_PersistsToFile()
    {
        var custom = new ThemeDefinition { Name = "Persisted Theme", EditorBackground = "#ABCDEF" };

        await _service.SaveCustomThemeAsync(custom);

        var filePath = Path.Combine(_tempDir, "Persisted Theme.json");
        Assert.True(File.Exists(filePath));
    }

    [Fact]
    public async Task SaveCustomThemeAsync_MarksAsNotBuiltIn()
    {
        var custom = new ThemeDefinition { Name = "Test", IsBuiltIn = true };

        await _service.SaveCustomThemeAsync(custom);

        var saved = _service.GetTheme("Test");
        Assert.NotNull(saved);
        Assert.False(saved.IsBuiltIn);
    }

    [Fact]
    public async Task DeleteCustomThemeAsync_RemovesTheme()
    {
        var custom = new ThemeDefinition { Name = "ToDelete" };
        await _service.SaveCustomThemeAsync(custom);
        Assert.NotNull(_service.GetTheme("ToDelete"));

        var result = await _service.DeleteCustomThemeAsync("ToDelete");

        Assert.True(result);
        Assert.Null(_service.GetTheme("ToDelete"));
    }

    [Fact]
    public async Task DeleteCustomThemeAsync_ReturnsFalse_WhenNotFound()
    {
        var result = await _service.DeleteCustomThemeAsync("NonExistent");

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteCustomThemeAsync_CannotDeleteBuiltIn()
    {
        var result = await _service.DeleteCustomThemeAsync("Dark");

        Assert.False(result);
        Assert.NotNull(_service.GetTheme("Dark"));
    }

    [Fact]
    public void CurrentTheme_DefaultsToDark()
    {
        Assert.Equal("Dark", _service.CurrentTheme.Name);
    }

    [Fact]
    public void BuiltInThemes_HaveCorrectFlag()
    {
        var themes = _service.GetAvailableThemes();

        foreach (var theme in themes.Where(t => t.Name is "Dark" or "Light" or "Monokai"))
        {
            Assert.True(theme.IsBuiltIn);
        }
    }
}
