# Architecture Overview

Workbench is a cross-platform desktop application built with C#/.NET 8 and Avalonia UI 11.x. It follows a clean layered architecture with strict dependency management.

## Solution Structure

```
Workbench.sln
├── src/
│   ├── Workbench.Core/           # Models, interfaces, enums (zero dependencies)
│   ├── Workbench.Services/       # Service implementations
│   ├── Workbench.Terminal/       # PTY management (ConPTY/forkpty)
│   ├── Workbench.ViewModels/     # MVVM business logic
│   └── Workbench.App/            # Avalonia UI, DI, themes
└── tests/
    ├── Workbench.Core.Tests/
    ├── Workbench.Services.Tests/
    └── Workbench.ViewModels.Tests/
```

## Dependency Flow

```
┌─────────────────────────────────────────────────────────────┐
│                     Workbench.App                            │
│         (Avalonia Views, DI Setup, Themes, Controls)         │
└──────────────────────────┬──────────────────────────────────┘
                           │
           ┌───────────────┼───────────────┐
           ▼               ▼               ▼
┌──────────────────┐ ┌──────────────┐ ┌──────────────────┐
│ Workbench.       │ │ Workbench.   │ │ Workbench.       │
│ ViewModels       │ │ Services     │ │ Terminal         │
│ (Business Logic) │ │ (File, Git)  │ │ (PTY, Shell)     │
└────────┬─────────┘ └──────┬───────┘ └────────┬─────────┘
         │                  │                  │
         └──────────────────┼──────────────────┘
                            ▼
              ┌─────────────────────────┐
              │     Workbench.Core      │
              │ (Models, Interfaces,    │
              │  Enums, Events)         │
              └─────────────────────────┘
```

**Key Rule:** Lower layers never reference upper layers. All service contracts are defined in Core.

## Layer Responsibilities

### [Workbench.Core](./core-models.md)
- **Models:** Data structures (FileNode, GitFileStatus, DiagnosticEntry, etc.)
- **Interfaces:** Service contracts (IFileSystemService, IGitService, etc.)
- **Enums:** Type-safe constants (ClaudeCodeStatus, DiagnosticSeverity, etc.)
- **Events:** Event argument types (FileChangedEventArgs)

### [Workbench.Services](./services.md)
- File system operations (read, write, watch)
- Git integration via LibGit2Sharp
- Settings persistence (JSON)
- Search with regex support
- Diagnostics providers (JSON, XML, TODO)
- Theme management

### [Workbench.Terminal](./terminal.md)
- Windows ConPTY integration
- Linux forkpty integration
- Shell detection
- Claude Code process detection

### [Workbench.ViewModels](./viewmodels.md)
- MVVM pattern with CommunityToolkit.Mvvm
- All business logic and state management
- Event-driven communication between components
- Platform-agnostic (no UI framework references)

### [Workbench.App](./app-layer.md)
- Avalonia XAML views
- Custom controls (CodeViewer, MarkdownViewer)
- Theme resources and switching
- Dependency injection configuration
- Terminal buffer and VT parser

## Key Architectural Patterns

| Pattern | Usage | Documentation |
|---------|-------|---------------|
| MVVM | All UI logic | [ViewModels](./viewmodels.md) |
| Dependency Injection | Service resolution | [App Layer](./app-layer.md) |
| Provider Pattern | Diagnostics | [Services](./services.md) |
| Factory Pattern | Terminal sessions | [Terminal](./terminal.md) |
| Recursive Composition | Terminal splits | [ViewModels](./viewmodels.md) |
| Observer/Event | File watching, state changes | Throughout |

## Build Configuration

- **Framework:** .NET 8 (LTS)
- **Language:** C# 12
- **Nullable:** Enabled (strict null checking)
- **Warnings:** TreatWarningsAsErrors = true
- **Packages:** Central versioning via Directory.Packages.props

## Related Documentation

- [Core Models & Interfaces](./core-models.md)
- [Services Layer](./services.md)
- [ViewModels Layer](./viewmodels.md)
- [Terminal Integration](./terminal.md)
- [App Layer](./app-layer.md)
- [Development Guide](../development/getting-started.md)
