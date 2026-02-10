using LibGit2Sharp;

namespace Workbench.Services.Tests.Helpers;

public class GitTestHelper : IDisposable
{
    public string RepoPath { get; }

    public GitTestHelper()
    {
        RepoPath = Path.Combine(Path.GetTempPath(), "WorkbenchGitTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(RepoPath);

        Repository.Init(RepoPath);

        // Create initial commit so HEAD is valid
        using var repo = new Repository(RepoPath);
        var filePath = Path.Combine(RepoPath, "initial.txt");
        File.WriteAllText(filePath, "initial content");
        Commands.Stage(repo, "initial.txt");

        var sig = new Signature("Test", "test@test.com", DateTimeOffset.Now);
        repo.Commit("Initial commit", sig, sig);
    }

    public void CreateFile(string relativePath, string content)
    {
        var fullPath = Path.Combine(RepoPath, relativePath);
        var dir = Path.GetDirectoryName(fullPath);
        if (dir != null && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        File.WriteAllText(fullPath, content);
    }

    public void ModifyFile(string relativePath, string content)
    {
        File.WriteAllText(Path.Combine(RepoPath, relativePath), content);
    }

    public void CreateAndStageFile(string relativePath, string content)
    {
        CreateFile(relativePath, content);
        using var repo = new Repository(RepoPath);
        Commands.Stage(repo, relativePath);
    }

    public void Dispose()
    {
        // LibGit2Sharp locks files; retry cleanup
        for (var i = 0; i < 3; i++)
        {
            try
            {
                ForceDeleteDirectory(RepoPath);
                return;
            }
            catch
            {
                Thread.Sleep(100);
            }
        }
    }

    private static void ForceDeleteDirectory(string path)
    {
        if (!Directory.Exists(path)) return;

        foreach (var file in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(file, FileAttributes.Normal);
        }
        Directory.Delete(path, true);
    }
}
