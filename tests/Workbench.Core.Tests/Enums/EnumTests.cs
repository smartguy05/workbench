using Workbench.Core.Enums;

namespace Workbench.Core.Tests.Enums;

public class EnumTests
{
    [Fact]
    public void FileChangeKind_HasExpectedValues()
    {
        var values = Enum.GetValues<FileChangeKind>();
        Assert.Equal(4, values.Length);
        Assert.Contains(FileChangeKind.Created, values);
        Assert.Contains(FileChangeKind.Modified, values);
        Assert.Contains(FileChangeKind.Deleted, values);
        Assert.Contains(FileChangeKind.Renamed, values);
    }

    [Fact]
    public void DiffLineType_HasExpectedValues()
    {
        var values = Enum.GetValues<DiffLineType>();
        Assert.Equal(4, values.Length);
        Assert.Contains(DiffLineType.Context, values);
        Assert.Contains(DiffLineType.Added, values);
        Assert.Contains(DiffLineType.Deleted, values);
        Assert.Contains(DiffLineType.Header, values);
    }

    [Fact]
    public void ClaudeCodeStatus_HasExpectedValues()
    {
        var values = Enum.GetValues<ClaudeCodeStatus>();
        Assert.Equal(3, values.Length);
        Assert.Contains(ClaudeCodeStatus.Inactive, values);
        Assert.Contains(ClaudeCodeStatus.Active, values);
        Assert.Contains(ClaudeCodeStatus.Waiting, values);
    }

    [Fact]
    public void DiagnosticSeverity_HasExpectedValues()
    {
        var values = Enum.GetValues<DiagnosticSeverity>();
        Assert.Equal(4, values.Length);
        Assert.Contains(DiagnosticSeverity.Error, values);
        Assert.Contains(DiagnosticSeverity.Warning, values);
        Assert.Contains(DiagnosticSeverity.Information, values);
        Assert.Contains(DiagnosticSeverity.Hint, values);
    }

    [Fact]
    public void SplitOrientation_HasExpectedValues()
    {
        var values = Enum.GetValues<SplitOrientation>();
        Assert.Equal(2, values.Length);
        Assert.Contains(SplitOrientation.Horizontal, values);
        Assert.Contains(SplitOrientation.Vertical, values);
    }

    [Fact]
    public void GitFileStatusKind_HasExpectedValues()
    {
        var values = Enum.GetValues<GitFileStatusKind>();
        Assert.Equal(6, values.Length);
        Assert.Contains(GitFileStatusKind.Modified, values);
        Assert.Contains(GitFileStatusKind.Added, values);
        Assert.Contains(GitFileStatusKind.Deleted, values);
        Assert.Contains(GitFileStatusKind.Untracked, values);
        Assert.Contains(GitFileStatusKind.Renamed, values);
        Assert.Contains(GitFileStatusKind.Copied, values);
    }
}
