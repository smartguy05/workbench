namespace Workbench.Core.Models;

/// <summary>
/// Defines all colors for a UI theme.
/// </summary>
public class ThemeDefinition
{
    public string Name { get; set; } = "Custom";
    public bool IsBuiltIn { get; set; }

    // Editor and main backgrounds
    public string EditorBackground { get; set; } = "#1E1E1E";
    public string PanelBackground { get; set; } = "#252526";
    public string TabBarBackground { get; set; } = "#333333";
    public string Foreground { get; set; } = "#D4D4D4";
    public string AccentColor { get; set; } = "#007ACC";
    public string SelectionColor { get; set; } = "#264F78";
    public string TerminalBackground { get; set; } = "#1E1E1E";

    // Status bar
    public string StatusBarBackground { get; set; } = "#007ACC";
    public string StatusBarForeground { get; set; } = "#FFFFFF";

    // Git colors
    public string DiffAddedBackground { get; set; } = "#1E3A1E";
    public string DiffDeletedBackground { get; set; } = "#3A1E1E";
    public string DiffAddedForeground { get; set; } = "#4EC94E";
    public string DiffDeletedForeground { get; set; } = "#F14C4C";

    // Claude Code border colors
    public string ClaudeActiveColor { get; set; } = "#007ACC";
    public string ClaudeWaitingColor { get; set; } = "#CCA700";
    public string ClaudeInactiveColor { get; set; } = "Transparent";

    // Splitter
    public string SplitterColor { get; set; } = "#3E3E3E";

    /// <summary>
    /// Creates a deep copy of this theme definition.
    /// </summary>
    public ThemeDefinition Clone()
    {
        return new ThemeDefinition
        {
            Name = Name,
            IsBuiltIn = false, // Clones are always custom
            EditorBackground = EditorBackground,
            PanelBackground = PanelBackground,
            TabBarBackground = TabBarBackground,
            Foreground = Foreground,
            AccentColor = AccentColor,
            SelectionColor = SelectionColor,
            TerminalBackground = TerminalBackground,
            StatusBarBackground = StatusBarBackground,
            StatusBarForeground = StatusBarForeground,
            DiffAddedBackground = DiffAddedBackground,
            DiffDeletedBackground = DiffDeletedBackground,
            DiffAddedForeground = DiffAddedForeground,
            DiffDeletedForeground = DiffDeletedForeground,
            ClaudeActiveColor = ClaudeActiveColor,
            ClaudeWaitingColor = ClaudeWaitingColor,
            ClaudeInactiveColor = ClaudeInactiveColor,
            SplitterColor = SplitterColor
        };
    }
}
