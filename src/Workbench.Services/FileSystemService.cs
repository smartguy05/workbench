using Workbench.Core.Interfaces;
using Workbench.Core.Models;

namespace Workbench.Services;

public class FileSystemService : IFileSystemService
{
    public FileNode GetDirectoryTree(string rootPath, IEnumerable<string>? hiddenPatterns = null)
    {
        var hiddenSet = new HashSet<string>(hiddenPatterns ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
        var dirInfo = new DirectoryInfo(rootPath);

        return BuildNode(dirInfo, hiddenSet);
    }

    private static FileNode BuildNode(DirectoryInfo dirInfo, HashSet<string> hiddenSet)
    {
        var node = new FileNode
        {
            Name = dirInfo.Name,
            FullPath = dirInfo.FullName,
            IsDirectory = true
        };

        try
        {
            // Directories first, sorted alphabetically
            var dirs = dirInfo.GetDirectories()
                .Where(d => !hiddenSet.Contains(d.Name))
                .OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase);

            foreach (var dir in dirs)
            {
                node.Children.Add(BuildNode(dir, hiddenSet));
            }

            // Then files, sorted alphabetically
            var files = dirInfo.GetFiles()
                .OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase);

            foreach (var file in files)
            {
                node.Children.Add(new FileNode
                {
                    Name = file.Name,
                    FullPath = file.FullName,
                    IsDirectory = false
                });
            }
        }
        catch (UnauthorizedAccessException)
        {
            // Skip directories we can't access
        }

        return node;
    }

    public IReadOnlyList<FileNode> GetDirectoryChildren(string directoryPath, IEnumerable<string>? hiddenPatterns = null)
    {
        var hiddenSet = new HashSet<string>(hiddenPatterns ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
        var dirInfo = new DirectoryInfo(directoryPath);
        var results = new List<FileNode>();

        try
        {
            var dirs = dirInfo.GetDirectories()
                .Where(d => !hiddenSet.Contains(d.Name))
                .OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase);

            foreach (var dir in dirs)
            {
                bool hasChildren;
                try
                {
                    hasChildren = dir.GetFileSystemInfos().Length > 0;
                }
                catch (UnauthorizedAccessException)
                {
                    hasChildren = false;
                }

                results.Add(new FileNode
                {
                    Name = dir.Name,
                    FullPath = dir.FullName,
                    IsDirectory = true,
                    HasChildren = hasChildren
                });
            }

            var files = dirInfo.GetFiles()
                .OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase);

            foreach (var file in files)
            {
                results.Add(new FileNode
                {
                    Name = file.Name,
                    FullPath = file.FullName,
                    IsDirectory = false
                });
            }
        }
        catch (UnauthorizedAccessException)
        {
            // Skip directories we can't access
        }

        return results;
    }

    public async Task<string> ReadFileAsync(string filePath)
    {
        return await File.ReadAllTextAsync(filePath);
    }

    public Task<long> GetFileSizeAsync(string filePath)
    {
        var fileInfo = new FileInfo(filePath);
        return Task.FromResult(fileInfo.Length);
    }

    public async Task WriteFileAsync(string filePath, string content)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
        await File.WriteAllTextAsync(filePath, content);
    }

    public void CreateFile(string filePath)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
        File.Create(filePath).Dispose();
    }

    public void CreateDirectory(string directoryPath)
    {
        Directory.CreateDirectory(directoryPath);
    }

    public void Delete(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        else if (Directory.Exists(path))
        {
            Directory.Delete(path, recursive: true);
        }
    }

    public void Rename(string oldPath, string newPath)
    {
        if (File.Exists(oldPath))
        {
            File.Move(oldPath, newPath);
        }
        else if (Directory.Exists(oldPath))
        {
            Directory.Move(oldPath, newPath);
        }
    }

    public bool FileExists(string path) => File.Exists(path);
    public bool DirectoryExists(string path) => Directory.Exists(path);
}
