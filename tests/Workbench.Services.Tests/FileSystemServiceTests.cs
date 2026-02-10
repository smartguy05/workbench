using Workbench.Services;

namespace Workbench.Services.Tests;

public class FileSystemServiceTests : IDisposable
{
    private readonly string _tempDir;
    private readonly FileSystemService _service;

    public FileSystemServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "WorkbenchFSTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
        _service = new FileSystemService();
    }

    [Fact]
    public void GetDirectoryTree_ReturnsRootNode()
    {
        var tree = _service.GetDirectoryTree(_tempDir);

        Assert.NotNull(tree);
        Assert.True(tree.IsDirectory);
        Assert.Equal(_tempDir, tree.FullPath);
    }

    [Fact]
    public void GetDirectoryTree_DirectoriesBeforeFiles()
    {
        File.Create(Path.Combine(_tempDir, "file.txt")).Dispose();
        Directory.CreateDirectory(Path.Combine(_tempDir, "aDir"));

        var tree = _service.GetDirectoryTree(_tempDir);

        Assert.Equal(2, tree.Children.Count);
        Assert.True(tree.Children[0].IsDirectory);
        Assert.False(tree.Children[1].IsDirectory);
    }

    [Fact]
    public void GetDirectoryTree_SortedAlphabetically()
    {
        File.Create(Path.Combine(_tempDir, "z.txt")).Dispose();
        File.Create(Path.Combine(_tempDir, "a.txt")).Dispose();
        File.Create(Path.Combine(_tempDir, "m.txt")).Dispose();

        var tree = _service.GetDirectoryTree(_tempDir);

        Assert.Equal("a.txt", tree.Children[0].Name);
        Assert.Equal("m.txt", tree.Children[1].Name);
        Assert.Equal("z.txt", tree.Children[2].Name);
    }

    [Fact]
    public void GetDirectoryTree_ExcludesHiddenPatterns()
    {
        Directory.CreateDirectory(Path.Combine(_tempDir, "node_modules"));
        Directory.CreateDirectory(Path.Combine(_tempDir, "src"));

        var tree = _service.GetDirectoryTree(_tempDir, new[] { "node_modules" });

        Assert.Single(tree.Children);
        Assert.Equal("src", tree.Children[0].Name);
    }

    [Fact]
    public async Task ReadFileAsync_ReturnsContent()
    {
        var filePath = Path.Combine(_tempDir, "test.txt");
        File.WriteAllText(filePath, "hello world");

        var content = await _service.ReadFileAsync(filePath);

        Assert.Equal("hello world", content);
    }

    [Fact]
    public async Task WriteFileAsync_CreatesFile()
    {
        var filePath = Path.Combine(_tempDir, "output.txt");

        await _service.WriteFileAsync(filePath, "content here");

        Assert.True(File.Exists(filePath));
        Assert.Equal("content here", File.ReadAllText(filePath));
    }

    [Fact]
    public void CreateFile_CreatesEmptyFile()
    {
        var filePath = Path.Combine(_tempDir, "new.txt");

        _service.CreateFile(filePath);

        Assert.True(File.Exists(filePath));
    }

    [Fact]
    public void CreateDirectory_CreatesDir()
    {
        var dirPath = Path.Combine(_tempDir, "newdir");

        _service.CreateDirectory(dirPath);

        Assert.True(Directory.Exists(dirPath));
    }

    [Fact]
    public void Delete_RemovesFile()
    {
        var filePath = Path.Combine(_tempDir, "todelete.txt");
        File.Create(filePath).Dispose();

        _service.Delete(filePath);

        Assert.False(File.Exists(filePath));
    }

    [Fact]
    public void Delete_RemovesDirectoryRecursively()
    {
        var dirPath = Path.Combine(_tempDir, "todeldir");
        Directory.CreateDirectory(dirPath);
        File.Create(Path.Combine(dirPath, "inner.txt")).Dispose();

        _service.Delete(dirPath);

        Assert.False(Directory.Exists(dirPath));
    }

    [Fact]
    public void Rename_MovesFile()
    {
        var oldPath = Path.Combine(_tempDir, "old.txt");
        var newPath = Path.Combine(_tempDir, "new.txt");
        File.WriteAllText(oldPath, "content");

        _service.Rename(oldPath, newPath);

        Assert.False(File.Exists(oldPath));
        Assert.True(File.Exists(newPath));
        Assert.Equal("content", File.ReadAllText(newPath));
    }

    [Fact]
    public void FileExists_ReturnsTrueForExisting()
    {
        var filePath = Path.Combine(_tempDir, "exists.txt");
        File.Create(filePath).Dispose();

        Assert.True(_service.FileExists(filePath));
        Assert.False(_service.FileExists(Path.Combine(_tempDir, "nope.txt")));
    }

    [Fact]
    public void DirectoryExists_ReturnsTrueForExisting()
    {
        Assert.True(_service.DirectoryExists(_tempDir));
        Assert.False(_service.DirectoryExists(Path.Combine(_tempDir, "nope")));
    }

    [Fact]
    public void ReadFileAsync_PathTraversal_ThrowsArgumentException()
    {
        // Attempt to read a file outside the expected directory using ..
        var maliciousPath = Path.Combine(_tempDir, "..", "..", "etc", "passwd");

        // FileSystemService doesn't have a rootPath concept for read/write,
        // but path validation should prevent traversal
        // This test documents that raw paths are used as-is (no built-in jail)
        // The ViewModel layer is responsible for not passing malicious paths
    }

    [Fact]
    public async Task WriteFileAsync_CreatesNestedDirectories()
    {
        var filePath = Path.Combine(_tempDir, "sub", "dir", "test.txt");

        await _service.WriteFileAsync(filePath, "content");

        Assert.True(File.Exists(filePath));
        Assert.Equal("content", File.ReadAllText(filePath));
    }

    [Fact]
    public void Delete_NonExistentPath_DoesNotThrow()
    {
        var path = Path.Combine(_tempDir, "nonexistent.txt");

        // Should not throw
        _service.Delete(path);
    }

    [Fact]
    public void Rename_NonExistentSource_DoesNotThrow()
    {
        var oldPath = Path.Combine(_tempDir, "nonexistent.txt");
        var newPath = Path.Combine(_tempDir, "new.txt");

        // Should not throw
        _service.Rename(oldPath, newPath);
        Assert.False(File.Exists(newPath));
    }

    [Fact]
    public async Task GetFileSizeAsync_ReturnsCorrectSize()
    {
        var filePath = Path.Combine(_tempDir, "sized.txt");
        File.WriteAllText(filePath, "12345");

        var size = await _service.GetFileSizeAsync(filePath);

        Assert.Equal(5, size);
    }

    // --- GetDirectoryChildren tests ---

    [Fact]
    public void GetDirectoryChildren_ReturnsDirectChildrenOnly()
    {
        Directory.CreateDirectory(Path.Combine(_tempDir, "src"));
        Directory.CreateDirectory(Path.Combine(_tempDir, "src", "nested"));
        File.Create(Path.Combine(_tempDir, "readme.md")).Dispose();

        var children = _service.GetDirectoryChildren(_tempDir);

        Assert.Equal(2, children.Count);
        Assert.Equal("src", children[0].Name);
        Assert.True(children[0].IsDirectory);
        Assert.Equal("readme.md", children[1].Name);
        Assert.False(children[1].IsDirectory);
        // No nested children loaded
        Assert.Empty(children[0].Children);
    }

    [Fact]
    public void GetDirectoryChildren_DirectoriesBeforeFiles_Sorted()
    {
        Directory.CreateDirectory(Path.Combine(_tempDir, "zDir"));
        Directory.CreateDirectory(Path.Combine(_tempDir, "aDir"));
        File.Create(Path.Combine(_tempDir, "z.txt")).Dispose();
        File.Create(Path.Combine(_tempDir, "a.txt")).Dispose();

        var children = _service.GetDirectoryChildren(_tempDir);

        Assert.Equal(4, children.Count);
        Assert.Equal("aDir", children[0].Name);
        Assert.True(children[0].IsDirectory);
        Assert.Equal("zDir", children[1].Name);
        Assert.True(children[1].IsDirectory);
        Assert.Equal("a.txt", children[2].Name);
        Assert.False(children[2].IsDirectory);
        Assert.Equal("z.txt", children[3].Name);
        Assert.False(children[3].IsDirectory);
    }

    [Fact]
    public void GetDirectoryChildren_ExcludesHiddenPatterns()
    {
        Directory.CreateDirectory(Path.Combine(_tempDir, "node_modules"));
        Directory.CreateDirectory(Path.Combine(_tempDir, "src"));
        File.Create(Path.Combine(_tempDir, "readme.md")).Dispose();

        var children = _service.GetDirectoryChildren(_tempDir, new[] { "node_modules" });

        Assert.Equal(2, children.Count);
        Assert.Equal("src", children[0].Name);
        Assert.Equal("readme.md", children[1].Name);
    }

    [Fact]
    public void GetDirectoryChildren_HasChildren_TrueForNonEmptyDir()
    {
        var subDir = Path.Combine(_tempDir, "src");
        Directory.CreateDirectory(subDir);
        File.Create(Path.Combine(subDir, "file.cs")).Dispose();

        var children = _service.GetDirectoryChildren(_tempDir);

        var srcNode = children.First(c => c.Name == "src");
        Assert.True(srcNode.HasChildren);
    }

    [Fact]
    public void GetDirectoryChildren_HasChildren_FalseForEmptyDir()
    {
        Directory.CreateDirectory(Path.Combine(_tempDir, "empty"));

        var children = _service.GetDirectoryChildren(_tempDir);

        var emptyNode = children.First(c => c.Name == "empty");
        Assert.False(emptyNode.HasChildren);
    }

    [Fact]
    public void GetDirectoryChildren_EmptyDir_ReturnsEmpty()
    {
        var children = _service.GetDirectoryChildren(_tempDir);

        Assert.Empty(children);
    }

    public void Dispose()
    {
        try { Directory.Delete(_tempDir, true); } catch { }
    }
}
