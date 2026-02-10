# Completed Tasks

## Phase 1: Solution Scaffolding
- [x] .gitignore, Directory.Build.props, Directory.Packages.props
- [x] All 8 .csproj files (5 src + 3 test)
- [x] Minimal Avalonia app (Program.cs, App.axaml, MainWindow.axaml)
- [x] Workbench.sln, build with 0 warnings

## Phase 2: Core Models and Interfaces
- [x] All models, enums, interfaces, events
- [x] 20 tests passing

## Phases 3-6: Service Implementations
- [x] SettingsService, PlatformHelper, FileSystemService, FileWatcherService
- [x] GlobMatcher, SearchService, GitService
- [x] 50 service tests passing

## Phases 7-8: ViewModels (Shell, Explorer, Editor)
- [x] MainWindowViewModel, ProjectTabViewModel, StatusBarViewModel
- [x] FileExplorerViewModel, EditorViewModel, EditorTabViewModel
- [x] LanguageDetector (50+ languages)

## Phases 9-11: Terminal, Search, Git ViewModels
- [x] ConPTY/forkpty P/Invoke, ShellDetector, TerminalServiceFactory
- [x] WindowsTerminalService, LinuxTerminalService, ClaudeCodeDetector
- [x] TerminalSessionVM, TerminalSplitVM, TerminalTabVM, TerminalPanelVM
- [x] SearchPanelVM, GitPanelVM, DiffViewModel, DiffHunkViewModel
- [x] 105 ViewModel tests passing (175 total)

## Phase 12: Avalonia Views, DI, Dark Theme (P0 MVP)
- [x] ServiceConfiguration.cs (DI registration)
- [x] DarkTheme.axaml (colors + brushes)
- [x] MainWindow, StatusBarView, FileExplorerView, EditorView
- [x] TerminalPanelView, TerminalSplitView, TerminalView
- [x] SearchPanelView, GitPanelView, DiffView
- [x] VtParser + TerminalBuffer (terminal rendering internals)
- [x] MainWindow wired to all real views
- [x] Build: 0 warnings, 0 errors. All 175 tests pass.

## Phase 13a: Session Restore & Window State Persistence
- [x] RestoreSession() in MainWindowViewModel - reopens saved projects, sets active tab, restores panel visibility
- [x] SaveSessionAsync() in MainWindowViewModel - saves open project paths, active index, panel visibility
- [x] MainWindow.axaml.cs wired to restore window position/size on Opened, save on Closing
- [x] Skips invalid/deleted project paths on restore (DirectoryExists check)
- [x] 7 new tests (4 restore + 3 save), all passing. Total: 221 tests, 0 warnings, 0 errors.

## Phase 13g: UX - Keyboard Shortcuts and Light Theme
- [x] Keyboard shortcuts: Ctrl+B (file explorer), Ctrl+OemTilde (terminal), Ctrl+Shift+G (git panel)
- [x] KeyBindings added to MainWindow.axaml
- [x] Tests for Toggle*Command.CanExecute and Execute added (3 new tests)
- [x] LightTheme.axaml created with all brush/color entries matching DarkTheme structure
- [x] Build: 0 warnings, 0 errors. All 221 tests pass.

## Phase 13c: Diagnostics Providers and Aggregator
- [x] JsonDiagnosticsProvider (System.Text.Json parsing, line/column extraction)
- [x] XmlDiagnosticsProvider (XDocument parsing, .xml/.axaml/.xaml/.csproj/.props/.targets/.config)
- [x] TodoDiagnosticsProvider (TODO->Hint, FIXME/HACK->Warning, case-insensitive, all files)
- [x] DiagnosticsAggregator (filters providers by CanHandle, collects all results)
- [x] DI registration in ServiceConfiguration.cs (3 transient providers, 1 singleton aggregator)
- [x] 22 new tests (6 JSON + 8 XML + 9 TODO + 4 Aggregator), 77 total services tests pass

## Phase 13f: Git Auto-refresh & Stage/Unstage/Discard
- [x] GitPanelViewModel subscribes to IFileWatcherService.FileChanged for auto-refresh
- [x] StageFileCommand, UnstageFileCommand, DiscardChangesCommand (RelayCommand<GitFileStatusViewModel>)
- [x] Each command calls corresponding IGitService method then Refresh()
- [x] GitPanelView.axaml updated with +/- and X buttons for stage/unstage/discard per file
- [x] ProjectTabViewModel passes IFileWatcherService to GitPanelViewModel
- [x] 9 new tests (3 auto-refresh + 6 stage/unstage/discard). Build: 0 warnings, 0 errors.

## Phase 13e: Search Enhancements
- [x] Verified IsRegex, IsCaseSensitive, FileGlob toggles fully wired (view bindings -> VM -> SearchService)
- [x] Added 3 new tests: ExecuteSearch_WithRegex, ExecuteSearch_WithCaseSensitive, ExecuteSearch_WithFileGlob
- [x] Added Enter key binding on search TextBox to trigger ExecuteSearchCommand

## Phase 13h: Performance Optimizations
- [x] 1MB large file detection: Added GetFileSizeAsync to IFileSystemService, IsLargeFile property on EditorTabViewModel, EditorViewModel checks file size before opening and sets flag
- [x] Terminal buffer batching: BufferChanged now batched via Timer (16ms/60fps) using dirty flag instead of firing per ProcessEvent
- [x] Deferred startup verified: GitService (and all singletons) are lazy by MS DI default, constructors are lightweight
- [x] 5 new tests (3 search + 2 editor large file). Build: 0 warnings, 0 errors. All 244 tests pass.

## Phase 13b: File Explorer Enhancements
- [x] Filter/search in file explorer: FilterText property, FilteredRootNodes collection, recursive child matching (parent dirs shown if child matches)
- [x] Show hidden files toggle: ShowHiddenFiles property, ToggleShowHiddenFilesCommand, passes null patterns when showing hidden
- [x] Git status indicators on file nodes: GitStatusIndicator [ObservableProperty] on FileNodeViewModel (M/A/D/U/R/C), RefreshGitStatus method on FileExplorerViewModel
- [x] FileExplorerView.axaml updated: filter TextBox with watermark, hidden files toggle button (".*"), git status indicator TextBlock with AccentBrush
- [x] TreeView now binds to FilteredRootNodes instead of RootNodes
- [x] ProjectTabViewModel wires git status refresh on project open
- [x] 10 new tests (3 filter + 2 hidden toggle + 5 git status). Build: 0 warnings, 0 errors. Total: 244 tests.

## Phase 13d: Terminal Enhancements
- [x] Tab title updates from OSC: Added SetTitle(string) method to TerminalSessionViewModel; VtParser SetTitle events wired in TerminalView code-behind
- [x] TerminalTabViewModel now subscribes to session PropertyChanged and syncs Title when session title changes
- [x] Claude active/idle/waiting refinement: Verified 3-state detection (Active=blue #007ACC, Waiting=amber #CCA700, Inactive=transparent) works correctly in both dark and light themes
- [x] Terminal copy support: Selection tracking via mouse drag (OnPointerPressed/Moved/Released), Ctrl+C with selection copies to clipboard, Ctrl+V pastes from clipboard
- [x] Selection converts pixel coords to cell coords using font metrics, multi-line selection supported with trailing space trim
- [x] 6 new tests (3 SetTitle on TerminalSessionVM + 3 TerminalTabVM title sync). Build: 0 warnings, 0 errors. Total: 244 tests.

## Security Hardening & Test Coverage (Post-Review)
- [x] SearchService: Added 2s regex timeout (RegexTimeout) to prevent ReDoS catastrophic backtracking + RegexMatchTimeoutException handling
- [x] VtParser: Added 4096 char MaxOscStringLength limit on OSC strings to prevent unbounded memory growth
- [x] Terminal paste: Bracketed paste mode (\x1b[200~ ... \x1b[201~) prevents pastejacking/control sequence injection
- [x] Shell validation: AllowedShellNames whitelist in both WindowsTerminalService and LinuxTerminalService; validates executable name and path existence
- [x] ClaudeCodeDetector.IsChildOf: Replaced always-true stub with actual process tree walking (Linux: /proc/{pid}/stat, Windows: fallback to simple check)
- [x] InternalsVisibleTo added to Workbench.Services.csproj for testing internal methods
- [x] 7 new ClaudeCodeDetector tests (initial status, stop monitoring, dispose, IsChildOf with same/nonexistent PIDs)
- [x] 6 new ProjectTabViewModel tests (constructor, child VMs, search root path, directory tree loading, git panel init)
- [x] 7 new DiffViewModel + DiffHunkViewModel tests (file path, content, hunks, lines, empty cases)
- [x] 4 new FileSystemService edge case tests (write nested dirs, delete nonexistent, rename nonexistent, GetFileSizeAsync)
- [x] 3 new SearchService security tests (malicious regex/ReDoS, large file skip, binary file skip)
- [x] Build: 0 warnings, 0 errors. Total: 272 tests (20 Core + 92 Services + 160 ViewModels).

## Live Debounced Search
- [x] SearchPanelViewModel debounce timer: Query changes trigger search after 300ms debounce (configurable via internal constructor)
- [x] Rapid query changes coalesce into single search (timer reset on each change)
- [x] Empty/whitespace query does not trigger debounced search
- [x] IsRegex, IsCaseSensitive, FileGlob changes re-trigger search when query is non-empty
- [x] IDisposable implementation cleans up debounce timer and CTS
- [x] InternalsVisibleTo added to Workbench.ViewModels.csproj for test access to internal constructor
- [x] 8 new tests. Build: 0 warnings, 0 errors. Total: 280 tests (20 Core + 92 Services + 168 ViewModels).

## Menu Bar + Open Folder Dialog + Editor Diagnostics + Lazy Tree Loading
- [x] Menu bar (File > Open Folder..., File > Exit) added to MainWindow.axaml
- [x] Ctrl+O keyboard shortcut wired via KeyDown handler in code-behind
- [x] "+" button now opens folder dialog instead of passing empty string
- [x] StorageProvider.OpenFolderPickerAsync wired in MainWindow.axaml.cs
- [x] Guard clause: OpenProject() returns early on null/empty/whitespace paths
- [x] Editor diagnostics wired: IDiagnosticsAggregator injected into EditorViewModel, runs on file open/reload
- [x] EditorTabViewModel: Diagnostics collection, DiagnosticCount, HasDiagnostics, UpdateDiagnostics()
- [x] IDiagnosticsAggregator threaded through ProjectTabViewModel and MainWindowViewModel constructors
- [x] Diagnostics panel in EditorView.axaml (severity, line, message, source; visible when HasDiagnostics)
- [x] Lazy tree loading: GetDirectoryChildren on IFileSystemService returns shallow children with HasChildren
- [x] FileNodeViewModel: FromShallowModel(), LoadingPlaceholder sentinel, ExpandRequested event
- [x] FileExplorerViewModel: RefreshTree() uses GetDirectoryChildren, LoadChildren() on expand, SubscribeNodeExpansion()
- [x] TreeView IsExpanded two-way binding in FileExplorerView.axaml
- [x] 21 new tests. Build: 0 warnings, 0 errors. Total: 301 tests (22 Core + 98 Services + 181 ViewModels).

## Bug Fixes: Terminal, File Click, Project Tabs
- [x] Terminal wiring: Added Func<TerminalSessionViewModel> factory to ProjectTabViewModel, wires CreateSessionRequested event
- [x] Terminal factory: MainWindowViewModel creates sessions with IShellDetector + Func<ITerminalService> + Func<IClaudeCodeDetector>
- [x] Factory delegates registered in DI (ServiceConfiguration.cs)
- [x] File click: Added DoubleTapped handler on TreeView in FileExplorerView.axaml.cs to invoke SelectFileCommand
- [x] Project tab switching: Added SwitchProjectCommand on MainWindowViewModel, wired via $parent[ItemsControl] binding
- [x] UI: Added View menu (File Explorer, Terminal, Source Control), welcome screen in editor, tooltips
- [x] 3 new tests (SwitchProject, terminal factory wiring). Build: 0 warnings, 0 errors. Total: 304 tests (22 Core + 98 Services + 184 ViewModels).

## Bug Fixes: Terminal Output Rendering
- [x] Compiled binding crash in DataTemplate: Added x:CompileBindings="False", removed vm:MainWindowViewModel type cast
- [x] ConPTY process attachment: Rewrote WindowsTerminalService to use CreateProcessW with STARTUPINFOEX + PROC_THREAD_ATTRIBUTE_PSEUDOCONSOLE
- [x] Pipe write fix: Changed to persistent FileStream _inputStream (was creating/disposing per write)
- [x] Project tab labels: Changed Path.GetFileName → DirectoryInfo.Name for trailing-separator safety
- [x] Terminal input: Hidden TextBox input sink with tunnel event routing for keyboard capture
- [x] Close buttons: Added × buttons to editor and terminal tab DataTemplates
- [x] Terminal output rendering: Added TextBlock + OnBufferChanged to convert buffer cells to display text
- [x] Output timing race: DeferStart/StartIfPending pattern — terminal starts only after view subscribes to OutputReceived
- [x] 1x1 resize guard: RecalculateSize skips when TerminalHost bounds < 2 cells in either dimension
- [x] OnBufferChanged trimming: Fixed row position tracking (lineStart variable instead of row * Cols)
- [x] 5 new tests (DeferStart, StartIfPending variants). Build: 0 warnings, 0 errors. Total: 309 tests (22 Core + 98 Services + 189 ViewModels).

## Terminal Process Exit Fix + Auto-tab + Shell Preference
- [x] Auto-create initial terminal tab: ProjectTabViewModel.ctor calls TerminalPanel.CreateTab() after wiring factory
- [x] ConPTY child process exit fix: WinExe apps have no console; ConPTY on Win11 requires parent to have one
- [x] Added AllocConsole() + ShowWindow(SW_HIDE) in EnsureConsoleExists() — called before CreatePseudoConsole
- [x] Kept pipe handles alive (_inputReadSide, _outputWriteSide) — ConPTY may not duplicate on all Windows versions
- [x] Kept native process handle alive (_nativeProcessHandle) — prevents child exit on some Windows builds
- [x] Removed diagnostic file logging from TerminalView.axaml.cs and WindowsTerminalService.cs
- [x] 1 new test (auto-create terminal tab). Build: 0 warnings, 0 errors. Total: 310 tests (22 Core + 98 Services + 190 ViewModels).

## Null Binding Errors Fix (ActiveTab + ActiveProject)
- [x] EditorView.axaml: Wrapped diagnostics panel in ContentControl with DataTemplate
- [x] EditorView.axaml: Wrapped file content TextBlock in ContentControl with DataTemplate
- [x] TerminalPanelView.axaml: Wrapped TerminalSplitView in ContentControl with DataTemplate
- [x] MainWindow.axaml: Wrapped FileExplorerView, EditorView, TerminalPanelView, GitPanelView in ContentControl with DataTemplate (for ActiveProject null case)
- [x] MainWindow.axaml: Added MultiBinding with BoolConverters.And to hide panels when no project is open (clean welcome screen)
- [x] Key insight: FallbackValue doesn't prevent binding errors when intermediate path segment is null; ContentControl+DataTemplate is the proper pattern
- [x] Build: 0 warnings, 0 errors. All 310 tests pass.

## Terminal Integration Rewrite - PTY NuGet Package
- [x] Added PTY NuGet package (v1.0.3) - cross-platform wrapper around ConPTY/forkpty based on Microsoft's vs-pty.net
- [x] Created PtyTerminalService implementing ITerminalService using clean IPtyConnection API
- [x] Service handles: spawn process, read output stream, write input, resize, kill, process exit events
- [x] Replaced TerminalServiceFactory with direct PtyTerminalService registration in DI
- [x] Removed CR send workaround that was causing double prompt
- [x] Much simpler than our manual ConPTY implementation - library handles all platform complexity
- [x] Build: 0 warnings, 0 errors. All 310 tests pass.

## UI Polish
- [x] Close button "×" centering: Added VerticalContentAlignment/HorizontalContentAlignment="Center", increased FontSize to 12
- [x] Middle-click to close editor tabs: Added PointerPressed handler with Tunnel routing to detect middle button
- [x] Image preview in editor: Added IsImage property to EditorTabViewModel, shows Image control for .png/.jpg/.gif/.bmp/.ico/.webp/.svg
- [x] Terminal colors: Rewrote RenderBuffer() to use TextBlock.Inlines with colored Run elements (RGB from TerminalCell)
- [x] Build: 0 warnings, 0 errors. All 310 tests pass.

## Editor Enhancements
- [x] Active tab highlighting: IsActive property on EditorTabViewModel, EditorViewModel syncs IsActive on ActiveTab change via OnActiveTabChanged partial
- [x] Tab styling: Uses Tag binding with Style selector in EditorView.axaml — active tab gets EditorBackgroundBrush, inactive gets PanelBackgroundBrush
- [x] Tab click to activate: PointerPressed handler in code-behind sets ActiveTab when left-clicked
- [x] Markdown preview: IsMarkdown property (detects .md/.markdown), MarkdownViewMode (0=Source, 1=Preview, 2=Split)
- [x] MarkdownViewer control: Custom Avalonia control using Markdig library to render markdown as formatted text
- [x] Markdown toolbar: View mode buttons (Source/Preview/Split) that toggle between raw text and rendered view
- [x] Split mode: Side-by-side source and preview with GridSplitter
- [x] Markdig rendering: Headings, paragraphs, code blocks, quotes, lists, horizontal rules, inline formatting (bold/italic/code/links)
- [x] 10 new tests (IsActive, IsMarkdown, MarkdownViewMode). Build: 0 warnings, 0 errors. Total: 320 tests (22 Core + 98 Services + 200 ViewModels).

## Color Theming System
- [x] ThemeDefinition model: All color properties for a theme (editor, panel, accent, status bar, git, Claude, splitter)
- [x] IThemeService interface: GetAvailableThemes(), GetTheme(), ApplyTheme(), SaveCustomThemeAsync(), DeleteCustomThemeAsync(), ThemeChanged event
- [x] ThemeService implementation: 10 built-in themes (Dark, Light, Monokai, Dracula, Nord, Solarized Dark/Light, GitHub Dark, One Dark, High Contrast)
- [x] Custom theme support: Save/load JSON files from %APPDATA%/Workbench/themes/ or ~/.config/workbench/themes/
- [x] ThemeResourceGenerator: Converts ThemeDefinition to Avalonia ResourceDictionary at runtime
- [x] Dynamic theme switching: App.axaml.cs subscribes to ThemeChanged, swaps MergedDictionaries on theme change
- [x] Theme persistence: Selected theme saved to settings.json, loaded on startup
- [x] Theme picker UI: View > Themes submenu with all available themes, checkmark on current theme
- [x] EditorViewModel error handling: IOException/UnauthorizedAccessException caught when opening inaccessible files (e.g., Windows reserved names)
- [x] Welcome text fix: Changed `{Binding !ActiveTab}` to `{Binding ActiveTab, Converter={x:Static ObjectConverters.IsNull}}` for reliable null check
- [x] 18 new tests (3 ThemeDefinition + 15 ThemeService). Build: 0 warnings, 0 errors. Total: 338 tests (25 Core + 113 Services + 200 ViewModels).

## Syntax Highlighting
- [x] SyntaxHighlightingEditor control: Wraps AvaloniaEdit TextEditor with TextMate grammar support
- [x] Added AvaloniaEdit.TextMate package for TextMate integration
- [x] Automatic language detection by file extension (C#, JS, Python, Rust, Go, JSON, XML, HTML, CSS, etc.)
- [x] Special file name handling (Dockerfile, Makefile, .gitignore, .editorconfig)
- [x] Theme integration: Editor theme updates automatically when app theme changes
- [x] Theme mapping: Dark→DarkPlus, Light→LightPlus, Monokai→Monokai, Solarized→SolarizedDark/Light, HighContrast→HighContrastDark
- [x] Line numbers enabled, read-only mode, proper font and scrollbars
- [x] Memory-safe: Unsubscribes from theme service on detach from visual tree
- [x] Display fix: Set Document.Text in OnAttachedToVisualTree to ensure content renders (property changes before attachment don't display)
- [x] CodeViewerControl: Custom syntax highlighter with line numbers and multi-language support
- [x] Language-specific tokenizers: C#, JavaScript/TypeScript, Python, JSON, XML/AXAML, CSS, SQL, Shell, Go, Rust, Java, C++
- [x] Generic type argument detection: Types inside `<...>` highlighted differently from method calls
- [x] Method vs type differentiation: Methods (followed by `(` or `<`) get distinct color from types
- [x] Theme-aware syntax colors: SyntaxKeyword, SyntaxString, SyntaxComment, SyntaxNumber, SyntaxType, SyntaxMethod brushes
- [x] Editor tab tooltip: Shows full file path on hover

## Comprehensive Documentation
- [x] Created docs/ directory structure: architecture/, features/, development/, roadmap/
- [x] Architecture docs: overview.md, core-models.md, services.md, viewmodels.md, terminal.md, app-layer.md
- [x] Feature docs: editor.md, file-explorer.md, terminal.md, search.md, git-integration.md, theming.md
- [x] Development docs: getting-started.md, testing.md, patterns.md, gotchas.md
- [x] Roadmap docs: future-work.md with placeholder for remaining tasks
- [x] docs/README.md: Main documentation index with quick links
- [x] Updated CLAUDE.md: Added documentation section with structure, rules, and key links
- [x] All documentation files under 500 lines with cross-references between related topics
- [x] Build: 0 warnings, 0 errors. Total: 341 tests (25 Core + 113 Services + 203 ViewModels)
