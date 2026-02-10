using Workbench.Core.Enums;

namespace Workbench.Core.Events;

public class FileChangedEventArgs : EventArgs
{
    public string FullPath { get; }
    public FileChangeKind ChangeType { get; }
    public string? OldFullPath { get; }

    public FileChangedEventArgs(string fullPath, FileChangeKind changeType, string? oldFullPath = null)
    {
        FullPath = fullPath;
        ChangeType = changeType;
        OldFullPath = oldFullPath;
    }
}
