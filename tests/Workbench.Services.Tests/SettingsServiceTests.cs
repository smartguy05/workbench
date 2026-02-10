using Workbench.Core.Models;
using Workbench.Services;

namespace Workbench.Services.Tests;

public class SettingsServiceTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _settingsPath;

    public SettingsServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "WorkbenchTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
        _settingsPath = Path.Combine(_tempDir, "settings.json");
    }

    [Fact]
    public async Task LoadAsync_MissingFile_ReturnsDefaults()
    {
        var service = new SettingsService(_settingsPath);

        var settings = await service.LoadAsync();

        Assert.NotNull(settings);
        Assert.Equal(1280, settings.WindowWidth);
        Assert.Equal("Dark", settings.Theme);
    }

    [Fact]
    public async Task LoadAsync_CorruptedFile_ReturnsDefaults()
    {
        File.WriteAllText(_settingsPath, "not valid json {{{");
        var service = new SettingsService(_settingsPath);

        var settings = await service.LoadAsync();

        Assert.NotNull(settings);
        Assert.Equal(1280, settings.WindowWidth);
    }

    [Fact]
    public async Task SaveAsync_ThenLoad_RoundTrips()
    {
        var service = new SettingsService(_settingsPath);
        var original = new AppSettings
        {
            WindowWidth = 1920,
            Theme = "Light",
            FontSize = 16,
            OpenProjectPaths = new List<string> { "/path/one" }
        };

        await service.SaveAsync(original);

        var service2 = new SettingsService(_settingsPath);
        var loaded = await service2.LoadAsync();

        Assert.Equal(1920, loaded.WindowWidth);
        Assert.Equal("Light", loaded.Theme);
        Assert.Equal(16, loaded.FontSize);
        Assert.Single(loaded.OpenProjectPaths);
        Assert.Equal("/path/one", loaded.OpenProjectPaths[0]);
    }

    [Fact]
    public async Task SaveAsync_CreatesDirectory()
    {
        var nestedPath = Path.Combine(_tempDir, "sub", "dir", "settings.json");
        var service = new SettingsService(nestedPath);

        await service.SaveAsync(new AppSettings());

        Assert.True(File.Exists(nestedPath));
    }

    [Fact]
    public async Task SaveAsync_FiresSettingsChangedEvent()
    {
        var service = new SettingsService(_settingsPath);
        AppSettings? eventSettings = null;
        service.SettingsChanged += (_, s) => eventSettings = s;

        var settings = new AppSettings { Theme = "Light" };
        await service.SaveAsync(settings);

        Assert.NotNull(eventSettings);
        Assert.Equal("Light", eventSettings.Theme);
    }

    [Fact]
    public async Task CurrentSettings_ReflectsLastLoadOrSave()
    {
        var service = new SettingsService(_settingsPath);

        Assert.Equal(1280, service.CurrentSettings.WindowWidth);

        var settings = new AppSettings { WindowWidth = 1920 };
        await service.SaveAsync(settings);

        Assert.Equal(1920, service.CurrentSettings.WindowWidth);
    }

    public void Dispose()
    {
        try { Directory.Delete(_tempDir, true); } catch { }
    }
}
