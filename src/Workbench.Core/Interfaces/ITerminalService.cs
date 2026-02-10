namespace Workbench.Core.Interfaces;

public interface ITerminalService : IDisposable
{
    int? ProcessId { get; }
    bool IsRunning { get; }
    void Start(string workingDirectory, string? shellPath = null, int rows = 24, int cols = 80);
    void Write(byte[] data);
    void Resize(int rows, int cols);
    void Kill();
    event EventHandler<byte[]>? OutputReceived;
    event EventHandler<int>? ProcessExited;
}
