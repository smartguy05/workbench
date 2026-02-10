# App Layer

The `Workbench.App` project contains the Avalonia UI implementation, including views, controls, themes, and dependency injection setup.

## Project Structure

```
src/Workbench.App/
├── App.axaml                    # Application resources
├── App.axaml.cs                 # Startup, DI, theme switching
├── Program.cs                   # Entry point
├── Views/                       # XAML views
│   ├── MainWindow.axaml
│   ├── EditorView.axaml
│   ├── FileExplorerView.axaml
│   ├── TerminalPanelView.axaml
│   ├── TerminalSplitView.axaml
│   ├── TerminalView.axaml
│   ├── SearchPanelView.axaml
│   ├── GitPanelView.axaml
│   ├── DiffView.axaml
│   └── StatusBarView.axaml
├── Controls/                    # Custom controls
│   ├── CodeViewerControl.axaml
│   ├── SyntaxHighlightingEditor.cs
│   ├── SyntaxHighlightingTextBlock.cs
│   └── MarkdownViewer.cs
├── Converters/                  # Value converters
│   ├── FilePathToImageConverter.cs
│   ├── ImageStretchConverter.cs
│   └── IntEqualsConverter.cs
├── Themes/                      # Theme resources
│   ├── DarkTheme.axaml
│   └── LightTheme.axaml
├── Terminal/                    # Terminal rendering
│   ├── TerminalBuffer.cs
│   └── VtParser.cs
└── ServiceConfiguration.cs      # DI setup
```

## Dependency Injection

**File:** `src/Workbench.App/ServiceConfiguration.cs`

### Service Registration

```csharp
public static IServiceProvider Configure()
{
    var services = new ServiceCollection();

    // Singletons (shared across app)
    services.AddSingleton<ISettingsService, SettingsService>();
    services.AddSingleton<IFileSystemService, FileSystemService>();
    services.AddSingleton<IGitService, GitService>();
    services.AddSingleton<ISearchService, SearchService>();
    services.AddSingleton<IShellDetector, ShellDetector>();
    services.AddSingleton<IThemeService, ThemeService>();
    services.AddSingleton<IDiagnosticsAggregator, DiagnosticsAggregator>();

    // Transient (new instance per request)
    services.AddTransient<ITerminalService, PtyTerminalService>();
    services.AddTransient<IClaudeCodeDetector, ClaudeCodeDetector>();
    services.AddTransient<IFileWatcherService, FileWatcherService>();

    // Diagnostics providers
    services.AddTransient<IDiagnosticsProvider, JsonDiagnosticsProvider>();
    services.AddTransient<IDiagnosticsProvider, XmlDiagnosticsProvider>();
    services.AddTransient<IDiagnosticsProvider, TodoDiagnosticsProvider>();

    // Factory delegates
    services.AddSingleton<Func<ITerminalService>>(sp => () => sp.GetRequiredService<ITerminalService>());
    services.AddSingleton<Func<IClaudeCodeDetector>>(sp => () => sp.GetRequiredService<IClaudeCodeDetector>());

    // ViewModels
    services.AddTransient<MainWindowViewModel>();
    services.AddTransient<StatusBarViewModel>();

    return services.BuildServiceProvider();
}
```

## Custom Controls

### CodeViewerControl

**Files:** `Controls/CodeViewerControl.axaml`, `Controls/CodeViewerControl.axaml.cs`

Syntax-highlighted code display with line numbers.

**Features:**
- Multi-language support (C#, JS/TS, Python, JSON, XML, CSS, SQL, Shell, Go, Rust, Java, C++)
- Line number gutter
- Keyword, string, comment, number, type, method highlighting
- Generic type argument detection (C#)
- Theme-aware colors from resources

**Properties:**
```csharp
public string? SourceText { get; set; }
public string? FilePath { get; set; }
```

### SyntaxHighlightingEditor

**File:** `Controls/SyntaxHighlightingEditor.cs`

AvaloniaEdit wrapper with TextMate grammars.

**Features:**
- 50+ language grammars via TextMateSharp
- Read-only mode
- Line numbers
- Theme integration (auto-updates on theme change)

### MarkdownViewer

**File:** `Controls/MarkdownViewer.cs`

Renders Markdown as formatted Avalonia UI.

**Supported Elements:**
- Headings (H1-H6)
- Paragraphs
- Code blocks (fenced and inline)
- Block quotes
- Lists (ordered and unordered)
- Horizontal rules
- Bold, italic, code, links

## Theme System

### Theme Resources

**DarkTheme.axaml:**
```xml
<!-- Colors -->
<Color x:Key="EditorBackground">#1E1E1E</Color>
<Color x:Key="SyntaxKeyword">#569CD6</Color>
<Color x:Key="SyntaxString">#CE9178</Color>
<Color x:Key="SyntaxComment">#6A9955</Color>

<!-- Brushes -->
<SolidColorBrush x:Key="EditorBackgroundBrush" Color="{StaticResource EditorBackground}" />
```

### Runtime Theme Switching

**App.axaml.cs:**
```csharp
private void OnThemeChanged(object? sender, ThemeDefinition theme)
{
    // Generate new ResourceDictionary from theme
    var resources = ThemeResourceGenerator.Generate(theme);

    // Swap in Application.Current.Resources.MergedDictionaries
    Application.Current.Resources.MergedDictionaries.Clear();
    Application.Current.Resources.MergedDictionaries.Add(resources);
}
```

## Value Converters

| Converter | Purpose |
|-----------|---------|
| `FilePathToImageConverter` | File path → Bitmap for image preview |
| `IntEqualsConverter` | Int comparison for view mode switching |
| `ImageStretchConverter` | Int → Stretch enum for image display |

## View Patterns

### Null-Safe Bindings

Use `ContentControl` + `DataTemplate` when binding to nullable properties:

```xml
<!-- WRONG: FallbackValue doesn't prevent binding errors -->
<TextBlock Text="{Binding ActiveTab.Content, FallbackValue=''}" />

<!-- CORRECT: Template not instantiated when Content is null -->
<ContentControl Content="{Binding ActiveTab}">
    <ContentControl.ContentTemplate>
        <DataTemplate x:DataType="vm:EditorTabViewModel">
            <TextBlock Text="{Binding Content}" />
        </DataTemplate>
    </ContentControl.ContentTemplate>
</ContentControl>
```

### Tab Styling with Tag

```xml
<Border x:Name="TabBorder" Tag="{Binding IsActive}">
    <Border.Styles>
        <Style Selector="Border#TabBorder[Tag=True]">
            <Setter Property="Background" Value="{DynamicResource EditorBackgroundBrush}" />
        </Style>
    </Border.Styles>
</Border>
```

### Terminal Input Sink

Hidden TextBox captures keyboard input:

```xml
<TextBox x:Name="InputSink" Opacity="0" IsHitTestVisible="False" />
```

```csharp
InputSink.AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel);
InputSink.AddHandler(TextInputEvent, OnTextInput, RoutingStrategies.Tunnel);
```

## Related Documentation

- [Architecture Overview](./overview.md)
- [Theming Guide](../features/theming.md)
- [Editor Features](../features/editor.md)
