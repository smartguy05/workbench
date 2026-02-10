using System.Text.Json;
using System.Text.Json.Serialization;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;

namespace Workbench.Services;

public class SettingsService : ISettingsService
{
    private readonly string _settingsFilePath;
    private readonly JsonSerializerOptions _jsonOptions;
    private AppSettings _currentSettings = new();

    public AppSettings CurrentSettings => _currentSettings;
    public event EventHandler<AppSettings>? SettingsChanged;

    public SettingsService() : this(PlatformHelper.GetSettingsFilePath())
    {
    }

    public SettingsService(string settingsFilePath)
    {
        _settingsFilePath = settingsFilePath;
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task<AppSettings> LoadAsync()
    {
        try
        {
            if (!File.Exists(_settingsFilePath))
            {
                _currentSettings = new AppSettings();
                return _currentSettings;
            }

            var json = await File.ReadAllTextAsync(_settingsFilePath);
            var settings = JsonSerializer.Deserialize<AppSettings>(json, _jsonOptions);
            _currentSettings = settings ?? new AppSettings();
        }
        catch
        {
            _currentSettings = new AppSettings();
        }

        return _currentSettings;
    }

    public async Task SaveAsync(AppSettings settings)
    {
        _currentSettings = settings;

        var directory = Path.GetDirectoryName(_settingsFilePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(settings, _jsonOptions);
        var tempPath = _settingsFilePath + ".tmp";
        await File.WriteAllTextAsync(tempPath, json);
        File.Move(tempPath, _settingsFilePath, overwrite: true);

        SettingsChanged?.Invoke(this, settings);
    }
}
