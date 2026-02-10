using Avalonia.Controls;
using Avalonia.Media;
using Workbench.Core.Models;

namespace Workbench.App;

/// <summary>
/// Generates Avalonia ResourceDictionary from ThemeDefinition.
/// </summary>
public static class ThemeResourceGenerator
{
    public static ResourceDictionary CreateResourceDictionary(ThemeDefinition theme)
    {
        var resources = new ResourceDictionary();

        // Colors
        resources["EditorBackground"] = ParseColor(theme.EditorBackground);
        resources["PanelBackground"] = ParseColor(theme.PanelBackground);
        resources["TabBarBackground"] = ParseColor(theme.TabBarBackground);
        resources["Foreground"] = ParseColor(theme.Foreground);
        resources["AccentColor"] = ParseColor(theme.AccentColor);
        resources["SelectionColor"] = ParseColor(theme.SelectionColor);
        resources["TerminalBackground"] = ParseColor(theme.TerminalBackground);
        resources["StatusBarBackground"] = ParseColor(theme.StatusBarBackground);
        resources["StatusBarForeground"] = ParseColor(theme.StatusBarForeground);
        resources["DiffAddedBackground"] = ParseColor(theme.DiffAddedBackground);
        resources["DiffDeletedBackground"] = ParseColor(theme.DiffDeletedBackground);
        resources["DiffAddedForeground"] = ParseColor(theme.DiffAddedForeground);
        resources["DiffDeletedForeground"] = ParseColor(theme.DiffDeletedForeground);
        resources["ClaudeActiveColor"] = ParseColor(theme.ClaudeActiveColor);
        resources["ClaudeWaitingColor"] = ParseColor(theme.ClaudeWaitingColor);
        resources["ClaudeInactiveColor"] = ParseColor(theme.ClaudeInactiveColor);
        resources["SplitterColor"] = ParseColor(theme.SplitterColor);

        // Brushes
        resources["EditorBackgroundBrush"] = new SolidColorBrush(ParseColor(theme.EditorBackground));
        resources["PanelBackgroundBrush"] = new SolidColorBrush(ParseColor(theme.PanelBackground));
        resources["TabBarBackgroundBrush"] = new SolidColorBrush(ParseColor(theme.TabBarBackground));
        resources["ForegroundBrush"] = new SolidColorBrush(ParseColor(theme.Foreground));
        resources["AccentBrush"] = new SolidColorBrush(ParseColor(theme.AccentColor));
        resources["SelectionBrush"] = new SolidColorBrush(ParseColor(theme.SelectionColor));
        resources["StatusBarBackgroundBrush"] = new SolidColorBrush(ParseColor(theme.StatusBarBackground));
        resources["StatusBarForegroundBrush"] = new SolidColorBrush(ParseColor(theme.StatusBarForeground));
        resources["SplitterBrush"] = new SolidColorBrush(ParseColor(theme.SplitterColor));

        return resources;
    }

    private static Color ParseColor(string colorStr)
    {
        if (string.Equals(colorStr, "Transparent", StringComparison.OrdinalIgnoreCase))
            return Colors.Transparent;

        if (Color.TryParse(colorStr, out var color))
            return color;

        return Colors.Magenta; // Obvious fallback for debugging
    }
}
