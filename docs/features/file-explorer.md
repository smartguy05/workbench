# File Explorer

The file explorer provides a tree view of your project directory with filtering, lazy loading, and Git status indicators.

## Tree View

### Navigation

- **Single-click directory** - Expand/collapse
- **Double-click file** - Open in editor
- **Expand arrow** - Expand/collapse directory

### Sorting

Files and directories are sorted:
1. Directories first
2. Alphabetically within each group

## Filtering

### Search Filter

Type in the filter box to search for files by name.

**Behavior:**
- Filters recursively through all directories
- Parent directories are shown if any child matches
- Filter is case-insensitive
- Clears instantly when filter text is emptied

### Hidden Files Toggle

Click the `.*` button to toggle visibility of hidden files and directories.

**Default Hidden Patterns:**
- `.git`
- `node_modules`
- `bin`
- `obj`
- `.vs`
- `.idea`

## Lazy Loading

Large directories load children on-demand:

1. Initial load fetches shallow directory structure
2. Directories show expand arrow if they have children
3. Expanding triggers child loading
4. Loading indicator shown during fetch

**Benefits:**
- Fast initial load (only top-level entries)
- Memory efficient (only loaded directories in memory)
- Supports very large project structures

## Git Status Indicators

When a project has Git, file status is shown:

| Indicator | Status |
|-----------|--------|
| **M** | Modified |
| **A** | Added (staged) |
| **D** | Deleted |
| **U** | Untracked |
| **R** | Renamed |
| **C** | Copied |

**Display:**
- Indicator appears after filename
- Color matches accent theme color

## Auto-Refresh

File changes are detected automatically:

- 300ms debounce prevents rapid refreshes
- Only affected branches of tree are updated
- Git status is refreshed after file changes

**Detected Events:**
- File/directory created
- File/directory modified
- File/directory deleted
- File/directory renamed

## Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `Ctrl+B` | Toggle file explorer panel |
| `Ctrl+O` | Open folder dialog |

## Implementation Notes

### FileExplorerViewModel

**Key Properties:**
```csharp
ObservableCollection<FileNodeViewModel> RootNodes       // Full tree
ObservableCollection<FileNodeViewModel> FilteredRootNodes // Filtered view
string FilterText                                        // Search query
bool ShowHiddenFiles                                     // Hidden toggle
```

**Key Events:**
```csharp
event EventHandler<string>? FileSelected  // Fires on double-click
```

### FileNodeViewModel

**Key Properties:**
```csharp
string Name
string FullPath
bool IsDirectory
bool IsExpanded
bool HasChildren
bool IsChildrenLoaded
string? GitStatusIndicator
ObservableCollection<FileNodeViewModel> Children
```

**Key Events:**
```csharp
event EventHandler? ExpandRequested  // Triggers lazy load
```

## Related Documentation

- [Architecture: ViewModels](../architecture/viewmodels.md)
- [Architecture: Services](../architecture/services.md)
- [Git Integration](./git-integration.md)
