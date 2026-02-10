using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Workbench.Core.Enums;
using Workbench.Core.Interfaces;

namespace Workbench.ViewModels;

public partial class TerminalSessionViewModel : ViewModelBase, IDisposable
{
    private readonly ITerminalService _terminalService;
    private readonly IClaudeCodeDetector _claudeDetector;

    [ObservableProperty]
    private Guid _sessionId = Guid.NewGuid();

    [ObservableProperty]
    private string _title = "Terminal";

    [ObservableProperty]
    private ClaudeCodeStatus _claudeStatus = ClaudeCodeStatus.Inactive;

    [ObservableProperty]
    private bool _isRunning;

    private string? _pendingWorkingDirectory;
    private string? _pendingShellPath;

    public event EventHandler<byte[]>? OutputReceived;
    public event EventHandler<int>? ProcessExited;

    public TerminalSessionViewModel(ITerminalService terminalService, IClaudeCodeDetector claudeDetector)
    {
        _terminalService = terminalService;
        _claudeDetector = claudeDetector;

        _terminalService.OutputReceived += (_, data) => OutputReceived?.Invoke(this, data);
        _terminalService.ProcessExited += (_, code) =>
        {
            IsRunning = false;
            ProcessExited?.Invoke(this, code);
        };

        _claudeDetector.StatusChanged += (_, status) => ClaudeStatus = status;
    }

    public void Start(string workingDirectory, string? shellPath = null, int rows = 24, int cols = 80)
    {
        _terminalService.Start(workingDirectory, shellPath, rows, cols);
        IsRunning = true;

        if (_terminalService.ProcessId.HasValue)
        {
            _claudeDetector.StartMonitoring(_terminalService.ProcessId.Value);
        }
    }

    public void DeferStart(string workingDirectory, string? shellPath = null)
    {
        _pendingWorkingDirectory = workingDirectory;
        _pendingShellPath = shellPath;
    }

    public bool StartIfPending(int rows = 24, int cols = 80)
    {
        if (_pendingWorkingDirectory != null && !IsRunning)
        {
            Start(_pendingWorkingDirectory, _pendingShellPath, rows, cols);
            _pendingWorkingDirectory = null;
            _pendingShellPath = null;
            return true;
        }
        return false;
    }

    public void SetTitle(string title) => Title = title;

    public void WriteInput(byte[] data) => _terminalService.Write(data);
    public void Resize(int rows, int cols) => _terminalService.Resize(rows, cols);

    [RelayCommand]
    public void Kill()
    {
        _terminalService.Kill();
        _claudeDetector.StopMonitoring();
        IsRunning = false;
    }

    public void Dispose()
    {
        _claudeDetector.Dispose();
        _terminalService.Dispose();
        GC.SuppressFinalize(this);
    }
}
