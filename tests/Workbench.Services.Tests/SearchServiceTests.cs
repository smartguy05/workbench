using Workbench.Core.Models;
using Workbench.Services;

namespace Workbench.Services.Tests;

public class SearchServiceTests : IDisposable
{
    private readonly string _tempDir;
    private readonly SearchService _service;

    public SearchServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "WorkbenchSearchTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
        _service = new SearchService();
    }

    [Fact]
    public async Task SearchAsync_LiteralMatch_FindsResults()
    {
        File.WriteAllText(Path.Combine(_tempDir, "file1.cs"), "Hello World\nGoodbye World");
        File.WriteAllText(Path.Combine(_tempDir, "file2.cs"), "Nothing here");

        var results = await _service.SearchAsync(_tempDir, "Hello");

        Assert.Single(results);
        Assert.Equal(1, results[0].Results[0].LineNumber);
        Assert.Contains("Hello", results[0].Results[0].LineText);
    }

    [Fact]
    public async Task SearchAsync_CaseSensitive_RespectsFlag()
    {
        File.WriteAllText(Path.Combine(_tempDir, "test.txt"), "Hello\nhello\nHELLO");

        var sensitive = await _service.SearchAsync(_tempDir, "Hello", caseSensitive: true);
        var insensitive = await _service.SearchAsync(_tempDir, "Hello", caseSensitive: false);

        var sensitiveGroup = Assert.Single(sensitive);
        Assert.Single(sensitiveGroup.Results);
        var insensitiveGroup = Assert.Single(insensitive);
        Assert.Equal(3, insensitiveGroup.Results.Count);
    }

    [Fact]
    public async Task SearchAsync_Regex_FindsPattern()
    {
        File.WriteAllText(Path.Combine(_tempDir, "test.txt"), "foo123\nbar456\nbaz");

        var results = await _service.SearchAsync(_tempDir, @"\w+\d+", isRegex: true);

        Assert.Single(results);
        Assert.Equal(2, results[0].Results.Count);
    }

    [Fact]
    public async Task SearchAsync_GlobFilter_LimitsFiles()
    {
        File.WriteAllText(Path.Combine(_tempDir, "file.cs"), "target");
        File.WriteAllText(Path.Combine(_tempDir, "file.txt"), "target");

        var results = await _service.SearchAsync(_tempDir, "target", fileGlob: "*.cs");

        Assert.Single(results);
        Assert.Contains(".cs", results[0].FilePath);
    }

    [Fact]
    public async Task SearchAsync_ExcludePatterns_SkipsDirectories()
    {
        var excludedDir = Path.Combine(_tempDir, "node_modules");
        Directory.CreateDirectory(excludedDir);
        File.WriteAllText(Path.Combine(excludedDir, "lib.js"), "target");
        File.WriteAllText(Path.Combine(_tempDir, "main.js"), "target");

        var results = await _service.SearchAsync(_tempDir, "target",
            excludePatterns: new[] { "node_modules" });

        Assert.Single(results);
        Assert.DoesNotContain("node_modules", results[0].FilePath);
    }

    [Fact]
    public async Task SearchAsync_Cancellation_StopsSearch()
    {
        // Create many files
        for (var i = 0; i < 100; i++)
            File.WriteAllText(Path.Combine(_tempDir, $"file{i}.txt"), "searchterm");

        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            _service.SearchAsync(_tempDir, "searchterm", cancellationToken: cts.Token));
    }

    [Fact]
    public async Task SearchAsync_InvalidRegex_ReturnsEmpty()
    {
        File.WriteAllText(Path.Combine(_tempDir, "test.txt"), "content");

        var results = await _service.SearchAsync(_tempDir, "[invalid", isRegex: true);

        Assert.Empty(results);
    }

    [Fact]
    public async Task SearchAsync_Progress_ReportsGroups()
    {
        File.WriteAllText(Path.Combine(_tempDir, "file1.txt"), "match");
        File.WriteAllText(Path.Combine(_tempDir, "file2.txt"), "match");

        var reported = new List<SearchResultGroup>();
        var progress = new Progress<SearchResultGroup>(g => reported.Add(g));

        await _service.SearchAsync(_tempDir, "match", progress: progress);

        // Progress may be reported asynchronously, wait a bit
        await Task.Delay(100);
        Assert.True(reported.Count >= 1);
    }

    [Fact]
    public async Task SearchAsync_MaliciousRegex_ReturnsEmptyWithTimeout()
    {
        // ReDoS pattern: catastrophic backtracking
        File.WriteAllText(Path.Combine(_tempDir, "test.txt"), new string('a', 50) + "!");

        // This pattern would cause catastrophic backtracking without a timeout
        var results = await _service.SearchAsync(_tempDir, "(a+)+$", isRegex: true);

        // Should return empty (regex timeout) rather than hang
        Assert.Empty(results);
    }

    [Fact]
    public async Task SearchAsync_LargeFile_IsSkipped()
    {
        // Create a file slightly over 1MB
        var filePath = Path.Combine(_tempDir, "large.txt");
        var content = new string('x', 1_048_577);
        File.WriteAllText(filePath, content);

        var results = await _service.SearchAsync(_tempDir, "x");

        Assert.Empty(results);
    }

    [Fact]
    public async Task SearchAsync_BinaryFile_IsSkipped()
    {
        var filePath = Path.Combine(_tempDir, "binary.dat");
        var data = new byte[] { 0x48, 0x65, 0x6C, 0x6C, 0x6F, 0x00, 0x57 }; // Contains null byte
        File.WriteAllBytes(filePath, data);

        var results = await _service.SearchAsync(_tempDir, "Hello");

        Assert.Empty(results);
    }

    public void Dispose()
    {
        try { Directory.Delete(_tempDir, true); } catch { }
    }
}
