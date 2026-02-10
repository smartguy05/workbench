using Workbench.Core.Enums;
using Workbench.Services;
using Workbench.Services.Tests.Helpers;

namespace Workbench.Services.Tests;

public class GitServiceTests : IDisposable
{
    private readonly GitTestHelper _helper;
    private readonly GitService _service;

    public GitServiceTests()
    {
        _helper = new GitTestHelper();
        _service = new GitService();
    }

    [Fact]
    public void IsGitRepository_ReturnsTrueForRepo()
    {
        Assert.True(_service.IsGitRepository(_helper.RepoPath));
    }

    [Fact]
    public void IsGitRepository_ReturnsFalseForNonRepo()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            Assert.False(_service.IsGitRepository(tempDir));
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void GetCurrentBranch_ReturnsBranchName()
    {
        var branch = _service.GetCurrentBranch(_helper.RepoPath);

        Assert.NotNull(branch);
        // LibGit2Sharp may use "master" or "main" depending on config
        Assert.True(branch == "master" || branch == "main",
            $"Expected 'master' or 'main' but got '{branch}'");
    }

    [Fact]
    public void GetStatus_DetectsModifiedFile()
    {
        _helper.ModifyFile("initial.txt", "modified content");

        var status = _service.GetStatus(_helper.RepoPath);

        Assert.Contains(status, s =>
            s.Status == GitFileStatusKind.Modified && s.RelativePath == "initial.txt");
    }

    [Fact]
    public void GetStatus_DetectsUntrackedFile()
    {
        _helper.CreateFile("untracked.txt", "new file");

        var status = _service.GetStatus(_helper.RepoPath);

        Assert.Contains(status, s =>
            s.Status == GitFileStatusKind.Untracked && s.RelativePath == "untracked.txt");
    }

    [Fact]
    public void GetStatus_DetectsStagedFile()
    {
        _helper.CreateAndStageFile("staged.txt", "staged content");

        var status = _service.GetStatus(_helper.RepoPath);

        Assert.Contains(status, s =>
            s.IsStaged && s.RelativePath == "staged.txt");
    }

    [Fact]
    public void GetFileDiff_ReturnsNullForNonRepo()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            var diff = _service.GetFileDiff(tempDir, Path.Combine(tempDir, "nope.txt"));
            Assert.Null(diff);
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    public void Dispose()
    {
        _helper.Dispose();
    }
}
