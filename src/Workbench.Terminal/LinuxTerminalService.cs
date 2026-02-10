using System.Runtime.InteropServices;
using Workbench.Core.Interfaces;
using Workbench.Terminal.Interop;

namespace Workbench.Terminal;

public class LinuxTerminalService : ITerminalService
{
    private int _masterFd = -1;
    private int _childPid = -1;
    private Thread? _readThread;
    private volatile bool _disposed;

    public int? ProcessId => _childPid > 0 ? _childPid : null;
    public bool IsRunning
    {
        get
        {
            if (_childPid <= 0) return false;
            var result = LinuxPty.waitpid(_childPid, out _, LinuxPty.WNOHANG);
            return result == 0;
        }
    }

    public event EventHandler<byte[]>? OutputReceived;
    public event EventHandler<int>? ProcessExited;

    private static readonly HashSet<string> AllowedShellNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "bash", "zsh", "fish", "sh", "dash", "ksh", "tcsh", "csh", "nu", "pwsh",
        "bash.exe", "zsh.exe", "fish.exe", "pwsh.exe"
    };

    public void Start(string workingDirectory, string? shellPath = null, int rows = 24, int cols = 80)
    {
        var shell = shellPath ?? new ShellDetector().GetDefaultShell();
        ValidateShellPath(shell);

        _childPid = LinuxPty.forkpty(out _masterFd, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);

        if (_childPid == 0)
        {
            // Child process
            Environment.CurrentDirectory = workingDirectory;
            var shellPtr = Marshal.StringToHGlobalAnsi(shell);
            var argv = Marshal.AllocHGlobal(IntPtr.Size * 2);
            Marshal.WriteIntPtr(argv, 0, shellPtr);
            Marshal.WriteIntPtr(argv, IntPtr.Size, IntPtr.Zero);
            LinuxPty.execvp(shellPtr, argv);
            Environment.Exit(1);
        }
        else if (_childPid > 0)
        {
            // Parent - resize
            Resize(rows, cols);

            _readThread = new Thread(ReadOutput) { IsBackground = true, Name = "PTY-Read" };
            _readThread.Start();
        }
        else
        {
            throw new InvalidOperationException("forkpty failed");
        }
    }

    private static void ValidateShellPath(string shell)
    {
        var fileName = Path.GetFileName(shell);
        if (!AllowedShellNames.Contains(fileName))
        {
            throw new ArgumentException($"Shell executable '{fileName}' is not in the allowed list.", nameof(shell));
        }

        // For rooted paths, verify the file exists
        if (Path.IsPathRooted(shell) && !File.Exists(shell))
        {
            throw new ArgumentException($"Shell executable not found: '{shell}'", nameof(shell));
        }
    }

    private unsafe void ReadOutput()
    {
        var buffer = new byte[4096];
        try
        {
            while (!_disposed && _masterFd >= 0)
            {
                fixed (byte* ptr = buffer)
                {
                    var bytesRead = LinuxPty.read(_masterFd, (IntPtr)ptr, (IntPtr)buffer.Length);
                    if (bytesRead.ToInt64() <= 0) break;

                    var data = new byte[bytesRead.ToInt64()];
                    Array.Copy(buffer, data, data.Length);
                    OutputReceived?.Invoke(this, data);
                }
            }
        }
        catch { }
        finally
        {
            if (!_disposed && _childPid > 0)
            {
                LinuxPty.waitpid(_childPid, out var status, 0);
                ProcessExited?.Invoke(this, status);
            }
        }
    }

    public unsafe void Write(byte[] data)
    {
        if (_masterFd < 0) return;
        fixed (byte* ptr = data)
        {
            LinuxPty.write(_masterFd, (IntPtr)ptr, (IntPtr)data.Length);
        }
    }

    public void Resize(int rows, int cols)
    {
        if (_masterFd < 0) return;
        var ws = new LinuxPty.WinSize
        {
            ws_row = (ushort)rows,
            ws_col = (ushort)cols
        };
        LinuxPty.ioctl(_masterFd, LinuxPty.TIOCSWINSZ, ref ws);
    }

    public void Kill()
    {
        if (_childPid > 0)
        {
            try { LinuxPty.kill(_childPid, LinuxPty.SIGTERM); } catch { }
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        Kill();

        if (_masterFd >= 0)
        {
            LinuxPty.close(_masterFd);
            _masterFd = -1;
        }

        GC.SuppressFinalize(this);
    }
}
