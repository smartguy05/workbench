# Common Gotchas

This document lists common issues encountered during development and their solutions.

## Testing

### xUnit2013 Analyzer Error

**Problem:** Using `Assert.Equal(1, count)` causes build error.

**Solution:** Use `Assert.Single()` instead:
```csharp
// Wrong
Assert.Equal(1, result.Count);

// Correct
Assert.Single(result);
```

### TaskCanceledException

**Problem:** `Assert.ThrowsAsync<TaskCanceledException>()` doesn't catch the exception.

**Solution:** Use `ThrowsAnyAsync` because `TaskCanceledException` is a subclass of `OperationCanceledException`:
```csharp
// Wrong
await Assert.ThrowsAsync<TaskCanceledException>(...);

// Correct
await Assert.ThrowsAnyAsync<OperationCanceledException>(...);
```

### NSubstitute Event Raising

**Problem:** `Raise.EventWith()` doesn't work for non-EventArgs types.

**Solution:** Use `Raise.Event<EventHandler<T>>()`:
```csharp
// Wrong
watcher.FileChanged += Raise.EventWith(new FileChangedEventArgs(...));

// Correct
watcher.FileChanged += Raise.Event<EventHandler<FileChangedEventArgs>>(
    watcher, new FileChangedEventArgs(...)
);
```

## Avalonia UI

### KeyBinding with OemTilde

**Problem:** Can't bind to backtick/tilde key.

**Solution:** Use `Ctrl+OemTilde`:
```xml
<KeyBinding Gesture="Ctrl+OemTilde" Command="{Binding ToggleTerminalCommand}" />
```

### KeyBinding x:Name Not Supported

**Problem:** `<KeyBinding x:Name="...">` causes error.

**Solution:** Use KeyDown handler in code-behind:
```csharp
protected override void OnKeyDown(KeyEventArgs e)
{
    if (e.Key == Key.O && e.KeyModifiers == KeyModifiers.Control)
    {
        // Handle Ctrl+O
        e.Handled = true;
    }
}
```

### Null Binding Errors

**Problem:** `FallbackValue` doesn't prevent binding errors when intermediate segment is null.

```xml
<!-- Still logs error when ActiveTab is null -->
<TextBlock Text="{Binding ActiveTab.Content, FallbackValue=''}" />
```

**Solution:** Use ContentControl + DataTemplate:
```xml
<ContentControl Content="{Binding ActiveTab}">
    <ContentControl.ContentTemplate>
        <DataTemplate x:DataType="vm:EditorTabViewModel">
            <TextBlock Text="{Binding Content}" />
        </DataTemplate>
    </ContentControl.ContentTemplate>
</ContentControl>
```

### Binding Negation Unreliable

**Problem:** `{Binding !ActiveTab}` doesn't work reliably with nullable types.

**Solution:** Use ObjectConverters:
```xml
<StackPanel IsVisible="{Binding ActiveTab, Converter={x:Static ObjectConverters.IsNull}}" />
```

### DynamicResource in Converters

**Problem:** Can't use DynamicResource with converter brush parameters.

**Solution:** Use Tag binding with Style selector:
```xml
<Border x:Name="TabBorder">
    <Border.Tag>
        <Binding Path="IsActive" />
    </Border.Tag>
    <Border.Styles>
        <Style Selector="Border#TabBorder[Tag=True]">
            <Setter Property="Background" Value="{DynamicResource EditorBackgroundBrush}" />
        </Style>
    </Border.Styles>
</Border>
```

### AvaloniaEdit Text Not Showing

**Problem:** AvaloniaEdit TextEditor doesn't display content.

**Solution:** Set `Document.Text` in `OnAttachedToVisualTree` as well as property setters:
```csharp
protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
{
    base.OnAttachedToVisualTree(e);
    if (!string.IsNullOrEmpty(Text))
    {
        _editor.Document.Text = Text;
    }
}
```

## Terminal

### ConPTY Process Exit on Windows 11

**Problem:** Shell processes exit immediately with ConPTY on Windows 11.

**Solution:** Call `AllocConsole()` + `ShowWindow(SW_HIDE)` before `CreatePseudoConsole`:
```csharp
private static void EnsureConsoleExists()
{
    if (!_consoleAllocated)
    {
        AllocConsole();
        ShowWindow(GetConsoleWindow(), SW_HIDE);
        _consoleAllocated = true;
    }
}
```

### Terminal Output Lost

**Problem:** First output from terminal is lost (e.g., shell prompt).

**Solution:** Use deferred start pattern:
```csharp
// 1. Create with deferred start
session.DeferStart(workingDir, shell);

// 2. View subscribes
session.OutputReceived += OnOutput;

// 3. Then start
session.StartIfPending(rows, cols);
```

### Terminal Resize to 1x1

**Problem:** Terminal content scrolls off when resized to very small size.

**Solution:** Guard against zero/tiny bounds:
```csharp
private void RecalculateSize()
{
    if (Bounds.Width < MinCellWidth * 2 || Bounds.Height < MinCellHeight * 2)
        return;  // Skip resize
    // ...
}
```

### Pipe Handle Lifetime

**Problem:** ConPTY fails on some Windows versions.

**Solution:** Keep ALL pipe handles and process handle alive:
```csharp
private SafeFileHandle _inputReadSide;   // Keep reference
private SafeFileHandle _outputWriteSide; // Keep reference
private IntPtr _nativeProcessHandle;     // Keep reference
```

## File System

### Path.GetFileName with Trailing Separator

**Problem:** `Path.GetFileName("C:\\foo\\bar\\")` returns empty string.

**Solution:** Use `DirectoryInfo`:
```csharp
// Wrong
var name = Path.GetFileName(path);  // Returns "" for "C:\foo\"

// Correct
var name = new DirectoryInfo(path).Name;  // Returns "foo"
```

## Markdig

### Inline Type Ambiguity

**Problem:** `Inline` exists in both Avalonia and Markdig namespaces.

**Solution:** Use fully qualified name:
```csharp
private void ProcessInlines(Markdig.Syntax.Inlines.Inline inline)
```

## General

### InternalsVisibleTo Location

**Problem:** `InternalsVisibleTo` in `<PropertyGroup>` doesn't work.

**Solution:** Put it in `<ItemGroup>`:
```xml
<ItemGroup>
    <InternalsVisibleTo Include="Workbench.Services.Tests" />
</ItemGroup>
```

## Related Documentation

- [Testing Guide](./testing.md)
- [Development Patterns](./patterns.md)
- [Architecture Overview](../architecture/overview.md)
