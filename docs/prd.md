# Workbench - Product Requirements Document

## 1. Overview

### 1.1 Product Name
**Workbench**

### 1.2 Purpose
Workbench is a lightweight, terminal-first desktop workspace manager designed for developers who use AI-assisted coding tools like Claude Code CLI. It fills the gap between a full IDE and a bare terminal by providing the essential features needed when AI handles most code writing: multi-project management, embedded terminals, file browsing/editing, and git change review — all in a single, focused application.

### 1.3 Problem Statement
Developers using Claude Code CLI face several workflow friction points:
- **No multi-project view:** Working on multiple codebases requires multiple terminal windows with no unified workspace.
- **No file context:** Claude Code operates in the terminal, but developers need to see file trees, open files, and review changes visually.
- **Terminal management:** Running multiple Claude Code instances on the same codebase (or across codebases) requires manual terminal juggling.
- **Change review:** After Claude Code makes changes, developers must switch to a separate tool (VS Code, git CLI) to review diffs.
- **Overhead of full IDEs:** VS Code and JetBrains IDEs are heavy, with features that overlap or conflict with Claude Code's capabilities.

### 1.4 Target Users
- Developers who primarily use Claude Code CLI for writing and modifying code
- Developers who work on multiple codebases simultaneously
- Developers who want a lightweight alternative to full IDEs when AI handles most editing
- Power users comfortable with terminal-based workflows

### 1.5 Target Platforms
| Platform | Priority | Notes |
|----------|----------|-------|
| Windows 10/11 (x64) | **Required** | Primary development platform |
| Ubuntu 22.04+ (x64) | **Required** | Linux support via Avalonia |
| macOS (x64/ARM) | Nice-to-have | Avalonia supports macOS; lower priority |

---

## 2. Goals and Non-Goals

### 2.1 Goals
- Provide a unified workspace for managing multiple codebases with tabbed navigation
- Embed fully functional terminal emulators that support Claude Code CLI
- Enable multiple terminal instances per project with tab and split layouts
- Detect and display Claude Code session status within terminals
- Offer a code editor with syntax highlighting for 50+ languages
- Provide global search across files with regex support
- Display git changed files with diff viewing
- Auto-refresh file views when external tools (Claude Code) modify files
- Run cross-platform on Windows and Linux with a single codebase
- Keep the application lightweight and fast-launching

### 2.2 Non-Goals
- **Not a full IDE:** No IntelliSense, refactoring tools, debugger integration, or build system integration at launch
- **Not a Claude Code controller:** The app detects and displays Claude Code status but does not programmatically control Claude Code sessions — it provides awareness, not automation
- **Not a version control client:** No commit, push, pull, branch management, or merge conflict resolution — only viewing changed files and diffs
- **Not a text editor replacement:** While files are editable, the editor is not intended to compete with VS Code, Vim, or Emacs in features
- **Not a collaboration tool:** No real-time collaboration, shared sessions, or cloud sync

---

## 3. User Stories

### 3.1 Project Management
| ID | Story | Priority |
|----|-------|----------|
| PM-1 | As a developer, I want to open a folder as a project so that I can see its file structure and work within it. | P0 |
| PM-2 | As a developer, I want to open multiple folders as separate project tabs so that I can work on multiple codebases simultaneously. | P0 |
| PM-3 | As a developer, I want to switch between project tabs so that I can quickly context-switch between codebases. | P0 |
| PM-4 | As a developer, I want to close a project tab when I'm done with it. | P0 |
| PM-5 | As a developer, I want my open projects to be restored when I relaunch the application so that I don't have to re-open everything. | P1 |

### 3.2 File Explorer
| ID | Story | Priority |
|----|-------|----------|
| FE-1 | As a developer, I want to see a tree view of all files and folders in my project so that I can navigate the codebase. | P0 |
| FE-2 | As a developer, I want to create new files and folders via the file explorer so that I can scaffold new code. | P0 |
| FE-3 | As a developer, I want to rename files and folders so that I can reorganize my codebase. | P0 |
| FE-4 | As a developer, I want to delete files and folders (with confirmation) so that I can clean up my codebase. | P0 |
| FE-5 | As a developer, I want to click a file to open it in the editor so that I can view or edit its contents. | P0 |
| FE-6 | As a developer, I want the file tree to auto-refresh when files change on disk so that I see accurate state after Claude Code makes changes. | P0 |
| FE-7 | As a developer, I want to search/filter files in the explorer so that I can quickly find files by name. | P1 |
| FE-8 | As a developer, I want to see git status indicators (modified, added, deleted) on files in the tree so that I know what has changed. | P1 |
| FE-9 | As a developer, I want common directories (.git, node_modules, bin, obj) to be hidden by default with an option to show them. | P1 |

### 3.3 Code Editor
| ID | Story | Priority |
|----|-------|----------|
| ED-1 | As a developer, I want to view files with syntax highlighting so that I can read code comfortably. | P0 |
| ED-2 | As a developer, I want to edit and save files so that I can make quick manual changes. | P0 |
| ED-3 | As a developer, I want to have multiple files open in tabs so that I can switch between files. | P0 |
| ED-4 | As a developer, I want to see a dirty indicator on tabs with unsaved changes so that I know which files need saving. | P0 |
| ED-5 | As a developer, I want the editor to reload files that were modified externally so that I see the latest content after Claude Code edits. | P0 |
| ED-6 | As a developer, I want to see line numbers so that I can reference specific lines. | P0 |
| ED-7 | As a developer, I want basic code diagnostics (JSON/XML validation, TODO markers) so that I catch obvious errors. | P1 |
| ED-8 | As a developer, I want the editor to use a monospace font with a dark theme so that it's comfortable for coding. | P1 |
| ED-9 | As a developer, I want the diagnostics system to be extensible so that LSP support can be added later. | P2 |

### 3.4 Terminal
| ID | Story | Priority |
|----|-------|----------|
| TM-1 | As a developer, I want a terminal to automatically open in my project's root directory so that I can immediately run commands. | P0 |
| TM-2 | As a developer, I want to open additional terminal instances in the same project so that I can run multiple Claude Code sessions or commands. | P0 |
| TM-3 | As a developer, I want terminal tabs so that I can organize multiple terminals per project. | P0 |
| TM-4 | As a developer, I want to split terminals horizontally or vertically so that I can see multiple terminals at once. | P0 |
| TM-5 | As a developer, I want the terminal to support colors, cursor movement, and escape sequences so that CLI tools (including Claude Code) render correctly. | P0 |
| TM-6 | As a developer, I want to resize the terminal panel and have the terminal re-flow so that I can adjust my layout. | P0 |
| TM-7 | As a developer, I want to close individual terminals and terminal tabs. | P0 |
| TM-8 | As a developer, I want the terminal to use the system's default shell (cmd/PowerShell on Windows, bash/zsh on Linux). | P1 |
| TM-9 | As a developer, I want to copy and paste text in the terminal. | P1 |

### 3.5 Claude Code Awareness
| ID | Story | Priority |
|----|-------|----------|
| CC-1 | As a developer, I want to see which terminals have an active Claude Code session so that I can track where my AI assistants are running. | P0 |
| CC-2 | As a developer, I want to see a visual indicator (status badge and colored border) on terminals running Claude Code so that I can distinguish them from regular terminals at a glance. | P0 |
| CC-3 | As a developer, I want to see Claude Code's current status (active/idle/waiting for input) so that I know when it needs my attention. | P1 |
| CC-4 | As a developer, I want the terminal tab title to update to reflect that Claude Code is running so that I can identify CC terminals in the tab strip. | P1 |

### 3.6 Search Across Files
| ID | Story | Priority |
|----|-------|----------|
| SR-1 | As a developer, I want to search for text across all files in my project so that I can find code references quickly. | P0 |
| SR-2 | As a developer, I want search results displayed in a list showing file name, line number, and matching line so that I can scan results efficiently. | P0 |
| SR-3 | As a developer, I want to click a search result to open the file at the matching line in the editor. | P0 |
| SR-4 | As a developer, I want to use regular expressions in my search so that I can find complex patterns. | P1 |
| SR-5 | As a developer, I want to filter search by file type/glob pattern so that I can narrow results to relevant files. | P1 |
| SR-6 | As a developer, I want search results to update live as I type (debounced) so that I get instant feedback. | P2 |

### 3.7 Git Integration
| ID | Story | Priority |
|----|-------|----------|
| GI-1 | As a developer, I want to see a list of changed files (modified, added, deleted, untracked) so that I can review what Claude Code changed. | P0 |
| GI-2 | As a developer, I want to click a changed file to see its diff so that I can review the specific changes. | P0 |
| GI-3 | As a developer, I want to see the current branch name so that I know which branch I'm on. | P0 |
| GI-4 | As a developer, I want the git status to auto-refresh when files change so that I always see the current state. | P1 |
| GI-5 | As a developer, I want to stage and unstage individual files so that I can prepare commits. | P2 |
| GI-6 | As a developer, I want to discard changes to a file so that I can revert unwanted modifications. | P2 |

### 3.8 General / UX
| ID | Story | Priority |
|----|-------|----------|
| UX-1 | As a developer, I want a dark theme by default so that the app is comfortable for extended use. | P0 |
| UX-2 | As a developer, I want to toggle panels (file explorer, terminal, git) on and off so that I can maximize screen real estate. | P1 |
| UX-3 | As a developer, I want keyboard shortcuts for common actions so that I can work efficiently. | P1 |
| UX-4 | As a developer, I want the window size, position, and panel layout to persist across sessions. | P1 |
| UX-5 | As a developer, I want a light theme option. | P2 |
| UX-6 | As a developer, I want the app to launch quickly (under 3 seconds on modern hardware). | P1 |

---

## 4. Functional Requirements

### 4.1 Application Shell

**FR-4.1.1** The application shall display a tab strip across the top of the window. Each tab represents one open project (folder).

**FR-4.1.2** The application shall support opening a new project via a folder picker dialog, accessible from a "+" button on the tab strip and a keyboard shortcut.

**FR-4.1.3** Switching tabs shall switch the entire workspace context: file explorer, editor tabs, terminal sessions, and git panel all change to reflect the selected project.

**FR-4.1.4** The application shall display a status bar at the bottom showing: current cursor position (line/column), file encoding, detected language, current git branch, and diagnostic summary (error/warning counts).

### 4.2 File Explorer

**FR-4.2.1** The file explorer shall display the project's directory structure as a collapsible tree view in a panel on the left side of the window.

**FR-4.2.2** The file explorer shall support the following operations via right-click context menu:
- New File (prompts for file name)
- New Folder (prompts for folder name)
- Rename (prompts for new name)
- Delete (prompts for confirmation)
- Refresh

**FR-4.2.3** Single-clicking a file in the explorer shall open it in the code editor.

**FR-4.2.4** The file explorer shall monitor the file system for changes and update the tree within 500ms of any change (debounced to prevent rapid updates from Claude Code edits).

**FR-4.2.5** The file explorer shall hide the following directories by default: `.git`, `node_modules`, `bin`, `obj`, `.vs`, `__pycache__`, `.idea`, `.vscode`. This list shall be configurable.

**FR-4.2.6** The file explorer shall display file-type icons based on file extension.

**FR-4.2.7** The file explorer panel shall be resizable via a drag handle and collapsible.

### 4.3 Code Editor

**FR-4.3.1** The editor shall support syntax highlighting for at least the following languages: C#, JavaScript, TypeScript, Python, Java, Go, Rust, C/C++, HTML, CSS, JSON, XML, YAML, Markdown, SQL, Shell/Bash, PowerShell, Dockerfile, and TOML.

**FR-4.3.2** The editor shall display line numbers in a gutter on the left.

**FR-4.3.3** The editor shall support standard text editing operations: typing, selection, cut/copy/paste, undo/redo, find/replace.

**FR-4.3.4** Open files shall be displayed as tabs above the editor area. Each tab shows the file name and a close button. Tabs with unsaved changes shall display a visual indicator (e.g., a dot).

**FR-4.3.5** The editor shall save the current file on Ctrl+S (Cmd+S on Mac).

**FR-4.3.6** When an open file is modified externally:
- If the editor buffer is clean (no unsaved changes), the file shall be automatically reloaded.
- If the editor buffer is dirty (has unsaved changes), the user shall be prompted to reload or keep their version.

**FR-4.3.7** The editor shall provide basic diagnostics:
- JSON syntax validation (parse errors shown inline)
- XML syntax validation (parse errors shown inline)
- TODO/FIXME/HACK comment highlighting
- Diagnostics shall appear as underline markers in the editor and in a summary in the status bar.

**FR-4.3.8** The diagnostics system shall be designed with a provider interface (`IDiagnosticsProvider`) so that Language Server Protocol (LSP) integration can be added in the future without refactoring.

**FR-4.3.9** The editor shall use a monospace font (preferring Cascadia Code, falling back to Consolas on Windows, monospace on Linux).

### 4.4 Terminal

**FR-4.4.1** When a project is opened, one terminal session shall be automatically created in the project's root directory.

**FR-4.4.2** The terminal shall use a native pseudo-terminal (PTY) implementation:
- Windows: ConPTY (CreatePseudoConsole API, requires Windows 10 version 1809+)
- Linux: forkpty system call

**FR-4.4.3** The terminal shall correctly render VT100/ANSI escape sequences including: cursor movement, colors (16 + 256 + truecolor), text attributes (bold, italic, underline), alternate screen buffer, and scrollback.

**FR-4.4.4** Terminal sessions shall be organized in tabs within the terminal panel. Users can create new terminal tabs and close existing ones.

**FR-4.4.5** Within a terminal tab, users shall be able to split the view:
- **Horizontal split:** Two terminals stacked vertically
- **Vertical split:** Two terminals side by side
- Splits shall be recursive (a split pane can be further split).
- Split ratios shall be adjustable via drag handles.

**FR-4.4.6** The terminal shall detect and use the system's default shell:
- Windows: `COMSPEC` environment variable (default: `cmd.exe`), with option to use PowerShell
- Linux: `SHELL` environment variable (default: `/bin/bash`)

**FR-4.4.7** The terminal shall support resizing: when the terminal panel or split panes are resized, the PTY shall be notified of the new dimensions so the shell reflows text correctly.

**FR-4.4.8** When a terminal process exits, the terminal pane shall display an exit message and allow the user to restart a new session in the same pane.

**FR-4.4.9** The terminal shall support text selection for copy/paste operations.

**FR-4.4.10** The terminal panel shall be resizable via a drag handle at its top edge and collapsible.

### 4.5 Claude Code Awareness

**FR-4.5.1** The application shall detect when Claude Code is running inside a terminal session by monitoring the child process tree of the terminal's shell process for a process named `claude` (or matching known Claude Code process signatures).

**FR-4.5.2** When Claude Code is detected in a terminal, the terminal tab shall display a visual indicator:
- A status badge icon (e.g., a small AI/sparkle icon) on the terminal tab
- A colored border on the terminal pane (accent color when active, muted when idle)

**FR-4.5.3** The Claude Code status shall be classified into the following states:
- **Active:** Claude Code process is running and producing output (border: accent blue)
- **Waiting:** Claude Code process is running but idle/awaiting user input (border: amber/yellow)
- **Inactive:** Claude Code process is not detected (no border, no badge)

**FR-4.5.4** The terminal tab title shall be augmented when Claude Code is detected. For example, a tab titled "Terminal 1" shall display as "Terminal 1 (Claude)" or show an icon prefix.

**FR-4.5.5** Process detection shall be performed by polling at a reasonable interval (every 2-3 seconds) to avoid excessive resource usage. Detection shall use platform-appropriate APIs:
- Windows: `System.Diagnostics.Process` to enumerate child processes via parent PID
- Linux: Reading `/proc/<pid>/children` or parsing process tree

**FR-4.5.6** The status bar shall display a summary of Claude Code activity across all terminals in the current project (e.g., "CC: 2 active" or "CC: idle").

### 4.6 Search Across Files

**FR-4.6.1** The application shall provide a global search feature accessible via Ctrl+Shift+F that searches across all files in the current project.

**FR-4.6.2** The search UI shall be displayed as a panel (replacing or overlaying the file explorer on the left, or as a dropdown panel at the top of the editor area) containing:
- A search input field
- A toggle for case sensitivity
- A toggle for regex mode
- A file filter/glob pattern input (e.g., `*.cs`, `src/**/*.ts`)
- A results list

**FR-4.6.3** Search results shall be displayed as a grouped list:
- Grouped by file path
- Each result shows: line number, and the matching line with the search term highlighted
- Total match count displayed at the top

**FR-4.6.4** Clicking a search result shall open the file in the editor and scroll to the matching line, with the match highlighted.

**FR-4.6.5** Search shall respect the file explorer's exclusion patterns (e.g., skip `node_modules`, `.git`, `bin`, `obj`).

**FR-4.6.6** Search shall be performed asynchronously on a background thread to avoid blocking the UI. For large projects, results shall stream in progressively.

**FR-4.6.7** Search shall support both literal text matching (default) and regular expression matching (when regex toggle is enabled).

**FR-4.6.8** (P2) Search results shall update live as the user types, with a debounce of 300ms.

### 4.7 Git Integration

**FR-4.7.1** When a project folder is (or is within) a git repository, the git panel shall be available.

**FR-4.7.2** The git panel shall display:
- The current branch name
- A list of staged changes (files added to the index)
- A list of unstaged changes (modified, deleted, and untracked files)
- Each file entry shows: file name, relative path, and status indicator (M=Modified, A=Added, D=Deleted, U=Untracked, R=Renamed)

**FR-4.7.3** Clicking a changed file in the git panel shall open a diff view showing the differences between the working directory version and the HEAD version.

**FR-4.7.4** The diff viewer shall display:
- Side-by-side comparison (old on left, new on right)
- Color-coded lines: green for additions, red for deletions, gray for context
- Synchronized scrolling between the two sides
- Line numbers for both versions

**FR-4.7.5** The git panel shall refresh automatically when file changes are detected within the repository (including changes to the `.git` directory).

**FR-4.7.6** The git panel shall be on the right side of the window, resizable and collapsible.

**FR-4.7.7** (P2) Users shall be able to stage, unstage, and discard changes to individual files from the git panel.

### 4.8 Settings and Persistence

**FR-4.8.1** Application settings shall be persisted in a JSON file at a platform-appropriate location:
- Windows: `%APPDATA%/Workbench/settings.json`
- Linux: `~/.config/workbench/settings.json`

**FR-4.8.2** The following settings shall be persisted:
- Window size and position
- Panel sizes (file explorer width, terminal panel height, git panel width)
- Panel visibility states
- List of open projects (for session restore)
- Active project tab
- Theme selection (dark/light)
- Hidden directory patterns for file explorer
- Preferred shell override (optional)
- Font size

**FR-4.8.3** On application startup, the previous session shall be restored: all previously open projects are reopened with their respective tabs.

---

## 5. Non-Functional Requirements

### 5.1 Performance

**NFR-5.1.1** The application shall launch and display the main window in under 3 seconds on hardware with an SSD and 8GB+ RAM.

**NFR-5.1.2** Opening a project folder with up to 10,000 files shall populate the file explorer within 2 seconds.

**NFR-5.1.3** File system change notifications shall be reflected in the UI within 500ms (after debounce).

**NFR-5.1.4** Syntax highlighting shall be applied to files up to 1MB in size. Files larger than 1MB shall open in plain text mode with a notification.

**NFR-5.1.5** The terminal shall maintain responsive input/output with no perceptible lag during normal interactive use.

### 5.2 Reliability

**NFR-5.2.1** A crash in one terminal session shall not affect other terminal sessions or the application.

**NFR-5.2.2** Failing to load git status (e.g., corrupted repository) shall display an error in the git panel without crashing.

**NFR-5.2.3** The application shall gracefully handle file system permission errors with user-friendly error messages.

**NFR-5.2.4** Settings corruption shall result in fallback to defaults, not a crash.

### 5.3 Usability

**NFR-5.3.1** The default theme shall be dark, consistent with developer tool conventions.

**NFR-5.3.2** All interactive elements shall have keyboard shortcuts documented in a help reference.

**NFR-5.3.3** Destructive operations (delete files, discard changes) shall require user confirmation.

**NFR-5.3.4** The UI layout shall follow conventions familiar to VS Code users (file explorer left, editor center, terminal bottom, auxiliary panel right).

### 5.4 Portability

**NFR-5.4.1** The application shall be distributed as a self-contained single-file executable (no .NET runtime installation required).

**NFR-5.4.2** The application shall target .NET 8 (LTS) for long-term support.

**NFR-5.4.3** Platform-specific code (PTY implementation) shall be isolated behind interfaces to facilitate porting.

### 5.5 Extensibility

**NFR-5.5.1** The diagnostics system shall use a provider interface pattern that supports registering multiple providers, enabling future LSP integration without architectural changes.

**NFR-5.5.2** Services shall be registered via dependency injection, allowing individual components to be replaced or extended.

**NFR-5.5.3** Theme definitions shall be external XAML resources that can be modified or extended.

---

## 6. Technical Architecture

### 6.1 Technology Stack

| Component | Technology | Rationale |
|-----------|------------|-----------|
| Framework | Avalonia UI 11.x | Most mature cross-platform C# desktop framework; .NET MAUI lacks Linux support |
| Language | C# / .NET 8 | User preference; strong ecosystem; cross-platform via .NET |
| Code Editor | AvaloniaEdit + TextMateSharp | Port of proven AvalonEdit; TextMate grammars cover 50+ languages |
| Terminal | Native PTY (ConPTY/forkpty) | Avoids ~100MB browser engine dependency that xterm.js/WebView would require |
| Git | LibGit2Sharp | Managed wrapper around libgit2; no git CLI dependency |
| MVVM | CommunityToolkit.Mvvm | Source generators for boilerplate-free ViewModels |
| DI | Microsoft.Extensions.DependencyInjection | Standard .NET DI container |
| Logging | Serilog | Structured logging with file sink |
| Settings | System.Text.Json | Built-in, fast JSON serialization |

### 6.2 Project Structure

```
Workbench.sln
|
|-- src/
|   |-- Workbench.Core/          # Models, interfaces, events (zero dependencies)
|   |-- Workbench.Services/      # Service implementations (LibGit2Sharp, file system, settings)
|   |-- Workbench.Terminal/      # PTY process management, platform interop (P/Invoke)
|   |-- Workbench.ViewModels/    # All ViewModels (platform-agnostic, CommunityToolkit.Mvvm)
|   |-- Workbench.App/           # Avalonia UI views, startup, DI container, themes, assets
|
|-- tests/
|   |-- Workbench.Core.Tests/
|   |-- Workbench.Services.Tests/
|   |-- Workbench.ViewModels.Tests/
```

**Dependency flow:** App -> ViewModels -> Core, App -> Services -> Core, App -> Terminal

### 6.3 Key Architectural Patterns

**MVVM (Model-View-ViewModel):** All UI logic is in ViewModels. Views are XAML with data bindings. Code-behind is limited to UI-framework-specific initialization (TextMate grammar setup, terminal control wiring).

**Service Interfaces:** All services are defined as interfaces in Core and implemented in Services/Terminal. This enables unit testing with mocks and future implementation swaps.

**Recursive Split Layout:** Terminal splits use a recursive tree model (`TerminalSplitViewModel`). Each node is either a leaf (single terminal) or a split (two children with an orientation). This elegantly handles arbitrary nesting of splits.

**Debounced File Watching:** File system events are debounced (300ms) to collapse rapid changes (common when Claude Code edits multiple files) into single UI updates.

**Provider Pattern for Diagnostics:** Multiple `IDiagnosticsProvider` implementations can coexist. Results are aggregated by the editor. Adding LSP = implementing one new provider class.

---

## 7. UI/UX Specifications

### 7.1 Window Layout

```
+------------------------------------------------------------------+
| [Project 1] [Project 2] [+]                               [_][X] |
+----------+-----------------------------------+-------------------+
|          |                                   |                   |
| File     | [file1.cs] [file2.py] [x]         | Git Panel         |
| Explorer | +-------------------------------+ |                   |
| (tree)   | |                               | | Branch: main      |
|          | |     Code Editor                | |                   |
| or       | |     (AvaloniaEdit)             | | Staged Changes    |
|          | |                               | |   file1.cs [M]    |
| Search   | |                               | |                   |
| Results  | +-------------------------------+ | Changes           |
| (toggle) |                                   |   file2.py [M]    |
|          | [Term1] [*Term2 (CC)] [+] [H] [V] |   newfile.js [U]  |
| 260px    | +-------------------------------+ |                   |
| default  | |                               | | 300px default     |
| resize-  | |  Terminal  | Terminal          | | resizable         |
| able     | |  (split)   | (CC active)  [~] | | collapsible       |
|          | +-------------------------------+ |                   |
+----------+-----------------------------------+-------------------+
| Ln 42, Col 15 | UTF-8 | LF | C# | main | CC: 1 active | 0E 2W |
+------------------------------------------------------------------+

[~] = Claude Code status indicator (colored border on terminal pane)
[*]  = Claude Code badge on terminal tab
```

### 7.2 Panel Defaults

| Panel | Position | Default Size | Resizable | Collapsible | Visible by Default |
|-------|----------|-------------|-----------|-------------|-------------------|
| File Explorer | Left | 260px wide | Yes | Yes | Yes |
| Search Panel | Left (replaces explorer) | 260px wide | Yes | Yes | No (toggle via Ctrl+Shift+F) |
| Code Editor | Center | Fills remaining | Yes | No | Yes |
| Terminal Panel | Bottom (center) | 300px tall | Yes | Yes | Yes |
| Git Panel | Right | 300px wide | Yes | Yes | No |
| Status Bar | Bottom | Auto height | No | No | Yes |

### 7.3 Keyboard Shortcuts

| Action | Shortcut | Notes |
|--------|----------|-------|
| Open Folder | Ctrl+O | Opens folder picker |
| Save File | Ctrl+S | Saves active editor tab |
| Close Editor Tab | Ctrl+W | Closes active editor tab |
| Toggle File Explorer | Ctrl+B | Show/hide left panel |
| Toggle Terminal | Ctrl+` | Show/hide terminal panel |
| Toggle Git Panel | Ctrl+Shift+G | Show/hide right panel |
| New Terminal | Ctrl+Shift+T | Creates new terminal tab |
| Split Terminal Horizontal | -- | Button in terminal toolbar |
| Split Terminal Vertical | -- | Button in terminal toolbar |
| Switch Editor Tab | Ctrl+Tab | Cycles through open files |
| Find in File | Ctrl+F | Search within active editor |
| Search Across Files | Ctrl+Shift+F | Open global search panel |
| Go to Line | Ctrl+G | Jump to line number |

### 7.4 Theming

**Dark Theme (Default):**
- Background: #1E1E1E (editor), #252526 (panels), #333333 (tab bar)
- Foreground: #D4D4D4
- Accent: #007ACC
- Selection: #264F78
- Terminal background: #1E1E1E

**Light Theme:**
- Background: #FFFFFF (editor), #F3F3F3 (panels), #DDDDDD (tab bar)
- Foreground: #333333
- Accent: #007ACC
- Selection: #ADD6FF
- Terminal background: #FFFFFF

---

## 8. Constraints and Assumptions

### 8.1 Constraints
- **Windows 10 version 1809+** required for ConPTY terminal support
- **.NET 8 runtime** bundled via self-contained deployment (increases binary size ~60-80MB)
- **LibGit2Sharp native libraries** must be included for each target platform
- **No internet required** — the application functions entirely offline

### 8.2 Assumptions
- Users have a working terminal shell installed on their system (cmd.exe/PowerShell on Windows, bash on Linux)
- Users have git installed if they want git integration features (LibGit2Sharp bundles its own libgit2, but repository initialization is outside scope)
- File systems are local (no network drives or FUSE mounts guaranteed)
- Projects are reasonably sized (up to ~50,000 files; performance may degrade beyond this)

### 8.3 Dependencies
| Dependency | Version | License | Purpose |
|------------|---------|---------|---------|
| Avalonia | 11.x | MIT | UI framework |
| AvaloniaEdit | 11.x | MIT | Code editor control |
| TextMateSharp | 1.x | MIT | Syntax highlighting engine |
| TextMateSharp.Grammars | 1.x | MIT | Bundled language grammars |
| LibGit2Sharp | 0.31.x | MIT | Git operations |
| CommunityToolkit.Mvvm | 8.x | MIT | MVVM helpers |
| Microsoft.Extensions.DependencyInjection | 8.x | MIT | DI container |
| Serilog | 4.x | Apache-2.0 | Logging |

---

## 9. Future Considerations

These items are explicitly out of scope for the initial release but should be kept in mind during architecture and design:

### 9.1 Language Server Protocol (LSP) Support
The `IDiagnosticsProvider` interface is designed to support LSP. A future `LspDiagnosticsProvider` would launch LSP servers (e.g., `csharp-ls`, `typescript-language-server`) and translate their diagnostics. This could also enable go-to-definition, hover information, and autocomplete.

### 9.2 Integrated Source Control
Expand git integration beyond viewing changes to include: committing, pushing, pulling, branch creation/switching, merge conflict resolution, and git log visualization.

### 9.3 Extension System
A plugin architecture allowing third-party extensions for: custom themes, additional language support, tool integrations, and custom panels.

### 9.4 Remote Development
SSH-based remote file browsing and terminal sessions for working on remote servers.

### 9.5 Deep Claude Code Integration
Expand Claude Code awareness to full programmatic integration: sending prompts from editor context, dedicated Claude Code output panel, session management, and two-way communication.

### 9.6 Minimap
A minimap (code overview) in the editor gutter for large files.

---

## 10. Success Criteria

### 10.1 MVP (Minimum Viable Product)
All P0 user stories are implemented and functional:
- Open folders as project tabs and switch between them
- File explorer with CRUD operations and auto-refresh
- Code editor with syntax highlighting, tabs, and save
- Terminal with tabs and splits, running in project directory
- Claude Code detection with status badges and colored borders on terminals
- Global search across files with results list and click-to-open
- Git changed files list with diff viewing
- Dark theme
- Runs on Windows and Linux

### 10.2 Quality Gates
- Application launches in under 3 seconds
- No crashes during normal operation (file browsing, editing, terminal use, git viewing)
- Terminal correctly renders Claude Code CLI output (colors, interactive elements)
- Claude Code sessions are detected within 3 seconds of launch and status indicators display correctly
- Global search returns results within 2 seconds for projects with up to 10,000 files
- File explorer reflects external changes within 500ms
- All unit tests pass
- Clean build with zero warnings (TreatWarningsAsErrors enabled)

---

## 11. Glossary

| Term | Definition |
|------|-----------|
| **Claude Code** | Anthropic's CLI tool for AI-assisted coding that runs in a terminal |
| **PTY** | Pseudo-terminal; a virtual terminal device that allows programs to interact as if connected to a real terminal |
| **ConPTY** | Windows Pseudo Console API introduced in Windows 10 1809 |
| **forkpty** | Unix system call that creates a new process with a PTY |
| **LSP** | Language Server Protocol; a standardized protocol for code intelligence features |
| **TextMate Grammar** | A syntax definition format used for syntax highlighting in many editors |
| **MVVM** | Model-View-ViewModel; an architectural pattern separating UI from business logic |
| **VT100/ANSI** | Terminal escape sequence standards for controlling cursor, colors, and text formatting |
