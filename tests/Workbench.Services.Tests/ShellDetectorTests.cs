using Workbench.Terminal;

namespace Workbench.Services.Tests;

public class ShellDetectorTests
{
    [Fact]
    public void GetDefaultShell_ReturnsNonEmptyString()
    {
        var detector = new ShellDetector();

        var shell = detector.GetDefaultShell();

        Assert.False(string.IsNullOrEmpty(shell));
    }

    [Fact]
    public void GetDefaultShell_OnWindows_ReturnsExe()
    {
        if (!OperatingSystem.IsWindows()) return;

        var detector = new ShellDetector();
        var shell = detector.GetDefaultShell();

        Assert.EndsWith(".exe", shell, StringComparison.OrdinalIgnoreCase);
    }
}
