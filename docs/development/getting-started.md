# Getting Started

This guide covers setting up your development environment and building Workbench.

## Prerequisites

- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Git** - For version control
- **IDE** (optional but recommended):
  - Visual Studio 2022+
  - JetBrains Rider
  - VS Code with C# Dev Kit

## Clone & Build

```bash
# Clone the repository
git clone https://github.com/your-org/workbench.git
cd workbench

# Build the solution
dotnet build Workbench.sln

# Run tests
dotnet test

# Run the application
dotnet run --project src/Workbench.App
```

## Build Requirements

- **Zero warnings** - `TreatWarningsAsErrors` is enabled
- **All tests passing** - 310 tests across 3 projects

## Project Structure

```
workbench/
├── src/
│   ├── Workbench.Core/           # Models, interfaces, enums
│   ├── Workbench.Services/       # Service implementations
│   ├── Workbench.Terminal/       # PTY integration
│   ├── Workbench.ViewModels/     # MVVM business logic
│   └── Workbench.App/            # Avalonia UI
├── tests/
│   ├── Workbench.Core.Tests/
│   ├── Workbench.Services.Tests/
│   └── Workbench.ViewModels.Tests/
├── docs/                          # Documentation
├── .memories/                     # Project memory files
├── CLAUDE.md                      # AI assistant instructions
├── Directory.Build.props          # Shared build settings
└── Directory.Packages.props       # NuGet version management
```

## Configuration Files

### Directory.Build.props

Shared settings for all projects:
- Target: net8.0
- Language: C# 12
- Nullable: enable
- TreatWarningsAsErrors: true

### Directory.Packages.props

Central NuGet package version management. All package versions are defined here.

## Running the App

### Debug Mode

```bash
dotnet run --project src/Workbench.App
```

### Release Mode

```bash
dotnet run --project src/Workbench.App -c Release
```

### Publishing

**Windows (self-contained):**
```bash
dotnet publish src/Workbench.App -c Release -r win-x64 --self-contained
```

**Linux (self-contained):**
```bash
dotnet publish src/Workbench.App -c Release -r linux-x64 --self-contained
```

## Development Workflow

### TDD (Test-Driven Development)

All code changes must follow TDD:

1. **Red** - Write a failing test first
2. **Green** - Write minimum code to pass
3. **Refactor** - Clean up while keeping tests green

See [Testing Guide](./testing.md) for details.

### Memory Files

Update `.memories/` files as you work:

| File | When to Update |
|------|----------------|
| `completed.md` | After finishing any task |
| `todos.md` | When adding/completing tasks |
| `notes.md` | When learning gotchas or patterns |

### Code Style

- Follow existing patterns in the codebase
- Use CommunityToolkit.Mvvm attributes
- Keep ViewModels platform-agnostic
- Document public APIs with XML comments

## Key Commands

```bash
# Build entire solution
dotnet build Workbench.sln

# Run all tests
dotnet test

# Run specific test project
dotnet test tests/Workbench.ViewModels.Tests

# Run specific test
dotnet test --filter "FullyQualifiedName~TestName"

# Clean build
dotnet clean && dotnet build
```

## IDE Setup

### Visual Studio

1. Open `Workbench.sln`
2. Set `Workbench.App` as startup project
3. Press F5 to debug

### Rider

1. Open `Workbench.sln`
2. Select `Workbench.App` configuration
3. Press Shift+F10 to run

### VS Code

1. Open folder in VS Code
2. Install C# Dev Kit extension
3. Use Tasks: Run Build Task (Ctrl+Shift+B)
4. Use Debug: Start Debugging (F5)

## Troubleshooting

### Build Errors

- Ensure .NET 8 SDK is installed: `dotnet --version`
- Clean and rebuild: `dotnet clean && dotnet build`
- Restore packages: `dotnet restore`

### Test Failures

- Run tests with verbose output: `dotnet test -v n`
- Check for platform-specific issues (Windows vs Linux)

### Runtime Issues

- Check logs in terminal output
- Verify settings file isn't corrupted
- Delete `%APPDATA%/Workbench/settings.json` to reset

## Related Documentation

- [Architecture Overview](../architecture/overview.md)
- [Testing Guide](./testing.md)
- [Development Patterns](./patterns.md)
- [Common Gotchas](./gotchas.md)
