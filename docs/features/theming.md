# Theming

Workbench supports multiple color themes with the ability to create custom themes.

## Built-in Themes

10 themes are available out of the box:

| Theme | Style | Description |
|-------|-------|-------------|
| **Dark** | Dark | Default VS Code-like dark theme |
| **Light** | Light | Clean light theme |
| **Monokai** | Dark | Classic Monokai colors |
| **Dracula** | Dark | Popular Dracula palette |
| **Nord** | Dark | Arctic, north-bluish colors |
| **Solarized Dark** | Dark | Ethan Schoonover's dark variant |
| **Solarized Light** | Light | Ethan Schoonover's light variant |
| **GitHub Dark** | Dark | GitHub's dark mode colors |
| **One Dark** | Dark | Atom One Dark theme |
| **High Contrast** | Dark | High visibility theme |

## Changing Themes

1. Open the **View** menu
2. Select **Themes**
3. Click desired theme

The theme changes immediately and is persisted across sessions.

## Theme Colors

Each theme defines the following color categories:

### Editor Colors

| Property | Usage |
|----------|-------|
| `EditorBackground` | Code editor background |
| `EditorForeground` | Default text color |
| `LineNumberColor` | Line number gutter |

### Panel Colors

| Property | Usage |
|----------|-------|
| `PanelBackground` | Side panels, dialogs |
| `TabBarBackground` | Tab strip background |
| `SplitterColor` | Panel dividers |

### Syntax Highlighting

| Property | Usage |
|----------|-------|
| `SyntaxKeyword` | Language keywords (if, class, etc.) |
| `SyntaxString` | String literals |
| `SyntaxComment` | Comments |
| `SyntaxNumber` | Numeric literals |
| `SyntaxType` | Type/class names |
| `SyntaxMethod` | Method calls |

### Status Bar

| Property | Usage |
|----------|-------|
| `StatusBarBackground` | Bottom status bar |
| `StatusBarForeground` | Status bar text |

### Git Diff

| Property | Usage |
|----------|-------|
| `DiffAddedBackground` | Added line background |
| `DiffDeletedBackground` | Deleted line background |
| `DiffAddedForeground` | Added line text |
| `DiffDeletedForeground` | Deleted line text |

### Claude Code Status

| Property | Usage |
|----------|-------|
| `ClaudeActiveColor` | Border when Claude is processing |
| `ClaudeWaitingColor` | Border when Claude is waiting |
| `ClaudeInactiveColor` | Border when Claude not running |

### UI Elements

| Property | Usage |
|----------|-------|
| `AccentColor` | Highlights, selections, focus |
| `SelectionColor` | Text selection background |
| `ForegroundColor` | General text |

## Custom Themes

### Creating a Custom Theme

1. Start with an existing theme as a base
2. Modify colors as desired
3. Save with a unique name

### Theme File Location

Custom themes are stored as JSON:

- **Windows:** `%APPDATA%/Workbench/themes/`
- **Linux:** `~/.config/workbench/themes/`

### Theme File Format

```json
{
  "Name": "My Custom Theme",
  "IsBuiltIn": false,
  "EditorBackground": "#1E1E1E",
  "EditorForeground": "#D4D4D4",
  "PanelBackground": "#252526",
  "TabBarBackground": "#333333",
  "SyntaxKeyword": "#569CD6",
  "SyntaxString": "#CE9178",
  "SyntaxComment": "#6A9955",
  "SyntaxNumber": "#B5CEA8",
  "SyntaxType": "#4EC9B0",
  "SyntaxMethod": "#DCDCAA",
  "StatusBarBackground": "#007ACC",
  "StatusBarForeground": "#FFFFFF",
  "DiffAddedBackground": "#1E3A1E",
  "DiffDeletedBackground": "#3A1E1E",
  "ClaudeActiveColor": "#007ACC",
  "ClaudeWaitingColor": "#CCA700",
  "ClaudeInactiveColor": "Transparent",
  "AccentColor": "#007ACC",
  "SelectionColor": "#264F78",
  "SplitterColor": "#3E3E3E"
}
```

### Deleting Custom Themes

Custom themes can be deleted from the Themes menu. Built-in themes cannot be deleted.

## Implementation

### ThemeService

Manages theme loading, saving, and switching:

```csharp
public interface IThemeService
{
    ThemeDefinition? CurrentTheme { get; }
    IReadOnlyList<ThemeDefinition> GetAvailableThemes();
    ThemeDefinition? GetTheme(string name);
    void ApplyTheme(string name);
    Task SaveCustomThemeAsync(ThemeDefinition theme);
    void DeleteCustomTheme(string name);
    event EventHandler<ThemeDefinition>? ThemeChanged;
}
```

### Runtime Switching

Themes are applied by regenerating the Avalonia ResourceDictionary:

```csharp
private void OnThemeChanged(ThemeDefinition theme)
{
    var resources = ThemeResourceGenerator.Generate(theme);
    Application.Current.Resources.MergedDictionaries.Clear();
    Application.Current.Resources.MergedDictionaries.Add(resources);
}
```

## Related Documentation

- [Architecture: Services](../architecture/services.md)
- [Architecture: App Layer](../architecture/app-layer.md)
- [Editor Features](./editor.md)
