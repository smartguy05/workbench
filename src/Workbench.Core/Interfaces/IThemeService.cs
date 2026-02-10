using Workbench.Core.Models;

namespace Workbench.Core.Interfaces;

/// <summary>
/// Service for managing application themes.
/// </summary>
public interface IThemeService
{
    /// <summary>
    /// Gets the currently applied theme.
    /// </summary>
    ThemeDefinition CurrentTheme { get; }

    /// <summary>
    /// Gets all available themes (built-in and custom).
    /// </summary>
    IReadOnlyList<ThemeDefinition> GetAvailableThemes();

    /// <summary>
    /// Gets a theme by name.
    /// </summary>
    ThemeDefinition? GetTheme(string name);

    /// <summary>
    /// Applies a theme by name.
    /// </summary>
    void ApplyTheme(string name);

    /// <summary>
    /// Applies a theme definition directly.
    /// </summary>
    void ApplyTheme(ThemeDefinition theme);

    /// <summary>
    /// Saves a custom theme. If a theme with the same name exists, it is overwritten.
    /// </summary>
    Task SaveCustomThemeAsync(ThemeDefinition theme);

    /// <summary>
    /// Deletes a custom theme by name. Built-in themes cannot be deleted.
    /// </summary>
    Task<bool> DeleteCustomThemeAsync(string name);

    /// <summary>
    /// Raised when the theme changes.
    /// </summary>
    event EventHandler<ThemeDefinition>? ThemeChanged;
}
