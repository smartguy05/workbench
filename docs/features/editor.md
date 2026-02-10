# Editor Features

The code editor provides syntax highlighting, tab management, markdown preview, image preview, and diagnostics.

## Tab Management

### Opening Files

Double-click a file in the File Explorer to open it in the editor.

**Behavior:**
- If file is already open, activates existing tab
- Large files (>1MB) open with reduced features
- Inaccessible files (permissions, reserved names) show error

### Tab States

| State | Indicator | Description |
|-------|-----------|-------------|
| Clean | No indicator | Content matches saved version |
| Dirty | `*` after filename | Unsaved changes |
| Active | Highlighted background | Currently selected tab |

### Tab Actions

- **Click** - Activate tab
- **Middle-click** - Close tab
- **Close button (×)** - Close tab
- **Hover** - Shows full file path tooltip

## Syntax Highlighting

### Supported Languages

The editor detects language by file extension and applies appropriate highlighting:

| Category | Extensions |
|----------|------------|
| C# | `.cs` |
| JavaScript/TypeScript | `.js`, `.ts`, `.jsx`, `.tsx` |
| Python | `.py` |
| JSON | `.json` |
| XML/XAML | `.xml`, `.axaml`, `.xaml`, `.html`, `.htm` |
| CSS | `.css`, `.scss`, `.less` |
| SQL | `.sql` |
| Shell | `.sh`, `.bash` |
| Go | `.go` |
| Rust | `.rs` |
| Java/Kotlin | `.java`, `.kt` |
| C/C++ | `.c`, `.cpp`, `.h`, `.hpp` |

### Highlighting Colors

| Element | Description | Default (Dark) |
|---------|-------------|----------------|
| Keyword | Language keywords | Blue `#569CD6` |
| String | String literals | Orange `#CE9178` |
| Comment | Comments | Green `#6A9955` |
| Number | Numeric literals | Light green `#B5CEA8` |
| Type | Class/interface names | Cyan `#4EC9B0` |
| Method | Method calls | Yellow `#DCDCAA` |

### C# Specific

- Generic type arguments inside `<...>` are highlighted as types
- Method calls (followed by `(` or `<`) are highlighted differently from types

## Markdown Preview

For `.md` and `.markdown` files, three view modes are available:

| Mode | Description |
|------|-------------|
| **Source** | Raw markdown text with monospace font |
| **Preview** | Rendered markdown (headings, lists, code, etc.) |
| **Split** | Side-by-side source and preview |

### Supported Markdown

- Headings (H1-H6)
- Paragraphs
- Code blocks (fenced ``` and inline)
- Block quotes
- Ordered and unordered lists
- Horizontal rules
- **Bold**, *italic*, `code`, [links](url)

## Image Preview

For image files (`.png`, `.jpg`, `.jpeg`, `.gif`, `.bmp`, `.ico`, `.webp`, `.svg`):

| Mode | Description |
|------|-------------|
| **Fit** | Scales to fit container |
| **100%** | Actual size with scrollbars |
| **Fill** | Fills container (may crop) |

## Diagnostics

The Problems panel shows issues detected in the current file.

### Diagnostic Sources

| Provider | File Types | Detects |
|----------|------------|---------|
| JSON | `.json` | Syntax errors |
| XML | `.xml`, `.axaml`, `.xaml`, `.csproj`, etc. | Syntax errors |
| TODO | All files | TODO (hint), FIXME (warning), HACK (warning) |

### Panel Display

Shows for each diagnostic:
- **Severity** - Error, Warning, Information, Hint
- **Line** - Line number
- **Message** - Description
- **Source** - Provider name

## Line Numbers

Line numbers are displayed in a gutter on the left side of the editor, matching the current theme colors.

## External File Changes

When a file is modified outside the application:
- Editor detects the change via FileWatcherService
- Tab is refreshed with new content
- Dirty state is preserved if there were unsaved changes

## Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `Ctrl+O` | Open folder |
| `Ctrl+B` | Toggle file explorer |

## Related Documentation

- [Architecture: ViewModels](../architecture/viewmodels.md)
- [Architecture: App Layer](../architecture/app-layer.md)
- [Theming](./theming.md)
