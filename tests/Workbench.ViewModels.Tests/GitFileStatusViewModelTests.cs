using Workbench.Core.Enums;
using Workbench.Core.Models;
using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class GitFileStatusViewModelTests
{
    [Theory]
    [InlineData(GitFileStatusKind.Modified, "M")]
    [InlineData(GitFileStatusKind.Added, "A")]
    [InlineData(GitFileStatusKind.Deleted, "D")]
    [InlineData(GitFileStatusKind.Untracked, "U")]
    [InlineData(GitFileStatusKind.Renamed, "R")]
    [InlineData(GitFileStatusKind.Copied, "C")]
    public void StatusLabel_ReturnsCorrectLabel(GitFileStatusKind kind, string expected)
    {
        var model = new GitFileStatus
        {
            FilePath = "/path/file.cs",
            RelativePath = "file.cs",
            Status = kind,
            IsStaged = false
        };

        var vm = new GitFileStatusViewModel(model);

        Assert.Equal(expected, vm.StatusLabel);
        Assert.Equal("file.cs", vm.RelativePath);
    }
}
