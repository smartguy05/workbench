using Workbench.Core.Enums;

namespace Workbench.Core.Interfaces;

public interface IClaudeCodeDetector : IDisposable
{
    ClaudeCodeStatus CurrentStatus { get; }
    void StartMonitoring(int shellProcessId);
    void StopMonitoring();
    event EventHandler<ClaudeCodeStatus>? StatusChanged;
}
