using NSubstitute;
using Workbench.Core.Enums;
using Workbench.Core.Interfaces;
using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class TerminalSessionViewModelTests
{
    private readonly ITerminalService _terminalService;
    private readonly IClaudeCodeDetector _claudeDetector;
    private readonly TerminalSessionViewModel _vm;

    public TerminalSessionViewModelTests()
    {
        _terminalService = Substitute.For<ITerminalService>();
        _claudeDetector = Substitute.For<IClaudeCodeDetector>();
        _vm = new TerminalSessionViewModel(_terminalService, _claudeDetector);
    }

    [Fact]
    public void Defaults_AreCorrect()
    {
        Assert.NotEqual(Guid.Empty, _vm.SessionId);
        Assert.Equal("Terminal", _vm.Title);
        Assert.Equal(ClaudeCodeStatus.Inactive, _vm.ClaudeStatus);
        Assert.False(_vm.IsRunning);
    }

    [Fact]
    public void Start_CallsTerminalService()
    {
        _terminalService.ProcessId.Returns(1234);

        _vm.Start("/path", null, 30, 120);

        _terminalService.Received(1).Start("/path", null, 30, 120);
        Assert.True(_vm.IsRunning);
    }

    [Fact]
    public void Start_StartsClaudeMonitoring()
    {
        _terminalService.ProcessId.Returns(1234);

        _vm.Start("/path");

        _claudeDetector.Received(1).StartMonitoring(1234);
    }

    [Fact]
    public void WriteInput_DelegatesToService()
    {
        var data = new byte[] { 0x41, 0x42 };

        _vm.WriteInput(data);

        _terminalService.Received(1).Write(data);
    }

    [Fact]
    public void Resize_DelegatesToService()
    {
        _vm.Resize(40, 120);

        _terminalService.Received(1).Resize(40, 120);
    }

    [Fact]
    public void Kill_StopsServiceAndDetector()
    {
        _vm.Kill();

        _terminalService.Received(1).Kill();
        _claudeDetector.Received(1).StopMonitoring();
        Assert.False(_vm.IsRunning);
    }

    [Fact]
    public void OutputReceived_RelaysFromService()
    {
        byte[]? received = null;
        _vm.OutputReceived += (_, data) => received = data;
        var testData = new byte[] { 0x48, 0x65 };

        _terminalService.OutputReceived += Raise.Event<EventHandler<byte[]>>(this, testData);

        Assert.NotNull(received);
        Assert.Equal(testData, received);
    }

    [Fact]
    public void ClaudeStatusChanged_UpdatesProperty()
    {
        _claudeDetector.StatusChanged += Raise.Event<EventHandler<ClaudeCodeStatus>>(this, ClaudeCodeStatus.Active);

        Assert.Equal(ClaudeCodeStatus.Active, _vm.ClaudeStatus);
    }

    [Fact]
    public void Dispose_DisposesServices()
    {
        _vm.Dispose();

        _terminalService.Received(1).Dispose();
        _claudeDetector.Received(1).Dispose();
    }

    [Fact]
    public void SetTitle_UpdatesTitle()
    {
        _vm.SetTitle("My Custom Shell");

        Assert.Equal("My Custom Shell", _vm.Title);
    }

    [Fact]
    public void SetTitle_RaisesPropertyChanged()
    {
        var propertyNames = new List<string>();
        _vm.PropertyChanged += (_, e) => propertyNames.Add(e.PropertyName!);

        _vm.SetTitle("New Title");

        Assert.Contains("Title", propertyNames);
    }

    [Fact]
    public void SetTitle_EmptyString_UpdatesTitle()
    {
        _vm.SetTitle("");

        Assert.Equal("", _vm.Title);
    }

    [Fact]
    public void DeferStart_DoesNotStartImmediately()
    {
        _vm.DeferStart("/path", "cmd.exe");

        _terminalService.DidNotReceive().Start(Arg.Any<string>(), Arg.Any<string?>(), Arg.Any<int>(), Arg.Any<int>());
        Assert.False(_vm.IsRunning);
    }

    [Fact]
    public void StartIfPending_StartsWithDeferredParams()
    {
        _terminalService.ProcessId.Returns(1234);

        _vm.DeferStart("/path", "cmd.exe");
        var started = _vm.StartIfPending(30, 120);

        Assert.True(started);
        _terminalService.Received(1).Start("/path", "cmd.exe", 30, 120);
        Assert.True(_vm.IsRunning);
    }

    [Fact]
    public void StartIfPending_ReturnsFalse_WhenNoPending()
    {
        var started = _vm.StartIfPending();

        Assert.False(started);
        _terminalService.DidNotReceive().Start(Arg.Any<string>(), Arg.Any<string?>(), Arg.Any<int>(), Arg.Any<int>());
    }

    [Fact]
    public void StartIfPending_ReturnsFalse_WhenAlreadyRunning()
    {
        _terminalService.ProcessId.Returns(1234);
        _vm.Start("/path", "cmd.exe");

        _vm.DeferStart("/other", "pwsh.exe");
        var started = _vm.StartIfPending();

        Assert.False(started);
        // Start was called only once (the initial Start call)
        _terminalService.Received(1).Start(Arg.Any<string>(), Arg.Any<string?>(), Arg.Any<int>(), Arg.Any<int>());
    }

    [Fact]
    public void StartIfPending_ClearsPendingAfterStart()
    {
        _terminalService.ProcessId.Returns(1234);

        _vm.DeferStart("/path", "cmd.exe");
        _vm.StartIfPending(24, 80);

        // Second call should not start again
        var started = _vm.StartIfPending(30, 120);

        Assert.False(started);
        _terminalService.Received(1).Start(Arg.Any<string>(), Arg.Any<string?>(), Arg.Any<int>(), Arg.Any<int>());
    }
}
