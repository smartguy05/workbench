using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;
using Workbench.Core.Interfaces;
using Workbench.Terminal.Interop;

namespace Workbench.Terminal;

public class WindowsTerminalService : ITerminalService
{
    private static readonly string LogPath = Path.Combine(Path.GetTempPath(), "workbench-terminal.log");

    private static void Log(string message)
    {
        try { File.AppendAllText(LogPath, $"[{DateTime.Now:HH:mm:ss.fff}] [WTS] {message}\n"); }
        catch { }
    }
    private IntPtr _pseudoConsoleHandle;
    private Process? _process;
    private SafeFileHandle? _pipeIn;
    private SafeFileHandle? _pipeOut;
    private SafeFileHandle? _inputReadSide;
    private SafeFileHandle? _outputWriteSide;
    private FileStream? _outputStream;
    private FileStream? _inputStream;
    private Thread? _readThread;
    private volatile bool _disposed;

    public int? ProcessId => _process?.Id;
    public bool IsRunning => _process != null && !_process.HasExited;

    public event EventHandler<byte[]>? OutputReceived;
    public event EventHandler<int>? ProcessExited;

    private static readonly HashSet<string> AllowedShellNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "cmd.exe", "powershell.exe", "pwsh.exe", "bash.exe", "wsl.exe",
        "git-bash.exe", "nu.exe", "fish.exe", "zsh.exe"
    };

    public void Start(string workingDirectory, string? shellPath = null, int rows = 24, int cols = 80)
    {
        var shell = shellPath ?? new ShellDetector().GetDefaultShell();
        Log($"Start: shell={shell}, workDir={workingDirectory}, rows={rows}, cols={cols}");
        ValidateShellPath(shell);

        // Create pipes
        CreatePipe(out var inputReadSide, out var inputWriteSide);
        CreatePipe(out var outputReadSide, out var outputWriteSide);

        // Create pseudo console
        var size = new WindowsConPty.COORD((short)cols, (short)rows);
        var result = WindowsConPty.CreatePseudoConsole(size, inputReadSide, outputWriteSide, 0, out _pseudoConsoleHandle);
        if (result != 0) throw new InvalidOperationException($"CreatePseudoConsole failed: 0x{result:X8}");

        _pipeIn = inputWriteSide;
        _pipeOut = outputReadSide;

        // Keep references alive - ConPTY may not duplicate handles on all Windows versions
        _inputReadSide = inputReadSide;
        _outputWriteSide = outputWriteSide;

        // Create process attached to the pseudo console via STARTUPINFOEX
        StartProcessWithPseudoConsole(shell, workingDirectory);
        Log($"Start: process started, PID={_process?.Id}, HasExited={_process?.HasExited}");

        // Create persistent streams for I/O
        _inputStream = new FileStream(_pipeIn, FileAccess.Write);
        _outputStream = new FileStream(_pipeOut, FileAccess.Read);
        _readThread = new Thread(ReadOutput) { IsBackground = true, Name = "PTY-Read" };
        _readThread.Start();
    }

    private void StartProcessWithPseudoConsole(string shell, string workingDirectory)
    {
        // Initialize proc thread attribute list
        var lpSize = IntPtr.Zero;
        WindowsConPty.InitializeProcThreadAttributeList(IntPtr.Zero, 1, 0, ref lpSize);

        var attributeList = Marshal.AllocHGlobal(lpSize.ToInt32());
        try
        {
            if (!WindowsConPty.InitializeProcThreadAttributeList(attributeList, 1, 0, ref lpSize))
                throw new InvalidOperationException($"InitializeProcThreadAttributeList failed: {Marshal.GetLastWin32Error()}");

            // Attach pseudo console handle to the attribute list
            if (!WindowsConPty.UpdateProcThreadAttribute(
                    attributeList, 0,
                    (IntPtr)WindowsConPty.PROC_THREAD_ATTRIBUTE_PSEUDOCONSOLE,
                    _pseudoConsoleHandle,
                    (IntPtr)IntPtr.Size,
                    IntPtr.Zero, IntPtr.Zero))
                throw new InvalidOperationException($"UpdateProcThreadAttribute failed: {Marshal.GetLastWin32Error()}");

            // Set up STARTUPINFOEX
            var startupInfo = new WindowsConPty.STARTUPINFOEX();
            startupInfo.StartupInfo.cb = Marshal.SizeOf<WindowsConPty.STARTUPINFOEX>();
            startupInfo.lpAttributeList = attributeList;

            // Create process with EXTENDED_STARTUPINFO_PRESENT so it attaches to ConPTY
            var commandLine = new StringBuilder(shell);
            if (!WindowsConPty.CreateProcessW(
                    null, commandLine,
                    IntPtr.Zero, IntPtr.Zero,
                    false, WindowsConPty.EXTENDED_STARTUPINFO_PRESENT,
                    IntPtr.Zero, workingDirectory,
                    ref startupInfo, out var processInfo))
                throw new InvalidOperationException($"CreateProcessW failed: {Marshal.GetLastWin32Error()}");

            // Close the thread handle (not needed)
            WindowsConPty.CloseHandle(processInfo.hThread);

            // Wrap in a Process object for monitoring
            _process = Process.GetProcessById(processInfo.dwProcessId);
            _process.EnableRaisingEvents = true;
            _process.Exited += (_, _) =>
            {
                Log($"ProcessExited: PID={processInfo.dwProcessId}, ExitCode={(_process.HasExited ? _process.ExitCode : -1)}");
                if (!_disposed)
                {
                    try { ProcessExited?.Invoke(this, _process.ExitCode); }
                    catch { /* event handler failure is non-critical */ }
                }
            };

            // Close the native process handle (Process object has its own)
            WindowsConPty.CloseHandle(processInfo.hProcess);
        }
        finally
        {
            WindowsConPty.DeleteProcThreadAttributeList(attributeList);
            Marshal.FreeHGlobal(attributeList);
        }
    }

    private static void ValidateShellPath(string shell)
    {
        var fileName = Path.GetFileName(shell);
        if (!AllowedShellNames.Contains(fileName))
        {
            throw new ArgumentException($"Shell executable '{fileName}' is not in the allowed list.", nameof(shell));
        }

        // Ensure the path doesn't contain traversal sequences
        var fullPath = Path.GetFullPath(shell);
        if (fullPath != shell && !File.Exists(fullPath))
        {
            // If the shell is just a filename (e.g., "cmd.exe"), PATH resolution is acceptable
            if (Path.IsPathRooted(shell) && !File.Exists(shell))
            {
                throw new ArgumentException($"Shell executable not found: '{shell}'", nameof(shell));
            }
        }
    }

    private static void CreatePipe(out SafeFileHandle readSide, out SafeFileHandle writeSide)
    {
        if (!WindowsConPty.CreatePipe(out readSide, out writeSide, IntPtr.Zero, 0))
            throw new InvalidOperationException("CreatePipe failed");
    }

    private void ReadOutput()
    {
        Log($"ReadOutput: thread started, PID={_process?.Id}");
        var buffer = new byte[4096];
        try
        {
            while (!_disposed && _outputStream != null)
            {
                var bytesRead = _outputStream.Read(buffer, 0, buffer.Length);
                Log($"ReadOutput: Read returned {bytesRead} bytes, disposed={_disposed}, processExited={_process?.HasExited}");
                if (bytesRead <= 0) break;
                var data = new byte[bytesRead];
                Array.Copy(buffer, data, bytesRead);
                OutputReceived?.Invoke(this, data);
            }
            Log("ReadOutput: loop exited normally");
        }
        catch (ObjectDisposedException ex) { Log($"ReadOutput: ObjectDisposedException: {ex.Message}"); }
        catch (IOException ex) { Log($"ReadOutput: IOException: {ex.Message}"); }
        catch (Exception ex) { Log($"ReadOutput: Unexpected exception: {ex.GetType().Name}: {ex.Message}"); }
    }

    public void Write(byte[] data)
    {
        Log($"Write: {data.Length} bytes, disposed={_disposed}, stream null={_inputStream == null}, processExited={_process?.HasExited}");
        if (_disposed || _inputStream == null) return;
        try
        {
            _inputStream.Write(data, 0, data.Length);
            _inputStream.Flush();
            Log($"Write: success");
        }
        catch (ObjectDisposedException ex) { Log($"Write: ObjectDisposedException: {ex.Message}"); }
        catch (IOException ex) { Log($"Write: IOException: {ex.Message}"); }
    }

    public void Resize(int rows, int cols)
    {
        if (_pseudoConsoleHandle != IntPtr.Zero)
        {
            var size = new WindowsConPty.COORD((short)cols, (short)rows);
            WindowsConPty.ResizePseudoConsole(_pseudoConsoleHandle, size);
        }
    }

    public void Kill()
    {
        try { _process?.Kill(entireProcessTree: true); } catch { }
    }

    public void Dispose()
    {
        if (_disposed) return;
        Log($"Dispose: called, PID={_process?.Id}, HasExited={_process?.HasExited}");
        _disposed = true;

        Kill();

        if (_pseudoConsoleHandle != IntPtr.Zero)
        {
            WindowsConPty.ClosePseudoConsole(_pseudoConsoleHandle);
            _pseudoConsoleHandle = IntPtr.Zero;
        }

        _inputStream?.Dispose();
        _outputStream?.Dispose();
        _pipeIn?.Dispose();
        _pipeOut?.Dispose();
        _inputReadSide?.Dispose();
        _outputWriteSide?.Dispose();
        _process?.Dispose();

        GC.SuppressFinalize(this);
    }
}
