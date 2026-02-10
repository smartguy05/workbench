# Services Layer

The `Workbench.Services` project implements all service interfaces from Core. It handles platform differences, file I/O, Git operations, and diagnostics.

## Service Implementations

### SettingsService

**Interface:** `ISettingsService`
**Location:** `src/Workbench.Services/SettingsService.cs`

Persists application settings to JSON.

**Features:**
- Atomic writes via temp file + move pattern
- Cross-platform paths:
  - Windows: `%APPDATA%/Workbench/settings.json`
  - Linux: `~/.config/workbench/settings.json`
- CamelCase JSON naming policy
- `SettingsChanged` event for reactive updates

### FileSystemService

**Interface:** `IFileSystemService`
**Location:** `src/Workbench.Services/FileSystemService.cs`

Provides all file and directory operations.

**Features:**
- Recursive tree building with hidden pattern filtering
- Directory-first, alphabetically-sorted listing
- Lazy loading support via `GetDirectoryChildren()`
- Handles `UnauthorizedAccessException` gracefully

**Key Methods:**
```csharp
FileNode GetDirectoryTree(string path, IEnumerable<string>? hiddenPatterns)
IEnumerable<FileNode> GetDirectoryChildren(string path, IEnumerable<string>? hiddenPatterns)
Task<string> ReadFileAsync(string path, CancellationToken ct)
Task WriteFileAsync(string path, string content, CancellationToken ct)
Task<long> GetFileSizeAsync(string path)
```

### GitService

**Interface:** `IGitService`
**Location:** `src/Workbench.Services/GitService.cs`
**Dependency:** LibGit2Sharp

Provides Git repository operations.

**Features:**
- Repository detection via `Repository.Discover()`
- Combined staged + unstaged status
- Diff parsing with hunk extraction
- Stage/unstage/discard operations

**Key Methods:**
```csharp
bool IsGitRepository(string path)
string? GetBranchName(string path)
IReadOnlyList<GitFileStatus> GetStatus(string path)
GitDiffResult? GetDiff(string repositoryPath, string filePath)
void Stage(string repositoryPath, string filePath)
void Unstage(string repositoryPath, string filePath)
void DiscardChanges(string repositoryPath, string filePath)
```

### FileWatcherService

**Interface:** `IFileWatcherService`
**Location:** `src/Workbench.Services/FileWatcherService.cs`

Monitors file system changes with debouncing.

**Features:**
- 300ms debounce interval (configurable)
- Per-file debounce via `ConcurrentDictionary<string, Timer>`
- Hidden pattern filtering
- Proper cleanup on `StopWatching()`

**Events:**
```csharp
event EventHandler<FileChangedEventArgs>? FileChanged;
```

### SearchService

**Interface:** `ISearchService`
**Location:** `src/Workbench.Services/SearchService.cs`

Full-text search with regex support.

**Features:**
- 2-second regex timeout (ReDoS protection)
- Binary file detection (scans first 8KB for null bytes)
- 1MB file size limit
- Glob pattern filtering via `GlobMatcher`
- Progress reporting
- Cancellation support

**Security:**
```csharp
// Regex timeout prevents catastrophic backtracking
var regex = new Regex(pattern, options, TimeSpan.FromSeconds(2));
```

### ThemeService

**Interface:** `IThemeService`
**Location:** `src/Workbench.Services/ThemeService.cs`

Manages application themes.

**Built-in Themes (10):**
- Dark (default)
- Light
- Monokai
- Dracula
- Nord
- Solarized Dark
- Solarized Light
- GitHub Dark
- One Dark
- High Contrast

**Features:**
- Custom theme save/load as JSON
- Theme deletion protection for built-in themes
- `ThemeChanged` event for reactive UI updates

### ClaudeCodeDetector

**Interface:** `IClaudeCodeDetector`
**Location:** `src/Workbench.Services/ClaudeCodeDetector.cs`

Monitors for Claude Code CLI process.

**Features:**
- Polls process tree every 2.5 seconds
- Three-state detection: Inactive, Active, Waiting
- Platform-specific parent PID lookup:
  - Linux: Parses `/proc/{pid}/stat`
  - Windows: Returns 0 (handled by Terminal layer)
- Cycle detection prevents infinite loops

## Diagnostics Providers

The diagnostics system uses a **Provider Pattern** for extensibility.

### DiagnosticsAggregator

**Interface:** `IDiagnosticsAggregator`

Combines results from all registered providers:
```csharp
public async Task<IReadOnlyList<DiagnosticEntry>> AnalyzeAsync(string filePath, string content, CancellationToken ct)
{
    var results = new List<DiagnosticEntry>();
    foreach (var provider in _providers.Where(p => p.CanHandle(filePath)))
    {
        results.AddRange(await provider.AnalyzeAsync(filePath, content, ct));
    }
    return results;
}
```

### JsonDiagnosticsProvider

- **Handles:** `.json` files
- **Detects:** JSON syntax errors with line/column

### XmlDiagnosticsProvider

- **Handles:** `.xml`, `.axaml`, `.xaml`, `.csproj`, `.props`, `.targets`, `.config`
- **Detects:** XML parsing errors with line/column

### TodoDiagnosticsProvider

- **Handles:** All files
- **Detects:** TODO (Hint), FIXME (Warning), HACK (Warning)
- Case-insensitive matching

## Utility Classes

### PlatformHelper

```csharp
public static class PlatformHelper
{
    public static bool IsWindows => RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
    public static bool IsLinux => RuntimeInformation.IsOSPlatform(OSPlatform.Linux);

    public static string GetSettingsDirectory() { ... }
    public static string GetSettingsFilePath() { ... }
}
```

### GlobMatcher

Provides glob pattern matching for search filtering:
```csharp
public static bool IsMatch(string path, string pattern)
```

## Error Handling Philosophy

All services follow **graceful degradation**:
- Git operations return empty/null on errors
- File operations catch `IOException`, `UnauthorizedAccessException`
- Diagnostics failures are silently swallowed (non-critical)

## Related Documentation

- [Architecture Overview](./overview.md)
- [Core Interfaces](./core-models.md)
- [Testing Guide](../development/testing.md)
