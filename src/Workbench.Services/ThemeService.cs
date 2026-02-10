using System.Text.Json;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;

namespace Workbench.Services;

public class ThemeService : IThemeService
{
    private readonly string _customThemesPath;
    private readonly List<ThemeDefinition> _builtInThemes;
    private readonly List<ThemeDefinition> _customThemes = new();
    private ThemeDefinition _currentTheme;

    public ThemeDefinition CurrentTheme => _currentTheme;

    public event EventHandler<ThemeDefinition>? ThemeChanged;

    public ThemeService()
    {
        _customThemesPath = Path.Combine(PlatformHelper.GetSettingsDirectory(), "themes");

        _builtInThemes = CreateBuiltInThemes();
        _currentTheme = _builtInThemes[0]; // Default to Dark

        LoadCustomThemesSync();
    }

    // For testing
    internal ThemeService(string customThemesPath)
    {
        _customThemesPath = customThemesPath;
        _builtInThemes = CreateBuiltInThemes();
        _currentTheme = _builtInThemes[0];
        LoadCustomThemesSync();
    }

    public IReadOnlyList<ThemeDefinition> GetAvailableThemes()
    {
        var all = new List<ThemeDefinition>();
        all.AddRange(_builtInThemes);
        all.AddRange(_customThemes);
        return all;
    }

    public ThemeDefinition? GetTheme(string name)
    {
        return _builtInThemes.FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            ?? _customThemes.FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public void ApplyTheme(string name)
    {
        var theme = GetTheme(name);
        if (theme != null)
        {
            ApplyTheme(theme);
        }
    }

    public void ApplyTheme(ThemeDefinition theme)
    {
        _currentTheme = theme;
        ThemeChanged?.Invoke(this, theme);
    }

    public async Task SaveCustomThemeAsync(ThemeDefinition theme)
    {
        theme.IsBuiltIn = false;

        var existing = _customThemes.FirstOrDefault(t => t.Name.Equals(theme.Name, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
        {
            _customThemes.Remove(existing);
        }
        _customThemes.Add(theme);

        Directory.CreateDirectory(_customThemesPath);
        var filePath = Path.Combine(_customThemesPath, $"{SanitizeFileName(theme.Name)}.json");
        var json = JsonSerializer.Serialize(theme, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(filePath, json);
    }

    public async Task<bool> DeleteCustomThemeAsync(string name)
    {
        var theme = _customThemes.FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (theme == null)
            return false;

        _customThemes.Remove(theme);

        var filePath = Path.Combine(_customThemesPath, $"{SanitizeFileName(name)}.json");
        if (File.Exists(filePath))
        {
            await Task.Run(() => File.Delete(filePath));
        }

        return true;
    }

    private void LoadCustomThemesSync()
    {
        if (!Directory.Exists(_customThemesPath))
            return;

        foreach (var file in Directory.GetFiles(_customThemesPath, "*.json"))
        {
            try
            {
                var json = File.ReadAllText(file);
                var theme = JsonSerializer.Deserialize<ThemeDefinition>(json);
                if (theme != null)
                {
                    theme.IsBuiltIn = false;
                    _customThemes.Add(theme);
                }
            }
            catch
            {
                // Skip invalid theme files
            }
        }
    }

    private static string SanitizeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        return string.Join("_", name.Split(invalid, StringSplitOptions.RemoveEmptyEntries));
    }

    private static List<ThemeDefinition> CreateBuiltInThemes()
    {
        return new List<ThemeDefinition>
        {
            // Dark (VS Code Dark+)
            new ThemeDefinition
            {
                Name = "Dark",
                IsBuiltIn = true,
                EditorBackground = "#1E1E1E",
                PanelBackground = "#252526",
                TabBarBackground = "#333333",
                Foreground = "#D4D4D4",
                AccentColor = "#007ACC",
                SelectionColor = "#264F78",
                TerminalBackground = "#1E1E1E",
                StatusBarBackground = "#007ACC",
                StatusBarForeground = "#FFFFFF",
                DiffAddedBackground = "#1E3A1E",
                DiffDeletedBackground = "#3A1E1E",
                DiffAddedForeground = "#4EC94E",
                DiffDeletedForeground = "#F14C4C",
                ClaudeActiveColor = "#007ACC",
                ClaudeWaitingColor = "#CCA700",
                ClaudeInactiveColor = "Transparent",
                SplitterColor = "#3E3E3E"
            },

            // Light
            new ThemeDefinition
            {
                Name = "Light",
                IsBuiltIn = true,
                EditorBackground = "#FFFFFF",
                PanelBackground = "#F3F3F3",
                TabBarBackground = "#DDDDDD",
                Foreground = "#1E1E1E",
                AccentColor = "#007ACC",
                SelectionColor = "#ADD6FF",
                TerminalBackground = "#FFFFFF",
                StatusBarBackground = "#007ACC",
                StatusBarForeground = "#FFFFFF",
                DiffAddedBackground = "#E6FFE6",
                DiffDeletedBackground = "#FFE6E6",
                DiffAddedForeground = "#22863A",
                DiffDeletedForeground = "#CB2431",
                ClaudeActiveColor = "#007ACC",
                ClaudeWaitingColor = "#CCA700",
                ClaudeInactiveColor = "Transparent",
                SplitterColor = "#CCCCCC"
            },

            // Monokai
            new ThemeDefinition
            {
                Name = "Monokai",
                IsBuiltIn = true,
                EditorBackground = "#272822",
                PanelBackground = "#1E1F1C",
                TabBarBackground = "#3E3D32",
                Foreground = "#F8F8F2",
                AccentColor = "#A6E22E",
                SelectionColor = "#49483E",
                TerminalBackground = "#272822",
                StatusBarBackground = "#A6E22E",
                StatusBarForeground = "#272822",
                DiffAddedBackground = "#2E3D28",
                DiffDeletedBackground = "#3D2828",
                DiffAddedForeground = "#A6E22E",
                DiffDeletedForeground = "#F92672",
                ClaudeActiveColor = "#A6E22E",
                ClaudeWaitingColor = "#E6DB74",
                ClaudeInactiveColor = "Transparent",
                SplitterColor = "#3E3D32"
            },

            // Dracula
            new ThemeDefinition
            {
                Name = "Dracula",
                IsBuiltIn = true,
                EditorBackground = "#282A36",
                PanelBackground = "#21222C",
                TabBarBackground = "#343746",
                Foreground = "#F8F8F2",
                AccentColor = "#BD93F9",
                SelectionColor = "#44475A",
                TerminalBackground = "#282A36",
                StatusBarBackground = "#BD93F9",
                StatusBarForeground = "#282A36",
                DiffAddedBackground = "#2A3D2A",
                DiffDeletedBackground = "#3D2A2A",
                DiffAddedForeground = "#50FA7B",
                DiffDeletedForeground = "#FF5555",
                ClaudeActiveColor = "#BD93F9",
                ClaudeWaitingColor = "#F1FA8C",
                ClaudeInactiveColor = "Transparent",
                SplitterColor = "#44475A"
            },

            // Nord
            new ThemeDefinition
            {
                Name = "Nord",
                IsBuiltIn = true,
                EditorBackground = "#2E3440",
                PanelBackground = "#3B4252",
                TabBarBackground = "#434C5E",
                Foreground = "#ECEFF4",
                AccentColor = "#88C0D0",
                SelectionColor = "#4C566A",
                TerminalBackground = "#2E3440",
                StatusBarBackground = "#88C0D0",
                StatusBarForeground = "#2E3440",
                DiffAddedBackground = "#2E3D35",
                DiffDeletedBackground = "#3D2E35",
                DiffAddedForeground = "#A3BE8C",
                DiffDeletedForeground = "#BF616A",
                ClaudeActiveColor = "#88C0D0",
                ClaudeWaitingColor = "#EBCB8B",
                ClaudeInactiveColor = "Transparent",
                SplitterColor = "#4C566A"
            },

            // Solarized Dark
            new ThemeDefinition
            {
                Name = "Solarized Dark",
                IsBuiltIn = true,
                EditorBackground = "#002B36",
                PanelBackground = "#073642",
                TabBarBackground = "#094959",
                Foreground = "#839496",
                AccentColor = "#268BD2",
                SelectionColor = "#073642",
                TerminalBackground = "#002B36",
                StatusBarBackground = "#268BD2",
                StatusBarForeground = "#FDF6E3",
                DiffAddedBackground = "#1A3D2A",
                DiffDeletedBackground = "#3D1A1A",
                DiffAddedForeground = "#859900",
                DiffDeletedForeground = "#DC322F",
                ClaudeActiveColor = "#268BD2",
                ClaudeWaitingColor = "#B58900",
                ClaudeInactiveColor = "Transparent",
                SplitterColor = "#094959"
            },

            // Solarized Light
            new ThemeDefinition
            {
                Name = "Solarized Light",
                IsBuiltIn = true,
                EditorBackground = "#FDF6E3",
                PanelBackground = "#EEE8D5",
                TabBarBackground = "#DDD6C3",
                Foreground = "#657B83",
                AccentColor = "#268BD2",
                SelectionColor = "#EEE8D5",
                TerminalBackground = "#FDF6E3",
                StatusBarBackground = "#268BD2",
                StatusBarForeground = "#FDF6E3",
                DiffAddedBackground = "#E6F0E6",
                DiffDeletedBackground = "#F0E6E6",
                DiffAddedForeground = "#859900",
                DiffDeletedForeground = "#DC322F",
                ClaudeActiveColor = "#268BD2",
                ClaudeWaitingColor = "#B58900",
                ClaudeInactiveColor = "Transparent",
                SplitterColor = "#CCC5B3"
            },

            // GitHub Dark
            new ThemeDefinition
            {
                Name = "GitHub Dark",
                IsBuiltIn = true,
                EditorBackground = "#0D1117",
                PanelBackground = "#161B22",
                TabBarBackground = "#21262D",
                Foreground = "#C9D1D9",
                AccentColor = "#58A6FF",
                SelectionColor = "#264F78",
                TerminalBackground = "#0D1117",
                StatusBarBackground = "#58A6FF",
                StatusBarForeground = "#0D1117",
                DiffAddedBackground = "#1B3D2A",
                DiffDeletedBackground = "#3D1B1B",
                DiffAddedForeground = "#3FB950",
                DiffDeletedForeground = "#F85149",
                ClaudeActiveColor = "#58A6FF",
                ClaudeWaitingColor = "#D29922",
                ClaudeInactiveColor = "Transparent",
                SplitterColor = "#30363D"
            },

            // One Dark
            new ThemeDefinition
            {
                Name = "One Dark",
                IsBuiltIn = true,
                EditorBackground = "#282C34",
                PanelBackground = "#21252B",
                TabBarBackground = "#2C313A",
                Foreground = "#ABB2BF",
                AccentColor = "#61AFEF",
                SelectionColor = "#3E4451",
                TerminalBackground = "#282C34",
                StatusBarBackground = "#61AFEF",
                StatusBarForeground = "#282C34",
                DiffAddedBackground = "#2A3D2A",
                DiffDeletedBackground = "#3D2A2A",
                DiffAddedForeground = "#98C379",
                DiffDeletedForeground = "#E06C75",
                ClaudeActiveColor = "#61AFEF",
                ClaudeWaitingColor = "#E5C07B",
                ClaudeInactiveColor = "Transparent",
                SplitterColor = "#3B4048"
            },

            // High Contrast
            new ThemeDefinition
            {
                Name = "High Contrast",
                IsBuiltIn = true,
                EditorBackground = "#000000",
                PanelBackground = "#000000",
                TabBarBackground = "#1A1A1A",
                Foreground = "#FFFFFF",
                AccentColor = "#00FFFF",
                SelectionColor = "#0000FF",
                TerminalBackground = "#000000",
                StatusBarBackground = "#00FFFF",
                StatusBarForeground = "#000000",
                DiffAddedBackground = "#003300",
                DiffDeletedBackground = "#330000",
                DiffAddedForeground = "#00FF00",
                DiffDeletedForeground = "#FF0000",
                ClaudeActiveColor = "#00FFFF",
                ClaudeWaitingColor = "#FFFF00",
                ClaudeInactiveColor = "Transparent",
                SplitterColor = "#FFFFFF"
            }
        };
    }
}
