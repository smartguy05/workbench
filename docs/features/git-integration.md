# Git Integration

The Git panel provides repository status, file staging, and diff viewing.

## Repository Detection

Git features are automatically enabled when opening a folder that is (or is inside) a Git repository.

**Detection Method:**
- Uses `Repository.Discover()` from LibGit2Sharp
- Walks up directory tree looking for `.git` folder

## Status Panel

### Branch Display

Current branch name is shown at the top of the Git panel.

### Changed Files

Files are grouped into two categories:

| Category | Description |
|----------|-------------|
| **Staged Changes** | Files added to the index (will be committed) |
| **Unstaged Changes** | Modified/untracked files not yet staged |

### Status Indicators

Each file shows its status:

| Indicator | Status | Description |
|-----------|--------|-------------|
| **M** | Modified | File has changes |
| **A** | Added | New file (staged only) |
| **D** | Deleted | File removed |
| **U** | Untracked | New file not in Git |
| **R** | Renamed | File was renamed |
| **C** | Copied | File was copied |

## File Operations

### Stage

Click the `+` button next to an unstaged file to stage it.

**Effect:**
- File moves from "Unstaged Changes" to "Staged Changes"
- File will be included in next commit

### Unstage

Click the `-` button next to a staged file to unstage it.

**Effect:**
- File moves from "Staged Changes" to "Unstaged Changes"
- File will not be included in next commit

### Discard Changes

Click the `×` button to discard changes and restore the file.

**Warning:** This permanently discards your changes. Use with caution.

**Effect:**
- File content reverts to last committed version
- Changes cannot be recovered

## Diff Viewer

Click a file to view its diff.

### Diff Display

```diff
@@ -10,6 +10,7 @@ namespace Workbench.Services
 {
     private readonly ILogger _logger;
+    private readonly ICache _cache;

     public MyService(ILogger logger)
     {
```

### Color Coding

| Color | Meaning |
|-------|---------|
| **Green** | Added lines |
| **Red** | Deleted lines |
| **Gray** | Context (unchanged) |

### Hunks

Diffs are organized into "hunks" - contiguous blocks of changes with surrounding context.

Each hunk shows:
- Header with line numbers (`@@ -10,6 +10,7 @@`)
- Context lines before and after changes
- Added and deleted lines

## Auto-Refresh

Git status updates automatically when:

- Files are created, modified, or deleted
- Files are staged or unstaged
- External Git operations occur

**Debouncing:** 300ms debounce prevents excessive refreshes during rapid file changes (e.g., Claude Code editing multiple files).

## File Explorer Integration

Git status is also shown in the File Explorer tree:

- Modified files show `M` indicator
- New files show `U` (untracked) or `A` (staged)
- Status colors match theme accent

## Implementation Notes

### GitService

**Dependency:** LibGit2Sharp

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

### GitPanelViewModel

**Key Properties:**
```csharp
string? BranchName
string? RootPath
bool IsGitRepository
ObservableCollection<GitFileStatusViewModel> StagedChanges
ObservableCollection<GitFileStatusViewModel> UnstagedChanges
```

**Key Commands:**
```csharp
[RelayCommand]
private void StageFile(GitFileStatusViewModel file) { ... }

[RelayCommand]
private void UnstageFile(GitFileStatusViewModel file) { ... }

[RelayCommand]
private void DiscardChanges(GitFileStatusViewModel file) { ... }
```

## Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `Ctrl+Shift+G` | Toggle Git panel |

## Limitations

Current implementation is focused on **viewing** Git status:

- No commit functionality (use terminal or external tool)
- No push/pull (use terminal)
- No branch management (use terminal)
- No merge conflict resolution

These features are designed for future extensibility.

## Related Documentation

- [Architecture: Services](../architecture/services.md)
- [Architecture: ViewModels](../architecture/viewmodels.md)
- [File Explorer](./file-explorer.md)
