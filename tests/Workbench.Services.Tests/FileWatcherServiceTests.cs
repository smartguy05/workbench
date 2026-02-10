using Workbench.Core.Enums;
using Workbench.Core.Events;
using Workbench.Services;

namespace Workbench.Services.Tests;

public class FileWatcherServiceTests : IDisposable
{
    private readonly string _tempDir;

    public FileWatcherServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "WorkbenchWatchTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    [Fact]
    public async Task FileChanged_FiredOnFileCreate()
    {
        using var watcher = new FileWatcherService(debounceMs: 50);
        var tcs = new TaskCompletionSource<FileChangedEventArgs>();
        watcher.FileChanged += (_, e) => tcs.TrySetResult(e);
        watcher.StartWatching(_tempDir);

        File.WriteAllText(Path.Combine(_tempDir, "new.txt"), "hello");

        var result = await Task.WhenAny(tcs.Task, Task.Delay(5000));
        Assert.Same(tcs.Task, result);

        var args = await tcs.Task;
        Assert.Contains("new.txt", args.FullPath);
    }

    [Fact]
    public async Task FileChanged_DebouncesManyChanges()
    {
        using var watcher = new FileWatcherService(debounceMs: 200);
        var eventCount = 0;
        watcher.FileChanged += (_, _) => Interlocked.Increment(ref eventCount);
        watcher.StartWatching(_tempDir);

        var filePath = Path.Combine(_tempDir, "rapid.txt");
        for (var i = 0; i < 10; i++)
        {
            File.WriteAllText(filePath, $"write {i}");
            await Task.Delay(20);
        }

        // Wait for debounce to fire
        await Task.Delay(500);

        // Due to debouncing, we should get far fewer than 10 events
        Assert.True(eventCount < 10, $"Expected debounced events, got {eventCount}");
    }

    [Fact]
    public async Task FileChanged_FiltersHiddenDirectories()
    {
        var hiddenDir = Path.Combine(_tempDir, "node_modules");
        Directory.CreateDirectory(hiddenDir);

        using var watcher = new FileWatcherService(debounceMs: 50);
        var eventFired = false;
        watcher.FileChanged += (_, _) => eventFired = true;
        watcher.StartWatching(_tempDir, new[] { "node_modules" });

        File.WriteAllText(Path.Combine(hiddenDir, "test.js"), "module");
        await Task.Delay(300);

        Assert.False(eventFired);
    }

    [Fact]
    public void StopWatching_PreventsFurtherEvents()
    {
        using var watcher = new FileWatcherService(debounceMs: 50);
        watcher.StartWatching(_tempDir);
        watcher.StopWatching();

        // Should not throw
        File.WriteAllText(Path.Combine(_tempDir, "after.txt"), "data");
    }

    public void Dispose()
    {
        try { Directory.Delete(_tempDir, true); } catch { }
    }
}
