using NSubstitute;
using Workbench.Core.Interfaces;
using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class TerminalTabViewModelTests
{
    private readonly ITerminalService _terminalService;
    private readonly IClaudeCodeDetector _claudeDetector;
    private readonly TerminalSessionViewModel _session;

    public TerminalTabViewModelTests()
    {
        _terminalService = Substitute.For<ITerminalService>();
        _claudeDetector = Substitute.For<IClaudeCodeDetector>();
        _session = new TerminalSessionViewModel(_terminalService, _claudeDetector);
    }

    [Fact]
    public void Constructor_SetsInitialTitle()
    {
        var tab = new TerminalTabViewModel(_session);

        Assert.Equal("Terminal", tab.Title);
    }

    [Fact]
    public void Title_UpdatesWhenSessionTitleChanges()
    {
        var tab = new TerminalTabViewModel(_session);

        _session.SetTitle("bash - ~/projects");

        Assert.Equal("bash - ~/projects", tab.Title);
    }

    [Fact]
    public void Title_TracksMultipleSessionTitleChanges()
    {
        var tab = new TerminalTabViewModel(_session);

        _session.SetTitle("first");
        Assert.Equal("first", tab.Title);

        _session.SetTitle("second");
        Assert.Equal("second", tab.Title);
    }
}
