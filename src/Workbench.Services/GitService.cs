using LibGit2Sharp;
using Workbench.Core.Enums;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;
using GitDiffResult = Workbench.Core.Models.GitDiffResult;
using GitFileStatus = Workbench.Core.Models.GitFileStatus;

namespace Workbench.Services;

public class GitService : IGitService
{
    public bool IsGitRepository(string path)
    {
        try
        {
            var repoPath = Repository.Discover(path);
            return repoPath != null;
        }
        catch
        {
            return false;
        }
    }

    public string? GetCurrentBranch(string repositoryPath)
    {
        try
        {
            var repoPath = Repository.Discover(repositoryPath);
            if (repoPath == null) return null;

            using var repo = new Repository(repoPath);
            return repo.Head?.FriendlyName;
        }
        catch
        {
            return null;
        }
    }

    public IReadOnlyList<GitFileStatus> GetStatus(string repositoryPath)
    {
        var results = new List<GitFileStatus>();

        try
        {
            var repoPath = Repository.Discover(repositoryPath);
            if (repoPath == null) return results;

            using var repo = new Repository(repoPath);
            var status = repo.RetrieveStatus(new StatusOptions());

            foreach (var entry in status)
            {
                var mapped = MapStatus(entry, repositoryPath, repo.Info.WorkingDirectory);
                if (mapped != null)
                {
                    results.AddRange(mapped);
                }
            }
        }
        catch
        {
            // Return empty on error
        }

        return results;
    }

    private static List<GitFileStatus>? MapStatus(StatusEntry entry, string repositoryPath, string workingDirectory)
    {
        var results = new List<GitFileStatus>();
        var relativePath = entry.FilePath;
        var fullPath = Path.Combine(workingDirectory, relativePath);

        // Staged changes
        if (entry.State.HasFlag(FileStatus.NewInIndex))
            results.Add(CreateStatus(fullPath, relativePath, GitFileStatusKind.Added, isStaged: true));
        else if (entry.State.HasFlag(FileStatus.ModifiedInIndex))
            results.Add(CreateStatus(fullPath, relativePath, GitFileStatusKind.Modified, isStaged: true));
        else if (entry.State.HasFlag(FileStatus.DeletedFromIndex))
            results.Add(CreateStatus(fullPath, relativePath, GitFileStatusKind.Deleted, isStaged: true));
        else if (entry.State.HasFlag(FileStatus.RenamedInIndex))
            results.Add(CreateStatus(fullPath, relativePath, GitFileStatusKind.Renamed, isStaged: true));

        // Unstaged changes
        if (entry.State.HasFlag(FileStatus.ModifiedInWorkdir))
            results.Add(CreateStatus(fullPath, relativePath, GitFileStatusKind.Modified, isStaged: false));
        else if (entry.State.HasFlag(FileStatus.DeletedFromWorkdir))
            results.Add(CreateStatus(fullPath, relativePath, GitFileStatusKind.Deleted, isStaged: false));
        else if (entry.State.HasFlag(FileStatus.NewInWorkdir))
            results.Add(CreateStatus(fullPath, relativePath, GitFileStatusKind.Untracked, isStaged: false));
        else if (entry.State.HasFlag(FileStatus.RenamedInWorkdir))
            results.Add(CreateStatus(fullPath, relativePath, GitFileStatusKind.Renamed, isStaged: false));

        return results.Count > 0 ? results : null;
    }

    private static GitFileStatus CreateStatus(string fullPath, string relativePath, GitFileStatusKind kind, bool isStaged)
    {
        return new GitFileStatus
        {
            FilePath = fullPath,
            RelativePath = relativePath,
            Status = kind,
            IsStaged = isStaged
        };
    }

    public GitDiffResult? GetFileDiff(string repositoryPath, string filePath)
    {
        try
        {
            var repoPath = Repository.Discover(repositoryPath);
            if (repoPath == null) return null;

            using var repo = new Repository(repoPath);
            var relativePath = Path.GetRelativePath(repo.Info.WorkingDirectory, filePath)
                .Replace('\\', '/');

            var patch = repo.Diff.Compare<Patch>(new[] { relativePath });
            if (patch == null) return null;

            var patchEntry = patch[relativePath];
            if (patchEntry == null) return null;

            var result = new GitDiffResult
            {
                FilePath = filePath,
                OldContent = patchEntry.Patch
            };

            // Parse hunks
            var hunk = new DiffHunk();
            foreach (var line in patchEntry.LinesAdded > 0 || patchEntry.LinesDeleted > 0
                ? ParsePatchLines(patchEntry.Patch)
                : Array.Empty<DiffLine>())
            {
                result.Hunks.Add(new DiffHunk { Lines = new List<DiffLine> { line } });
            }

            return result;
        }
        catch
        {
            return null;
        }
    }

    private static IEnumerable<DiffLine> ParsePatchLines(string patch)
    {
        foreach (var line in patch.Split('\n'))
        {
            if (line.StartsWith('+') && !line.StartsWith("+++"))
                yield return new DiffLine { Type = DiffLineType.Added, Content = line[1..] };
            else if (line.StartsWith('-') && !line.StartsWith("---"))
                yield return new DiffLine { Type = DiffLineType.Deleted, Content = line[1..] };
            else if (line.StartsWith("@@"))
                yield return new DiffLine { Type = DiffLineType.Header, Content = line };
            else
                yield return new DiffLine { Type = DiffLineType.Context, Content = line.Length > 0 ? line[1..] : line };
        }
    }

    public void Stage(string repositoryPath, string filePath)
    {
        try
        {
            var repoPath = Repository.Discover(repositoryPath);
            if (repoPath == null) return;

            using var repo = new Repository(repoPath);
            var relativePath = Path.GetRelativePath(repo.Info.WorkingDirectory, filePath).Replace('\\', '/');
            Commands.Stage(repo, relativePath);
        }
        catch
        {
            // Git operation failed
        }
    }

    public void Unstage(string repositoryPath, string filePath)
    {
        try
        {
            var repoPath = Repository.Discover(repositoryPath);
            if (repoPath == null) return;

            using var repo = new Repository(repoPath);
            var relativePath = Path.GetRelativePath(repo.Info.WorkingDirectory, filePath).Replace('\\', '/');
            Commands.Unstage(repo, relativePath);
        }
        catch
        {
            // Git operation failed
        }
    }

    public void DiscardChanges(string repositoryPath, string filePath)
    {
        try
        {
            var repoPath = Repository.Discover(repositoryPath);
            if (repoPath == null) return;

            using var repo = new Repository(repoPath);
            var relativePath = Path.GetRelativePath(repo.Info.WorkingDirectory, filePath).Replace('\\', '/');
            var options = new CheckoutOptions { CheckoutModifiers = CheckoutModifiers.Force };
            repo.CheckoutPaths(repo.Head.FriendlyName, new[] { relativePath }, options);
        }
        catch
        {
            // Git operation failed
        }
    }
}
