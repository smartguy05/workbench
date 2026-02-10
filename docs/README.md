# Workbench Documentation

Welcome to the Workbench documentation. This guide covers architecture, features, and development practices.

## Quick Links

| I want to... | Go to... |
|--------------|----------|
| Build and run the app | [Getting Started](./development/getting-started.md) |
| Understand the architecture | [Architecture Overview](./architecture/overview.md) |
| Learn about features | [Feature Guides](#features) |
| Write tests | [Testing Guide](./development/testing.md) |
| Avoid common issues | [Common Gotchas](./development/gotchas.md) |
| See what's planned | [Future Work](./roadmap/future-work.md) |

## Architecture

Workbench is a 5-layer MVVM application:

```
App (Avalonia UI) → ViewModels → Core ← Services/Terminal
```

| Document | Description |
|----------|-------------|
| [Overview](./architecture/overview.md) | High-level architecture and dependency flow |
| [Core Models](./architecture/core-models.md) | Models, interfaces, enums |
| [Services](./architecture/services.md) | Service implementations |
| [ViewModels](./architecture/viewmodels.md) | MVVM business logic |
| [Terminal](./architecture/terminal.md) | PTY integration |
| [App Layer](./architecture/app-layer.md) | UI, themes, DI |

## Features

| Document | Description |
|----------|-------------|
| [Editor](./features/editor.md) | Syntax highlighting, tabs, markdown, diagnostics |
| [File Explorer](./features/file-explorer.md) | Tree view, filtering, Git status |
| [Terminal](./features/terminal.md) | PTY, splits, Claude detection |
| [Search](./features/search.md) | Full-text search with regex |
| [Git Integration](./features/git-integration.md) | Status, diffs, staging |
| [Theming](./features/theming.md) | Built-in and custom themes |

## Development

| Document | Description |
|----------|-------------|
| [Getting Started](./development/getting-started.md) | Setup, build, run |
| [Testing](./development/testing.md) | TDD practices, writing tests |
| [Patterns](./development/patterns.md) | Key design patterns |
| [Gotchas](./development/gotchas.md) | Common issues and solutions |

## Roadmap

| Document | Description |
|----------|-------------|
| [Future Work](./roadmap/future-work.md) | Remaining tasks and potential features |

## Product Requirements

- [PRD](./prd.md) - Full product requirements document

## Documentation Guidelines

When updating documentation:

1. **Keep files under 500 lines** - Split into multiple files if needed
2. **Add links** - Cross-reference related documentation
3. **Use tables** - For quick reference information
4. **Include code examples** - Show, don't just tell
5. **Update when code changes** - Keep docs in sync

## Project Memory

The `.memories/` directory tracks project state:

| File | Purpose |
|------|---------|
| `completed.md` | Completed tasks by phase |
| `todos.md` | Remaining work |
| `notes.md` | Lessons learned, gotchas |

**Always update these files** when making changes.

## Getting Help

- Check [Common Gotchas](./development/gotchas.md) for known issues
- Read the [Architecture Overview](./architecture/overview.md) to understand the codebase
- Review [Testing Guide](./development/testing.md) for test patterns
