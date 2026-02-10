using NSubstitute;
using Workbench.Core.Interfaces;
using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class TerminalPanelViewModelTests
{
    private readonly TerminalPanelViewModel _vm;

    public TerminalPanelViewModelTests()
    {
        _vm = new TerminalPanelViewModel();
    }

    private static TerminalSessionViewModel CreateSession()
    {
        var ts = Substitute.For<ITerminalService>();
        var cd = Substitute.For<IClaudeCodeDetector>();
        return new TerminalSessionViewModel(ts, cd);
    }

    [Fact]
    public void CreateTab_AddsTabWhenSessionCreated()
    {
        var session = CreateSession();
        _vm.CreateSessionRequested += () => session;

        _vm.CreateTab();

        Assert.Single(_vm.Tabs);
        Assert.NotNull(_vm.ActiveTab);
    }

    [Fact]
    public void CreateTab_DoesNothing_WhenNoHandler()
    {
        _vm.CreateTab();

        Assert.Empty(_vm.Tabs);
        Assert.Null(_vm.ActiveTab);
    }

    [Fact]
    public void CloseTab_RemovesTab()
    {
        var session = CreateSession();
        _vm.CreateSessionRequested += () => session;
        _vm.CreateTab();
        var tab = _vm.Tabs[0];

        _vm.CloseTab(tab);

        Assert.Empty(_vm.Tabs);
        Assert.Null(_vm.ActiveTab);
    }

    [Fact]
    public void CloseTab_SetsAdjacentActive()
    {
        var s1 = CreateSession();
        var s2 = CreateSession();
        var callCount = 0;
        _vm.CreateSessionRequested += () => ++callCount == 1 ? s1 : s2;

        _vm.CreateTab();
        _vm.CreateTab();
        var firstTab = _vm.Tabs[0];

        _vm.ActiveTab = firstTab;
        _vm.CloseTab(firstTab);

        Assert.Single(_vm.Tabs);
        Assert.NotNull(_vm.ActiveTab);
    }
}
