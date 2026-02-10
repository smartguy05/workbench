using Workbench.Core.Enums;
using Workbench.Core.Models;

namespace Workbench.Core.Tests.Models;

public class TerminalSessionInfoTests
{
    [Fact]
    public void Constructor_SetsDefaults()
    {
        var info = new TerminalSessionInfo();

        Assert.NotEqual(Guid.Empty, info.Id);
        Assert.Equal("Terminal", info.Title);
        Assert.Equal(string.Empty, info.WorkingDirectory);
        Assert.Null(info.ProcessId);
        Assert.Equal(ClaudeCodeStatus.Inactive, info.ClaudeStatus);
    }
}
