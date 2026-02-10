using Workbench.Core.Events;

namespace Workbench.Core.Interfaces;

public interface IFileWatcherService : IDisposable
{
    void StartWatching(string path, IEnumerable<string>? hiddenPatterns = null);
    void StopWatching();
    event EventHandler<FileChangedEventArgs>? FileChanged;
}
