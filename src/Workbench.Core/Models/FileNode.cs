using System.Collections.ObjectModel;

namespace Workbench.Core.Models;

public class FileNode
{
    public string Name { get; set; } = string.Empty;
    public string FullPath { get; set; } = string.Empty;
    public bool IsDirectory { get; set; }
    public bool HasChildren { get; set; }
    public ObservableCollection<FileNode> Children { get; set; } = new();
}
