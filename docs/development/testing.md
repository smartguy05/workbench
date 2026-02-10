# Testing Guide

Workbench follows strict Test-Driven Development (TDD) practices. All code changes require tests.

## Test Framework

- **xUnit** - Test framework
- **NSubstitute** - Mocking library
- **FluentAssertions** - (optional) Assertion helpers

## Test Projects

| Project | Tests | Coverage |
|---------|-------|----------|
| `Workbench.Core.Tests` | 22 | Models, enums, events |
| `Workbench.Services.Tests` | 98 | All service implementations |
| `Workbench.ViewModels.Tests` | 190 | ViewModels, commands, state |
| **Total** | **310** | |

## TDD Workflow

### Red-Green-Refactor

1. **Red** - Write a failing test that defines expected behavior
2. **Green** - Write minimum code to make the test pass
3. **Refactor** - Clean up while keeping tests green

### Example

```csharp
// 1. RED - Write failing test first
[Fact]
public void UpdateContent_WhenChanged_SetsDirtyTrue()
{
    var tab = new EditorTabViewModel("/path/file.cs", "original");

    tab.UpdateContent("modified");

    Assert.True(tab.IsDirty);
}

// 2. GREEN - Implement minimum code
public void UpdateContent(string newContent)
{
    Content = newContent;
    IsDirty = Content != _savedContent;
}

// 3. REFACTOR - Clean up if needed
```

## Test Naming Convention

```
MethodName_Scenario_ExpectedResult
```

Examples:
- `OpenProject_WithValidPath_AddsToProjects`
- `Search_WithRegex_ReturnsMatches`
- `CloseTab_WhenDirty_PromptsForSave`

## Writing Tests

### Basic Test Structure

```csharp
public class EditorViewModelTests
{
    [Fact]
    public void OpenFile_WhenFileExists_CreatesTab()
    {
        // Arrange
        var fileSystem = Substitute.For<IFileSystemService>();
        fileSystem.ReadFileAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns("content");
        var vm = new EditorViewModel(fileSystem, null);

        // Act
        await vm.OpenFileAsync("/path/file.cs");

        // Assert
        Assert.Single(vm.Tabs);
        Assert.Equal("file.cs", vm.Tabs[0].FileName);
    }
}
```

### Mocking with NSubstitute

```csharp
// Create mock
var gitService = Substitute.For<IGitService>();

// Setup return value
gitService.IsGitRepository(Arg.Any<string>()).Returns(true);
gitService.GetBranchName("/repo").Returns("main");

// Verify call was made
gitService.Received(1).GetStatus("/repo");

// Verify call was NOT made
gitService.DidNotReceive().Stage(Arg.Any<string>(), Arg.Any<string>());
```

### Testing Events

```csharp
[Fact]
public void FileSelected_WhenFileDoubleClicked_RaisesEvent()
{
    var vm = new FileExplorerViewModel(fileSystem, watcher);
    string? selectedPath = null;
    vm.FileSelected += (s, path) => selectedPath = path;

    vm.SelectFileCommand.Execute("/path/file.cs");

    Assert.Equal("/path/file.cs", selectedPath);
}
```

### Testing with NSubstitute Events

```csharp
[Fact]
public void OnFileChanged_WhenFileModified_RefreshesTree()
{
    var watcher = Substitute.For<IFileWatcherService>();
    var vm = new FileExplorerViewModel(fileSystem, watcher);

    // Raise event on mock
    watcher.FileChanged += Raise.Event<EventHandler<FileChangedEventArgs>>(
        watcher,
        new FileChangedEventArgs("/path/file.cs", FileChangeKind.Modified)
    );

    // Verify behavior
    Assert.True(vm.RootNodes.Any());
}
```

## Common Patterns

### Testing Async Methods

```csharp
[Fact]
public async Task SearchAsync_WithQuery_ReturnsResults()
{
    var service = new SearchService();

    var results = await service.SearchAsync("/path", "query", false, false, null);

    Assert.NotEmpty(results);
}
```

### Testing Cancellation

```csharp
[Fact]
public async Task SearchAsync_WhenCancelled_ThrowsOperationCanceled()
{
    var service = new SearchService();
    var cts = new CancellationTokenSource();
    cts.Cancel();

    // Use ThrowsAnyAsync because TaskCanceledException is a subclass
    await Assert.ThrowsAnyAsync<OperationCanceledException>(
        () => service.SearchAsync("/path", "query", false, false, null, cts.Token)
    );
}
```

### Testing Collections

```csharp
[Fact]
public void GetStatus_WithChanges_ReturnsAllFiles()
{
    // Use Assert.Single for single item
    Assert.Single(result);

    // NOT Assert.Equal(1, result.Count) - xUnit2013 analyzer error
}
```

## What to Test

### DO Test

- All ViewModel commands and state transitions
- All service implementations against their interface contracts
- Model validation and edge cases
- Error handling paths
- Event raising and handling

### DON'T Test

- Avalonia UI views/code-behind (test the ViewModel)
- Platform-specific P/Invoke wrappers (manual testing)
- Trivial property getters/setters with no logic
- Third-party library internals

## Running Tests

```bash
# All tests
dotnet test

# Specific project
dotnet test tests/Workbench.ViewModels.Tests

# Specific test
dotnet test --filter "FullyQualifiedName~EditorViewModel"

# With verbose output
dotnet test -v n

# With code coverage
dotnet test --collect:"XPlat Code Coverage"
```

## Internal Testing

Some tests need access to internal members. Use:

```xml
<!-- In .csproj -->
<ItemGroup>
  <InternalsVisibleTo Include="Workbench.Services.Tests" />
</ItemGroup>
```

## Related Documentation

- [Getting Started](./getting-started.md)
- [Development Patterns](./patterns.md)
- [Common Gotchas](./gotchas.md)
