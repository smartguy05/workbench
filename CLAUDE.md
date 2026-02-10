# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## CRITICAL: Memory Files

**ALWAYS update the `.memories/` directory files when relevant.** These files track project state across sessions:

| File | Purpose | When to Update |
|------|---------|----------------|
| `.memories/completed.md` | Completed tasks by phase | When finishing ANY task, feature, or fix |
| `.memories/todos.md` | Remaining tasks and tech debt | When adding, completing, or deprioritizing tasks |
| `.memories/notes.md` | Issues, gotchas, lessons learned | When encountering bugs, workarounds, or patterns |

**Rules:**
1. Update these files **AT ALL TIMES** - they are the project's memory
2. Update `completed.md` immediately after finishing a task (not at end of session)
3. Update `todos.md` to check off completed items and add new discovered tasks
4. Update `notes.md` with any issue you debug/solve that others might hit
5. Keep entries concise but descriptive - future you needs to understand
6. Periodically prune the todos file to remove old completed items
7. Periodically summarize and prune completed.td to keep the file size small

## Project

Workbench is a cross-platform (Windows + Linux) desktop application built with C#/.NET 8 and Avalonia UI. It is a lightweight, terminal-first workspace manager designed for developers using Claude Code CLI. See `docs/prd.md` for the full product requirements.

## Build Commands

```bash
dotnet build Workbench.sln                    # Build entire solution
dotnet run --project src/Workbench.App        # Run the application
dotnet test                                    # Run all tests
dotnet test tests/Workbench.Core.Tests        # Run a single test project
dotnet test --filter "FullyQualifiedName~TestName"  # Run a single test
dotnet publish src/Workbench.App -c Release -r win-x64 --self-contained  # Publish for Windows
dotnet publish src/Workbench.App -c Release -r linux-x64 --self-contained  # Publish for Linux
```

## Architecture

Five-project solution following MVVM with dependency injection:

```
Workbench.Core          → Models, interfaces, events (zero dependencies)
Workbench.Services      → Implementations: FileSystem, Git (LibGit2Sharp), Settings, Diagnostics
Workbench.Terminal      → PTY management: ConPTY on Windows, forkpty on Linux (P/Invoke)
Workbench.ViewModels    → All ViewModels (CommunityToolkit.Mvvm), platform-agnostic
Workbench.App           → Avalonia UI views, DI setup, themes, assets
```

**Dependency flow:** App → ViewModels → Core, App → Services → Core, App → Terminal

**Key patterns:**
- All services defined as interfaces in `Workbench.Core/Interfaces/`, implemented in `Workbench.Services/` or `Workbench.Terminal/`
- `IDiagnosticsProvider` uses a provider pattern — multiple providers registered in DI, aggregated by the editor. Designed for future LSP extensibility.
- Terminal splits use a recursive `TerminalSplitViewModel` tree (leaf = terminal session, node = horizontal/vertical split)
- File watching is debounced (300ms) to handle rapid Claude Code edits
- Claude Code detection polls child process trees every 2-3 seconds
- Code-behind is acceptable for AvaloniaEdit TextMate setup and terminal control wiring; all business logic stays in ViewModels

## Build Configuration

- `Directory.Build.props`: net8.0, C# 12, nullable enabled, TreatWarningsAsErrors
- `Directory.Packages.props`: Central package version management — all NuGet versions declared centrally
- Settings persist to `%APPDATA%/Workbench/settings.json` (Windows) or `~/.config/workbench/settings.json` (Linux)

## Test-Driven Development (TDD)

**All code changes MUST follow TDD practices.** This is non-negotiable.

**Workflow — Red, Green, Refactor:**
1. **Red:** Write failing tests FIRST that define the expected behavior before writing any implementation code
2. **Green:** Write the minimum implementation code needed to make the tests pass
3. **Refactor:** Clean up the implementation while keeping all tests green

**Rules:**
- Every new feature, bug fix, or behavior change requires corresponding tests BEFORE implementation
- Never write implementation code without a failing test that demands it
- Tests go in the matching test project (e.g., `Workbench.Core` → `tests/Workbench.Core.Tests`)
- Use xUnit for test framework, NSubstitute for mocking, FluentAssertions where helpful
- Test names follow the pattern: `MethodName_Scenario_ExpectedResult`
- Aim for unit tests on all public methods in Services, ViewModels, and Core
- Integration tests for cross-layer behavior (e.g., settings persistence, file watching)
- Run `dotnet test` and confirm all tests pass before considering any task complete
- If fixing a bug, first write a test that reproduces the bug, then fix it

**What to test:**
- All ViewModel commands and state transitions
- All service implementations against their interface contracts
- Model validation and edge cases
- Error handling paths

**What NOT to test:**
- Avalonia UI views/code-behind (test the ViewModel instead)
- Platform-specific P/Invoke wrappers (tested manually)
- Trivial property getters/setters with no logic

## Platform Notes

- Windows terminal uses ConPTY (requires Windows 10 1809+)
- Linux terminal uses forkpty via P/Invoke
- Shell detection: `COMSPEC` on Windows (fallback: cmd.exe), `SHELL` on Linux (fallback: /bin/bash)
- Platform-specific PTY code is isolated in `Workbench.Terminal/Interop/`

## Documentation

Comprehensive documentation is in the `docs/` directory. **Always keep documentation updated when making code changes.**

### Documentation Structure

```
docs/
├── README.md                    # Documentation index
├── prd.md                       # Product requirements
├── architecture/                # Technical architecture
│   ├── overview.md              # High-level architecture
│   ├── core-models.md           # Models, interfaces, enums
│   ├── services.md              # Service implementations
│   ├── viewmodels.md            # MVVM layer
│   ├── terminal.md              # PTY integration
│   └── app-layer.md             # UI, themes, DI
├── features/                    # Feature guides
│   ├── editor.md                # Syntax highlighting, tabs
│   ├── file-explorer.md         # Tree view, filtering
│   ├── terminal.md              # PTY, splits, Claude detection
│   ├── search.md                # Full-text search
│   ├── git-integration.md       # Status, diffs, staging
│   └── theming.md               # Built-in and custom themes
├── development/                 # Developer guides
│   ├── getting-started.md       # Setup, build, run
│   ├── testing.md               # TDD practices
│   ├── patterns.md              # Design patterns
│   └── gotchas.md               # Common issues
└── roadmap/
    └── future-work.md           # Remaining and planned work
```

### Documentation Rules

1. **Keep files under 500 lines** - Split large documents into multiple files
2. **Add cross-references** - Link to related documentation
3. **Update with code changes** - Documentation must stay in sync with code
4. **Use tables and code examples** - Make content scannable and practical

### Key Documentation Links

| Topic | Document |
|-------|----------|
| Architecture | `docs/architecture/overview.md` |
| Common Gotchas | `docs/development/gotchas.md` |
| Testing | `docs/development/testing.md` |
| Design Patterns | `docs/development/patterns.md` |
| Future Work | `docs/roadmap/future-work.md`
