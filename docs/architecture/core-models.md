# Core Models & Interfaces

The `Workbench.Core` project contains all domain models, service interfaces, enums, and events. It has **zero external dependencies**, making it the foundation that all other projects reference.

## Models

Located in `src/Workbench.Core/Models/`:

| Model | Purpose |
|-------|---------|
| `AppSettings` | Persisted application configuration (window layout, theme, hidden patterns, preferred shell) |
| `FileNode` | Tree structure for file explorer (name, path, isDirectory, children) |
| `GitFileStatus` | Git file metadata (path, status kind, staged flag) |
| `GitDiffResult` | Complete diff with collection of hunks |
| `DiffHunk` | Single diff hunk with header and lines |
| `DiffLine` | Individual line in a diff (added, removed, context) |
| `DiagnosticEntry` | Linter message (file, line, column, severity, source) |
| `SearchResult` | Single search match with line number and context |
| `SearchResultGroup` | Group of results for one file |
| `ThemeDefinition` | Complete color palette for UI themes |
| `TerminalSessionInfo` | Terminal metadata (ID, title, working directory, PID) |

### Key Model: AppSettings

```csharp
public class AppSettings
{
    public int WindowX { get; set; }
    public int WindowY { get; set; }
    public int WindowWidth { get; set; } = 1280;
    public int WindowHeight { get; set; } = 720;
    public string Theme { get; set; } = "Dark";
    public List<string> OpenProjectPaths { get; set; } = new();
    public int ActiveProjectIndex { get; set; }
    public bool IsFileExplorerVisible { get; set; } = true;
    public bool IsTerminalPanelVisible { get; set; } = true;
    public bool IsGitPanelVisible { get; set; } = false;
    public List<string> HiddenPatterns { get; set; } = new() { ".git", "node_modules", "bin", "obj" };
    public string? PreferredShell { get; set; }
}
```

### Key Model: ThemeDefinition

```csharp
public class ThemeDefinition
{
    public string Name { get; set; }
    public bool IsBuiltIn { get; set; }

    // Editor colors
    public string EditorBackground { get; set; }
    public string EditorForeground { get; set; }
    public string LineNumberColor { get; set; }

    // Panel colors
    public string PanelBackground { get; set; }
    public string TabBarBackground { get; set; }

    // Syntax highlighting
    public string SyntaxKeyword { get; set; }
    public string SyntaxString { get; set; }
    public string SyntaxComment { get; set; }
    public string SyntaxNumber { get; set; }
    public string SyntaxType { get; set; }
    public string SyntaxMethod { get; set; }

    // Git diff colors
    public string DiffAddedBackground { get; set; }
    public string DiffDeletedBackground { get; set; }

    // Claude Code status
    public string ClaudeActiveColor { get; set; }
    public string ClaudeWaitingColor { get; set; }

    public ThemeDefinition Clone() { ... }
}
```

## Interfaces

Located in `src/Workbench.Core/Interfaces/`:

| Interface | Responsibility | Implementation |
|-----------|---------------|----------------|
| `ISettingsService` | Load/save settings, notify changes | SettingsService |
| `IFileSystemService` | Directory tree, file I/O operations | FileSystemService |
| `IGitService` | Git status, diff, stage/unstage | GitService |
| `IFileWatcherService` | Debounced file change monitoring | FileWatcherService |
| `ISearchService` | Async text/regex search | SearchService |
| `ITerminalService` | PTY management | PtyTerminalService |
| `IDiagnosticsProvider` | Single diagnostic analyzer | JsonDiagnosticsProvider, etc. |
| `IDiagnosticsAggregator` | Combines multiple providers | DiagnosticsAggregator |
| `IClaudeCodeDetector` | Claude Code process monitoring | ClaudeCodeDetector |
| `IShellDetector` | Platform shell detection | ShellDetector |
| `IThemeService` | Theme management | ThemeService |

### Key Interface: IFileSystemService

```csharp
public interface IFileSystemService
{
    FileNode GetDirectoryTree(string path, IEnumerable<string>? hiddenPatterns = null);
    IEnumerable<FileNode> GetDirectoryChildren(string path, IEnumerable<string>? hiddenPatterns = null);
    Task<string> ReadFileAsync(string path, CancellationToken ct = default);
    Task WriteFileAsync(string path, string content, CancellationToken ct = default);
    Task<long> GetFileSizeAsync(string path);
    void CreateDirectory(string path);
    void CreateFile(string path);
    void Delete(string path);
    void Rename(string oldPath, string newPath);
    bool FileExists(string path);
    bool DirectoryExists(string path);
}
```

### Key Interface: ITerminalService

```csharp
public interface ITerminalService : IDisposable
{
    int ProcessId { get; }
    bool IsRunning { get; }

    void Start(string workingDirectory, string shellPath, int rows, int cols);
    void Write(byte[] data);
    void Resize(int rows, int cols);
    void Kill();

    event EventHandler<byte[]> OutputReceived;
    event EventHandler<int> ProcessExited;
}
```

### Key Interface: IDiagnosticsProvider

```csharp
public interface IDiagnosticsProvider
{
    bool CanHandle(string filePath);
    Task<IReadOnlyList<DiagnosticEntry>> AnalyzeAsync(string filePath, string content, CancellationToken ct = default);
}
```

## Enums

Located in `src/Workbench.Core/Enums/`:

| Enum | Values |
|------|--------|
| `ClaudeCodeStatus` | `Inactive`, `Active`, `Waiting` |
| `DiagnosticSeverity` | `Error`, `Warning`, `Information`, `Hint` |
| `FileChangeKind` | `Created`, `Modified`, `Deleted`, `Renamed` |
| `GitFileStatusKind` | `Modified`, `Added`, `Deleted`, `Untracked`, `Renamed`, `Copied` |
| `DiffLineType` | `Context`, `Added`, `Deleted`, `Header` |
| `SplitOrientation` | `Horizontal`, `Vertical` |

## Events

Located in `src/Workbench.Core/Events/`:

```csharp
public class FileChangedEventArgs : EventArgs
{
    public string FullPath { get; }
    public FileChangeKind ChangeType { get; }
    public string? OldFullPath { get; }  // For renames
}
```

## Related Documentation

- [Architecture Overview](./overview.md)
- [Services Implementation](./services.md)
- [ViewModels Layer](./viewmodels.md)
