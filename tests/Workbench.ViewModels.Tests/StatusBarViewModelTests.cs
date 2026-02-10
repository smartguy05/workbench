using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class StatusBarViewModelTests
{
    [Fact]
    public void Defaults_AreCorrect()
    {
        var vm = new StatusBarViewModel();

        Assert.Equal(1, vm.CursorLine);
        Assert.Equal(1, vm.CursorColumn);
        Assert.Equal("UTF-8", vm.Encoding);
        Assert.Equal("LF", vm.LineEnding);
        Assert.Equal("Plain Text", vm.Language);
        Assert.Equal("", vm.BranchName);
        Assert.Equal("", vm.ClaudeCodeSummary);
        Assert.Equal(0, vm.ErrorCount);
        Assert.Equal(0, vm.WarningCount);
    }

    [Fact]
    public void Properties_RaisePropertyChanged()
    {
        var vm = new StatusBarViewModel();
        var changed = new List<string>();
        vm.PropertyChanged += (_, e) => changed.Add(e.PropertyName!);

        vm.CursorLine = 42;
        vm.CursorColumn = 15;
        vm.Language = "C#";
        vm.BranchName = "main";

        Assert.Contains("CursorLine", changed);
        Assert.Contains("CursorColumn", changed);
        Assert.Contains("Language", changed);
        Assert.Contains("BranchName", changed);
    }
}
