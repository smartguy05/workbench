# ViewModels Layer

The `Workbench.ViewModels` project contains all business logic following the MVVM pattern with CommunityToolkit.Mvvm.

## ViewModel Hierarchy

```
MainWindowViewModel (ROOT)
├── StatusBarViewModel
└── Projects: ObservableCollection<ProjectTabViewModel>
    └── ProjectTabViewModel (per project)
        ├── FileExplorerViewModel
        │   └── RootNodes: ObservableCollection<FileNodeViewModel>
        │       └── Children (recursive)
        ├── EditorViewModel
        │   └── Tabs: ObservableCollection<EditorTabViewModel>
        ├── TerminalPanelViewModel
        │   └── Tabs: ObservableCollection<TerminalTabViewModel>
        │       └── RootSplit: TerminalSplitViewModel (recursive)
        │           └── TerminalSessionViewModel (leaf)
        ├── SearchPanelViewModel
        │   └── ResultGroups: ObservableCollection<SearchResultGroupViewModel>
        └── GitPanelViewModel
            ├── StagedChanges: ObservableCollection<GitFileStatusViewModel>
            └── UnstagedChanges: ObservableCollection<GitFileStatusViewModel>
```

## Core ViewModels

### MainWindowViewModel

**Role:** Application root, manages multiple projects and global state.

**Key Properties:**
- `Projects` - All open projects
- `ActiveProject` - Currently selected project
- `IsFileExplorerVisible`, `IsTerminalPanelVisible`, `IsGitPanelVisible`
- `StatusBar` - Status bar state

**Key Commands:**
- `OpenProjectCommand` - Opens folder as new project
- `CloseProjectCommand` - Closes project tab
- `SwitchProjectCommand` - Activates project tab
- `ToggleFileExplorerCommand`, `ToggleTerminalPanelCommand`, `ToggleGitPanelCommand`

**Session Management:**
```csharp
public async Task RestoreSession()  // Restores window state on launch
public async Task SaveSessionAsync() // Saves state on close
```

### ProjectTabViewModel

**Role:** Container for a single project's views.

**Composition:**
- Creates `FileExplorerViewModel`, `EditorViewModel`, `TerminalPanelViewModel`, `SearchPanelViewModel`, `GitPanelViewModel`
- Wires events between child ViewModels
- Manages terminal session factory

### EditorViewModel

**Role:** Tab-based file editor management.

**Key Properties:**
- `Tabs` - Open file tabs
- `ActiveTab` - Currently selected tab

**Key Methods:**
```csharp
public async Task OpenFileAsync(string filePath)
public async Task SaveActiveTabAsync()
public void CloseTab(EditorTabViewModel tab)
```

**Features:**
- Dirty state tracking
- Large file detection (>1MB)
- Diagnostics integration
- External file change reload

### EditorTabViewModel

**Role:** Single open file state.

**Key Properties:**
- `FilePath`, `FileName`, `Content`
- `IsDirty` - Unsaved changes
- `IsLargeFile` - Performance flag
- `DetectedLanguage` - Syntax highlighting hint
- `IsMarkdown`, `IsImage`, `IsCodeFile` - Content type
- `Diagnostics` - File problems

### FileExplorerViewModel

**Role:** Directory tree browser.

**Key Properties:**
- `RootNodes` - Complete tree
- `FilteredRootNodes` - Search-filtered tree
- `FilterText` - Search query
- `ShowHiddenFiles` - Toggle hidden visibility

**Key Events:**
- `FileSelected` - Fires when file is double-clicked

**Lazy Loading Pattern:**
```csharp
// FromShallowModel creates nodes with LoadingPlaceholder
node.ExpandRequested += (sender, _) => LoadChildren(sender as FileNodeViewModel);
```

### FileNodeViewModel

**Role:** Single file/directory in tree.

**Key Properties:**
- `Name`, `FullPath`, `IsDirectory`
- `IsExpanded`, `HasChildren`, `IsChildrenLoaded`
- `GitStatusIndicator` - M/A/D/U/R/C
- `Children` - Child nodes

**Key Events:**
- `ExpandRequested` - Triggers lazy load

## Terminal ViewModels

### TerminalPanelViewModel

**Role:** Container for terminal tabs.

**Key Events:**
- `CreateSessionRequested` - Signals need for new session

### TerminalTabViewModel

**Role:** Single terminal tab.

**Key Properties:**
- `Title` - Tab title (from OSC)
- `RootSplit` - Root of split tree

### TerminalSplitViewModel

**Role:** Recursive split tree node.

**Structure:**
- Leaf: Contains `Session` (TerminalSessionViewModel)
- Node: Contains `First`, `Second` with `Orientation`

**Key Methods:**
```csharp
public void SplitHorizontal() { ... }
public void SplitVertical() { ... }
public bool TryClose() { ... }
public IEnumerable<TerminalSessionViewModel> GetAllTerminals() { ... }
```

### TerminalSessionViewModel

**Role:** Single terminal process.

**Key Properties:**
- `SessionId`, `Title`
- `IsRunning`
- `ClaudeStatus` - Inactive/Active/Waiting

**Deferred Start Pattern:**
```csharp
public void DeferStart(string workingDirectory, string shellPath)
public void StartIfPending(int rows, int cols)
```

## Search & Git ViewModels

### SearchPanelViewModel

**Role:** Full-text search with debouncing.

**Key Properties:**
- `Query`, `IsRegex`, `IsCaseSensitive`, `FileGlob`
- `IsSearching`, `TotalMatchCount`
- `ResultGroups`

**Debouncing:**
```csharp
private void ScheduleSearch()
{
    _debounceTimer?.Dispose();
    _debounceTimer = new Timer(_ => _ = ExecuteSearchAsync(), null, 300, Timeout.Infinite);
}
```

### GitPanelViewModel

**Role:** Git status display and operations.

**Key Properties:**
- `BranchName`, `RootPath`, `IsGitRepository`
- `StagedChanges`, `UnstagedChanges`

**Key Commands:**
- `StageFileCommand`, `UnstageFileCommand`, `DiscardChangesCommand`

## CommunityToolkit.Mvvm Patterns

### ObservableProperty

```csharp
[ObservableProperty]
private bool _isFileExplorerVisible = true;
// Generates: IsFileExplorerVisible property + PropertyChanged
```

### RelayCommand

```csharp
[RelayCommand]
public void OpenProject(string path) { ... }
// Generates: OpenProjectCommand
```

### NotifyPropertyChangedFor

```csharp
[ObservableProperty]
[NotifyPropertyChangedFor(nameof(IsCodeFile))]
private bool _isImage;
// IsCodeFile also notifies when IsImage changes
```

### Partial Methods

```csharp
partial void OnActiveProjectChanged(ProjectTabViewModel? value)
{
    // Called after ActiveProject changes
}
```

## Related Documentation

- [Architecture Overview](./overview.md)
- [Core Models](./core-models.md)
- [Development Patterns](../development/patterns.md)
