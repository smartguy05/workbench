# Development Patterns

This document describes the key patterns used throughout the Workbench codebase.

## MVVM with CommunityToolkit.Mvvm

### ObservableProperty

Auto-generates property with change notification:

```csharp
[ObservableProperty]
private bool _isVisible = true;
// Generates: public bool IsVisible { get; set; }
// Plus PropertyChanged notification
```

### RelayCommand

Auto-generates ICommand implementation:

```csharp
[RelayCommand]
private void DoSomething() { ... }
// Generates: public ICommand DoSomethingCommand { get; }

[RelayCommand]
private async Task DoSomethingAsync() { ... }
// Generates: public IAsyncRelayCommand DoSomethingAsyncCommand { get; }
```

### NotifyPropertyChangedFor

Triggers notification for dependent properties:

```csharp
[ObservableProperty]
[NotifyPropertyChangedFor(nameof(IsCodeFile))]
private bool _isImage;

public bool IsCodeFile => !IsImage && !IsMarkdown;
```

### Partial Methods

Intercept property changes:

```csharp
[ObservableProperty]
private EditorTabViewModel? _activeTab;

partial void OnActiveTabChanged(EditorTabViewModel? oldValue, EditorTabViewModel? newValue)
{
    if (oldValue != null) oldValue.IsActive = false;
    if (newValue != null) newValue.IsActive = true;
}
```

## Provider Pattern (Diagnostics)

Multiple implementations of an interface, aggregated:

```csharp
// Interface
public interface IDiagnosticsProvider
{
    bool CanHandle(string filePath);
    Task<IReadOnlyList<DiagnosticEntry>> AnalyzeAsync(...);
}

// Multiple implementations
public class JsonDiagnosticsProvider : IDiagnosticsProvider { ... }
public class XmlDiagnosticsProvider : IDiagnosticsProvider { ... }
public class TodoDiagnosticsProvider : IDiagnosticsProvider { ... }

// Aggregator collects all results
public class DiagnosticsAggregator : IDiagnosticsAggregator
{
    private readonly IEnumerable<IDiagnosticsProvider> _providers;

    public async Task<IReadOnlyList<DiagnosticEntry>> AnalyzeAsync(...)
    {
        var results = new List<DiagnosticEntry>();
        foreach (var provider in _providers.Where(p => p.CanHandle(filePath)))
        {
            results.AddRange(await provider.AnalyzeAsync(...));
        }
        return results;
    }
}
```

## Factory Pattern (Terminal)

Deferred creation via factory delegates:

```csharp
// Registration
services.AddSingleton<Func<ITerminalService>>(
    sp => () => sp.GetRequiredService<ITerminalService>()
);

// Usage
public class TerminalPanelViewModel
{
    private readonly Func<TerminalSessionViewModel> _sessionFactory;

    public void CreateTab()
    {
        var session = _sessionFactory();
        // Use session...
    }
}
```

## Recursive Composition (Terminal Splits)

Tree structure for N-way splits:

```csharp
public class TerminalSplitViewModel
{
    public bool IsLeaf { get; }
    public TerminalSessionViewModel? Session { get; }  // For leaves
    public TerminalSplitViewModel? First { get; }      // For nodes
    public TerminalSplitViewModel? Second { get; }     // For nodes
    public SplitOrientation Orientation { get; }

    public IEnumerable<TerminalSessionViewModel> GetAllTerminals()
    {
        if (IsLeaf && Session != null)
            yield return Session;
        else
        {
            foreach (var t in First?.GetAllTerminals() ?? [])
                yield return t;
            foreach (var t in Second?.GetAllTerminals() ?? [])
                yield return t;
        }
    }
}
```

## Lazy Loading (File Explorer)

On-demand child loading:

```csharp
public class FileNodeViewModel
{
    public static readonly FileNodeViewModel LoadingPlaceholder = new("Loading...");

    public static FileNodeViewModel FromShallowModel(FileNode model)
    {
        var vm = new FileNodeViewModel(model.Name, model.FullPath, model.IsDirectory);
        if (model.IsDirectory && model.HasChildren)
        {
            vm.Children.Add(LoadingPlaceholder);  // Placeholder triggers expand arrow
        }
        return vm;
    }

    public event EventHandler? ExpandRequested;

    partial void OnIsExpandedChanged(bool value)
    {
        if (value && !IsChildrenLoaded)
        {
            ExpandRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
```

## Debouncing

Coalesce rapid events:

```csharp
public class SearchPanelViewModel
{
    private Timer? _debounceTimer;
    private readonly int _debounceMs = 300;

    partial void OnQueryChanged(string value)
    {
        ScheduleSearch();
    }

    private void ScheduleSearch()
    {
        _debounceTimer?.Dispose();
        _debounceTimer = new Timer(
            _ => _ = ExecuteSearchAsync(),
            null,
            _debounceMs,
            Timeout.Infinite
        );
    }
}
```

## Deferred Start (Terminal)

Prevent output loss before subscription:

```csharp
public class TerminalSessionViewModel
{
    private string? _pendingWorkingDirectory;
    private string? _pendingShellPath;

    public void DeferStart(string workingDirectory, string shellPath)
    {
        _pendingWorkingDirectory = workingDirectory;
        _pendingShellPath = shellPath;
    }

    public void StartIfPending(int rows, int cols)
    {
        if (_pendingWorkingDirectory != null)
        {
            _terminalService.Start(_pendingWorkingDirectory, _pendingShellPath!, rows, cols);
            _pendingWorkingDirectory = null;
        }
    }
}
```

## Event-Driven Communication

Child to parent via events:

```csharp
// Child raises event
public class FileExplorerViewModel
{
    public event EventHandler<string>? FileSelected;

    private void OnFileDoubleClicked(FileNodeViewModel node)
    {
        FileSelected?.Invoke(this, node.FullPath);
    }
}

// Parent subscribes
public class ProjectTabViewModel
{
    public ProjectTabViewModel(...)
    {
        FileExplorer.FileSelected += async (_, path) =>
        {
            await Editor.OpenFileAsync(path);
        };
    }
}
```

## Null-Safe XAML Bindings

Use ContentControl + DataTemplate for nullable bindings:

```xml
<!-- Prevents binding errors when ActiveTab is null -->
<ContentControl Content="{Binding ActiveTab}">
    <ContentControl.ContentTemplate>
        <DataTemplate x:DataType="vm:EditorTabViewModel">
            <TextBlock Text="{Binding Content}" />
        </DataTemplate>
    </ContentControl.ContentTemplate>
</ContentControl>
```

## Related Documentation

- [Architecture Overview](../architecture/overview.md)
- [ViewModels Layer](../architecture/viewmodels.md)
- [Common Gotchas](./gotchas.md)
