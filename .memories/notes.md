# Notes and Lessons Learned

## Project Setup
- Greenfield C#/.NET 8 + Avalonia UI project
- TDD required: Red-Green-Refactor for everything
- Central package versioning via Directory.Packages.props
- TreatWarningsAsErrors enabled

## Common Issues Fixed
- **Missing `using Xunit;`**: Added GlobalUsings.cs to each test project
- **FileWatcherService `TryRemove`**: Use `out Timer? _` for nullable type inference
- **xUnit2013 analyzer**: Use `Assert.Single()` instead of `Assert.Equal(1, count)` due to TreatWarningsAsErrors
- **TaskCanceledException**: Use `Assert.ThrowsAnyAsync<OperationCanceledException>` since TaskCanceledException is a subclass
- **NSubstitute Raise.EventWith**: Use `Raise.Event<EventHandler<T>>(this, value)` for non-EventArgs types

## Architecture Notes
- VtParser handles `?` prefix in CSI by storing -1 sentinel in params list
- TerminalBuffer has alternate screen buffer save/restore support
- ProjectTabViewModel creates and owns FileExplorer, Editor, TerminalPanel, SearchPanel, GitPanel VMs
- Compiled bindings (x:DataType) used throughout AXAML views
- Avalonia KeyBindings use `Ctrl+OemTilde` for the backtick/tilde key
- Theme switching: LightTheme.axaml available at `avares://Workbench.App/Themes/LightTheme.axaml`, currently DarkTheme is loaded in App.axaml. Theme switching logic (runtime swap) not yet implemented -- requires dynamically replacing the merged resource dictionary based on AppSettings.Theme
- GitPanelViewModel shares the same IFileWatcherService instance as FileExplorerViewModel; the watcher's hidden patterns filter out .git directory events, so branch switch detection relies on working tree changes triggering a refresh
- AXAML button commands in DataTemplate items use `$parent[ItemsControl].((vm:GitPanelViewModel)DataContext).CommandName` to reach the parent ViewModel's commands
- **DataTemplate compiled binding cast bug**: In Avalonia 11, `$parent[ItemsControl].((vm:Type)DataContext).Command` can crash at runtime with `Unable to resolve type vm:Type` when used in a Window's DataTemplate. Fix: use `x:CompileBindings="False"` on the DataTemplate and remove the cast: `$parent[ItemsControl].DataContext.Command`. UserControl DataTemplates seem unaffected.
- **TerminalBuffer batching**: BufferChanged event is now batched via a 16ms Timer (60fps). ProcessEvent sets a dirty flag; the timer fires the event. Resize still fires immediately since it's infrequent and the view needs prompt notification.
- **IFileSystemService.GetFileSizeAsync**: Added for large file detection. Uses `FileInfo.Length` synchronously wrapped in `Task.FromResult`. NSubstitute returns 0L by default for unmocked calls, so existing tests don't break.
- **Search KeyBinding**: Avalonia's `<TextBox.KeyBindings><KeyBinding Gesture="Enter" Command="{Binding ...}" /></TextBox.KeyBindings>` pattern used for Enter-to-search
- **FileExplorer filtering**: TreeView binds to FilteredRootNodes (not RootNodes). RootNodes is the source of truth; FilteredRootNodes is recomputed on FilterText change via `partial void OnFilterTextChanged`. Recursive filtering creates new FileNodeViewModel clones so the original tree isn't mutated.
- **ShowHiddenFiles toggle**: Passes null for hiddenPatterns to GetDirectoryTree when enabled, uses the original patterns when disabled. The `_hiddenPatterns` field stores the original patterns from LoadDirectory.
- **Git status mapping**: GitFileStatusKind enum values map to single-char indicators (M/A/D/U/R/C) applied recursively to the FileNodeViewModel tree via FullPath matching.
- **OSC title updates**: VtParser emits SetTitle events for OSC codes 0 and 2. TerminalView code-behind subscribes to the parser's EventReceived, checks for SetTitle action, and calls TerminalSessionViewModel.SetTitle(). TerminalTabViewModel subscribes to session's PropertyChanged to sync its own Title.
- **Terminal copy/paste**: Selection tracked via mouse drag on TerminalHost panel. Pixel coords converted to cell coords using the same font metrics as RecalculateSize. Ctrl+C with active selection copies; Ctrl+C without selection falls through to send SIGINT bytes. Ctrl+V pastes from clipboard via TopLevel.Clipboard API.
- **Claude border colors**: Active=#007ACC (blue), Waiting=#CCA700 (amber), Inactive=Transparent. Defined in code-behind (UpdateClaudeBorder), with ClaudeInactiveColor resource for AXAML initial state.
- **Terminal deferred start**: Terminal must NOT start before the view subscribes to OutputReceived — any output before subscription is lost (cmd.exe prompt, etc.). Use `DeferStart(dir, shell)` in factory, then `StartIfPending(rows, cols)` in RecalculateSize after layout provides valid bounds. This ensures the view receives all output from the very first byte.
- **Terminal resize guard**: RecalculateSize must guard against zero/tiny bounds (before layout completes). Without this, buffer resizes to 1x1, all content scrolls off, and cmd.exe doesn't redraw on ConPTY resize. Guard: skip if bounds < 2 cells in either dimension.
- **OnBufferChanged trimming**: When building display text, track `lineStart = sb.Length` per row. Don't use `row * _buffer.Cols` — rows vary in length after trimming previous rows' trailing spaces.

## Security Hardening Notes
- **Regex timeout**: SearchService uses `TimeSpan.FromSeconds(2)` as 3rd arg to `new Regex()`. Catches `RegexMatchTimeoutException` per-file to skip problem files rather than abort entire search.
- **OSC string limit**: VtParser caps OSC strings at 4096 chars. Beyond that, clears buffer and returns to Ground state. Prevents malicious terminal output from consuming unbounded memory.
- **Bracketed paste**: Terminal paste wraps clipboard text in `\x1b[200~...\x1b[201~`. Modern shells (bash 4.4+, zsh, fish) honor this and won't execute pasted newlines as commands.
- **Shell allowlist**: Both WindowsTerminalService and LinuxTerminalService validate the shell executable name against a whitelist. Rooted paths must also exist on disk. This prevents settings file poisoning from executing arbitrary binaries.
- **ClaudeCodeDetector parent walk**: On Linux, reads `/proc/{pid}/stat` field 4 (ppid) and walks up the tree. On Windows, falls back to returning 0 (parent PID requires NtQueryInformationProcess P/Invoke, not yet implemented). Uses `HashSet<int>` visited set to prevent infinite loops.
- **InternalsVisibleTo**: `Workbench.Services.csproj` exposes internals to `Workbench.Services.Tests` via `<InternalsVisibleTo>` in csproj (not AssemblyInfo.cs). Similarly `Workbench.ViewModels.csproj` exposes to `Workbench.ViewModels.Tests`.
- **Debounce timer testing**: Use internal constructor with short debounce (50ms) + `Task.Delay(150)` to test timer-based behavior. Avoids flaky tests while keeping real timer behavior. The `<InternalsVisibleTo>` in csproj must be in `<ItemGroup>`, not `<PropertyGroup>`.
- **CommunityToolkit.Mvvm partial OnChanged**: For `[ObservableProperty]` fields, the source generator creates `partial void On{Name}Changed({Type} value)` methods. These are ideal hooks for debounce triggers.
- **Avalonia KeyBinding x:Name**: `KeyBinding` does not support `x:Name` — use `KeyDown` handler in code-behind for custom key handling instead.
- **Terminal keyboard input**: Use a hidden `TextBox` (Opacity=0, transparent everything) as an input sink. Subscribe to its `KeyDown` and `TextInput` events via `AddHandler` with `RoutingStrategies.Tunnel` to intercept BEFORE the TextBox processes them. Focus the TextBox on terminal area click. A plain `Panel` with `Focusable=True` does NOT reliably generate `TextInput` events. Clear the TextBox text after each input to prevent accumulation.
- **Lazy tree loading pattern**: `FileNodeViewModel.FromShallowModel()` creates nodes with a `LoadingPlaceholder` sentinel child for dirs with HasChildren=true. `ExpandRequested` event fires from `partial void OnIsExpandedChanged(true)` to trigger `LoadChildren()`. `IsChildrenLoaded` flag prevents re-fetching.
- **IDiagnosticsAggregator wiring**: Threaded through MainWindowViewModel → ProjectTabViewModel → EditorViewModel. RunDiagnosticsAsync is called after OpenFileAsync and ReloadTabAsync. Failures are silently swallowed (diagnostics are non-critical).
- **Terminal session creation**: Requires Func<TerminalSessionViewModel> factory passed to ProjectTabViewModel. The factory is created in MainWindowViewModel.OpenProject() as a local function that calls IShellDetector.GetDefaultShell() and session.Start(). MS DI doesn't auto-resolve Func<T> — must register Func<ITerminalService> and Func<IClaudeCodeDetector> explicitly.
- **ConPTY process attachment**: MUST use `CreateProcessW` with `EXTENDED_STARTUPINFO_PRESENT` flag and `STARTUPINFOEX` containing `PROC_THREAD_ATTRIBUTE_PSEUDOCONSOLE`. Using `Process.Start()` creates a separate console window NOT attached to the ConPTY. Also, FileStream for pipe I/O must be persistent (created once in Start()), NOT `using` per-write call — `using` closes the pipe handle after first write.
- **ConPTY + WinExe (CRITICAL)**: WinExe apps start without a console. ConPTY on Windows 11 (build 26200+) requires the parent process to have an allocated console, or child shell processes (cmd.exe, PowerShell) exit immediately with ExitCode=0. Fix: call `AllocConsole()` then `ShowWindow(GetConsoleWindow(), SW_HIDE)` before `CreatePseudoConsole`. This is a once-per-process operation (use a static flag). cmd.exe is also broken with ConPTY on Win11 — prefer PowerShell.
- **ConPTY pipe handles**: Keep all four pipe handles alive (inputReadSide, inputWriteSide, outputReadSide, outputWriteSide). ConPTY may not duplicate handles on all Windows versions. Also keep the native process handle (hProcess from CreateProcessW) — closing it prematurely can cause child exit on some builds.
- **Path.GetFileName trailing separator**: `Path.GetFileName("C:\\foo\\bar\\")` returns `""`. Use `new DirectoryInfo(path).Name` instead to reliably get the folder name regardless of trailing separators.
- **Don't over-fix during cleanup**: When removing diagnostic logging, ONLY remove Log() calls. Don't simultaneously add new features (AllocConsole, shell preference changes, thread marshaling changes, DataContext guards). Each change should be tested independently.
- **TreeView file selection**: Avalonia TreeView has no built-in command binding for selection. Use DoubleTapped event in code-behind to invoke the SelectFileCommand. Single-click expands/collapses directories.
- **Project tab switching**: Project tab buttons in ItemsControl DataTemplate need `$parent[ItemsControl].((vm:MainWindowViewModel)DataContext).SwitchProjectCommand` pattern to reach parent VM.
- **Nullable property path bindings**: `FallbackValue` does NOT prevent Avalonia from logging binding errors when an intermediate path segment is null (e.g., `ActiveTab.Content` when `ActiveTab` is null). The proper fix is to wrap the element in a `ContentControl` with a `DataTemplate` — when Content is null, the template isn't instantiated, so no bindings are evaluated and no errors occur. Bindings inside the DataTemplate then use direct property access (e.g., `{Binding Content}` instead of `{Binding ActiveTab.Content}`).
- **PTY NuGet package**: Use the `PTY` package (v1.0.3 by gsw945) for cross-platform terminal support instead of manual ConPTY P/Invoke. It wraps Microsoft's vs-pty.net and handles all platform complexity. API: `PtyProvider.SpawnAsync()` returns `IPtyConnection` with `ReaderStream`, `WriterStream`, `Resize()`, `Kill()`, `ProcessExited` event.
- **Active tab styling in DataTemplate**: Can't use converters with DynamicResource brush properties. Use `Tag` binding with Style selector instead: `<Border.Tag><Binding Path="IsActive" /></Border.Tag>` and `<Style Selector="Border#TabBorder[Tag=True]"><Setter Property="Background" Value="{DynamicResource ...}" /></Style>`.
- **Markdig type ambiguity**: `Inline` exists in both `Avalonia.Controls.Documents` and `Markdig.Syntax.Inlines`. Use fully qualified `Markdig.Syntax.Inlines.Inline` in method parameters.
- **Binding negation `!` unreliable for null checks**: `IsVisible="{Binding !ActiveTab}"` doesn't work reliably with nullable reference types. Use `IsVisible="{Binding ActiveTab, Converter={x:Static ObjectConverters.IsNull}}"` instead.
- **AvaloniaEdit text not showing**: Must set `_editor.Document.Text` in `OnAttachedToVisualTree` as well as `OnPropertyChanged`. Property changes before visual attachment don't render — the document needs to be updated after the control is fully attached.
- **Documentation maintenance**: All docs in `docs/` directory must be kept under 500 lines. Split large files and add cross-references. Update docs when code changes.
