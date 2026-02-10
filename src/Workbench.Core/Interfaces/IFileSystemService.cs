using Workbench.Core.Models;

namespace Workbench.Core.Interfaces;

public interface IFileSystemService
{
    FileNode GetDirectoryTree(string rootPath, IEnumerable<string>? hiddenPatterns = null);
    IReadOnlyList<FileNode> GetDirectoryChildren(string directoryPath, IEnumerable<string>? hiddenPatterns = null);
    Task<string> ReadFileAsync(string filePath);
    Task WriteFileAsync(string filePath, string content);
    Task<long> GetFileSizeAsync(string filePath);
    void CreateFile(string filePath);
    void CreateDirectory(string directoryPath);
    void Delete(string path);
    void Rename(string oldPath, string newPath);
    bool FileExists(string path);
    bool DirectoryExists(string path);
}
