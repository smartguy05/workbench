using System.Text.Json;
using Workbench.Core.Models;

namespace Workbench.Core.Tests.Models;

public class AppSettingsTests
{
    [Fact]
    public void Constructor_SetsDefaults()
    {
        var settings = new AppSettings();

        Assert.Equal(1280, settings.WindowWidth);
        Assert.Equal(800, settings.WindowHeight);
        Assert.True(double.IsNaN(settings.WindowX));
        Assert.True(double.IsNaN(settings.WindowY));
        Assert.Equal(260, settings.FileExplorerWidth);
        Assert.Equal(300, settings.TerminalPanelHeight);
        Assert.Equal(300, settings.GitPanelWidth);
        Assert.True(settings.IsFileExplorerVisible);
        Assert.True(settings.IsTerminalPanelVisible);
        Assert.False(settings.IsGitPanelVisible);
        Assert.Empty(settings.OpenProjectPaths);
        Assert.Equal(0, settings.ActiveProjectIndex);
        Assert.Equal("Dark", settings.Theme);
        Assert.Equal(14, settings.FontSize);
        Assert.Null(settings.PreferredShell);
    }

    [Fact]
    public void HiddenDirectoryPatterns_HasExpectedDefaults()
    {
        var settings = new AppSettings();

        Assert.Contains(".git", settings.HiddenDirectoryPatterns);
        Assert.Contains("node_modules", settings.HiddenDirectoryPatterns);
        Assert.Contains("bin", settings.HiddenDirectoryPatterns);
        Assert.Contains("obj", settings.HiddenDirectoryPatterns);
        Assert.Contains(".vs", settings.HiddenDirectoryPatterns);
        Assert.Contains("__pycache__", settings.HiddenDirectoryPatterns);
        Assert.Contains(".idea", settings.HiddenDirectoryPatterns);
        Assert.Contains(".vscode", settings.HiddenDirectoryPatterns);
    }

    [Fact]
    public void JsonRoundTrip_PreservesAllProperties()
    {
        var original = new AppSettings
        {
            WindowWidth = 1920,
            WindowHeight = 1080,
            WindowX = 100,
            WindowY = 200,
            FileExplorerWidth = 300,
            TerminalPanelHeight = 400,
            GitPanelWidth = 350,
            IsFileExplorerVisible = false,
            IsTerminalPanelVisible = false,
            IsGitPanelVisible = true,
            OpenProjectPaths = new List<string> { "/path1", "/path2" },
            ActiveProjectIndex = 1,
            Theme = "Light",
            FontSize = 16,
            PreferredShell = "pwsh"
        };

        var json = JsonSerializer.Serialize(original);
        var deserialized = JsonSerializer.Deserialize<AppSettings>(json);

        Assert.NotNull(deserialized);
        Assert.Equal(original.WindowWidth, deserialized.WindowWidth);
        Assert.Equal(original.WindowHeight, deserialized.WindowHeight);
        Assert.Equal(original.WindowX, deserialized.WindowX);
        Assert.Equal(original.WindowY, deserialized.WindowY);
        Assert.Equal(original.FileExplorerWidth, deserialized.FileExplorerWidth);
        Assert.Equal(original.TerminalPanelHeight, deserialized.TerminalPanelHeight);
        Assert.Equal(original.GitPanelWidth, deserialized.GitPanelWidth);
        Assert.Equal(original.IsFileExplorerVisible, deserialized.IsFileExplorerVisible);
        Assert.Equal(original.IsTerminalPanelVisible, deserialized.IsTerminalPanelVisible);
        Assert.Equal(original.IsGitPanelVisible, deserialized.IsGitPanelVisible);
        Assert.Equal(original.OpenProjectPaths, deserialized.OpenProjectPaths);
        Assert.Equal(original.ActiveProjectIndex, deserialized.ActiveProjectIndex);
        Assert.Equal(original.Theme, deserialized.Theme);
        Assert.Equal(original.FontSize, deserialized.FontSize);
        Assert.Equal(original.PreferredShell, deserialized.PreferredShell);
    }

    [Fact]
    public void JsonRoundTrip_NaNWindowPosition_IsHandled()
    {
        var settings = new AppSettings();
        var options = new JsonSerializerOptions { NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals };

        var json = JsonSerializer.Serialize(settings, options);
        var deserialized = JsonSerializer.Deserialize<AppSettings>(json, options);

        Assert.NotNull(deserialized);
        Assert.True(double.IsNaN(deserialized.WindowX));
        Assert.True(double.IsNaN(deserialized.WindowY));
    }
}
