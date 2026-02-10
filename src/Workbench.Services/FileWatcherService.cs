using System.Collections.Concurrent;
using Workbench.Core.Enums;
using Workbench.Core.Events;
using Workbench.Core.Interfaces;

namespace Workbench.Services;

public class FileWatcherService : IFileWatcherService
{
    private FileSystemWatcher? _watcher;
    private readonly ConcurrentDictionary<string, Timer> _debounceTimers = new();
    private readonly int _debounceMs;
    private HashSet<string> _hiddenPatterns = new(StringComparer.OrdinalIgnoreCase);

    public event EventHandler<FileChangedEventArgs>? FileChanged;

    public FileWatcherService(int debounceMs = 300)
    {
        _debounceMs = debounceMs;
    }

    public void StartWatching(string path, IEnumerable<string>? hiddenPatterns = null)
    {
        StopWatching();
        _hiddenPatterns = new HashSet<string>(hiddenPatterns ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);

        _watcher = new FileSystemWatcher(path)
        {
            IncludeSubdirectories = true,
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName |
                          NotifyFilters.LastWrite | NotifyFilters.Size
        };

        _watcher.Created += OnCreated;
        _watcher.Changed += OnChanged;
        _watcher.Deleted += OnDeleted;
        _watcher.Renamed += OnRenamed;
        _watcher.EnableRaisingEvents = true;
    }

    public void StopWatching()
    {
        if (_watcher != null)
        {
            _watcher.EnableRaisingEvents = false;
            _watcher.Dispose();
            _watcher = null;
        }

        foreach (var timer in _debounceTimers.Values)
        {
            timer.Dispose();
        }
        _debounceTimers.Clear();
    }

    private bool IsHiddenPath(string fullPath)
    {
        var parts = fullPath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        return parts.Any(p => _hiddenPatterns.Contains(p));
    }

    private void OnCreated(object sender, FileSystemEventArgs e)
    {
        if (IsHiddenPath(e.FullPath)) return;
        DebouncedRaise(e.FullPath, FileChangeKind.Created);
    }

    private void OnChanged(object sender, FileSystemEventArgs e)
    {
        if (IsHiddenPath(e.FullPath)) return;
        DebouncedRaise(e.FullPath, FileChangeKind.Modified);
    }

    private void OnDeleted(object sender, FileSystemEventArgs e)
    {
        if (IsHiddenPath(e.FullPath)) return;
        DebouncedRaise(e.FullPath, FileChangeKind.Deleted);
    }

    private void OnRenamed(object sender, RenamedEventArgs e)
    {
        if (IsHiddenPath(e.FullPath)) return;
        DebouncedRaise(e.FullPath, FileChangeKind.Renamed, e.OldFullPath);
    }

    private void DebouncedRaise(string fullPath, FileChangeKind changeType, string? oldFullPath = null)
    {
        var key = $"{fullPath}:{changeType}";

        if (_debounceTimers.TryRemove(key, out var existingTimer))
        {
            existingTimer.Dispose();
        }

        var timer = new Timer(_ =>
        {
            _debounceTimers.TryRemove(key, out Timer? _);
            FileChanged?.Invoke(this, new FileChangedEventArgs(fullPath, changeType, oldFullPath));
        }, null, _debounceMs, Timeout.Infinite);

        _debounceTimers[key] = timer;
    }

    public void Dispose()
    {
        StopWatching();
        GC.SuppressFinalize(this);
    }
}
