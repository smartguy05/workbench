using Workbench.Core.Enums;
using Workbench.Services;

namespace Workbench.Services.Tests;

public class ClaudeCodeDetectorTests : IDisposable
{
    private readonly ClaudeCodeDetector _detector;

    public ClaudeCodeDetectorTests()
    {
        _detector = new ClaudeCodeDetector();
    }

    [Fact]
    public void InitialStatus_IsInactive()
    {
        Assert.Equal(ClaudeCodeStatus.Inactive, _detector.CurrentStatus);
    }

    [Fact]
    public void StopMonitoring_SetsStatusToInactive()
    {
        var statuses = new List<ClaudeCodeStatus>();
        _detector.StatusChanged += (_, s) => statuses.Add(s);

        _detector.StartMonitoring(999999); // Non-existent PID
        _detector.StopMonitoring();

        Assert.Equal(ClaudeCodeStatus.Inactive, _detector.CurrentStatus);
    }

    [Fact]
    public void StopMonitoring_WithoutStart_DoesNotThrow()
    {
        // Should not throw
        _detector.StopMonitoring();
        Assert.Equal(ClaudeCodeStatus.Inactive, _detector.CurrentStatus);
    }

    [Fact]
    public void Dispose_MultipleTimes_DoesNotThrow()
    {
        _detector.Dispose();
        _detector.Dispose(); // Should not throw
    }

    [Fact]
    public void IsChildOf_SamePid_ReturnsTrue()
    {
        // A process is a child of itself (the walk starts at childPid)
        var currentPid = Environment.ProcessId;
        Assert.True(ClaudeCodeDetector.IsChildOf(currentPid, currentPid));
    }

    [Fact]
    public void IsChildOf_NonExistentChild_ReturnsFalse()
    {
        Assert.False(ClaudeCodeDetector.IsChildOf(999999, 1));
    }

    [Fact]
    public void IsChildOf_NonExistentParent_ReturnsFalse()
    {
        var currentPid = Environment.ProcessId;
        Assert.False(ClaudeCodeDetector.IsChildOf(currentPid, 999999));
    }

    public void Dispose()
    {
        _detector.Dispose();
    }
}
