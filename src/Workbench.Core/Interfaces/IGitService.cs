using Workbench.Core.Models;

namespace Workbench.Core.Interfaces;

public interface IGitService
{
    bool IsGitRepository(string path);
    string? GetCurrentBranch(string repositoryPath);
    IReadOnlyList<GitFileStatus> GetStatus(string repositoryPath);
    GitDiffResult? GetFileDiff(string repositoryPath, string filePath);
    void Stage(string repositoryPath, string filePath);
    void Unstage(string repositoryPath, string filePath);
    void DiscardChanges(string repositoryPath, string filePath);
}
