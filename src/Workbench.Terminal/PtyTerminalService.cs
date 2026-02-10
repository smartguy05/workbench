using System.Text;
using Pty.Net;
using Workbench.Core.Interfaces;

namespace Workbench.Terminal;

/// <summary>
/// Cross-platform terminal service using the PTY NuGet package.
/// Supports Windows (ConPTY), Linux (forkpty), and macOS.
/// </summary>
public class PtyTerminalService : ITerminalService
{
    private IPtyConnection? _connection;
    private CancellationTokenSource? _readCts;
    private Task? _readTask;
    private bool _disposed;

    public int? ProcessId => _connection?.Pid;
    public bool IsRunning => _connection != null && !_disposed;

    public event EventHandler<byte[]>? OutputReceived;
    public event EventHandler<int>? ProcessExited;

    public void Start(string workingDirectory, string? shellPath = null, int rows = 24, int cols = 80)
    {
        if (_connection != null)
            throw new InvalidOperationException("Terminal already started");

        // Determine shell
        shellPath ??= GetDefaultShell();

        var options = new PtyOptions
        {
            Name = "Workbench Terminal",
            App = shellPath,
            Cwd = workingDirectory,
            Cols = cols,
            Rows = rows,
            Environment = GetEnvironment()
        };

        // Spawn the process synchronously (the library handles async internally)
        _connection = PtyProvider.SpawnAsync(options, CancellationToken.None).GetAwaiter().GetResult();

        // Subscribe to process exit
        _connection.ProcessExited += (sender, e) =>
        {
            ProcessExited?.Invoke(this, _connection.ExitCode);
        };

        // Start reading output
        _readCts = new CancellationTokenSource();
        _readTask = ReadOutputAsync(_readCts.Token);
    }

    private async Task ReadOutputAsync(CancellationToken cancellationToken)
    {
        if (_connection == null) return;

        var buffer = new byte[4096];
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var bytesRead = await _connection.ReaderStream.ReadAsync(buffer, cancellationToken);
                if (bytesRead == 0)
                    break; // Stream closed

                var data = new byte[bytesRead];
                Array.Copy(buffer, data, bytesRead);
                OutputReceived?.Invoke(this, data);
            }
        }
        catch (OperationCanceledException)
        {
            // Normal cancellation
        }
        catch (Exception)
        {
            // Stream closed or error - process likely exited
        }
    }

    public void Write(byte[] data)
    {
        if (_connection == null || _disposed) return;

        try
        {
            _connection.WriterStream.Write(data);
            _connection.WriterStream.Flush();
        }
        catch (Exception)
        {
            // Ignore write errors if process has exited
        }
    }

    public void Resize(int rows, int cols)
    {
        if (_connection == null || _disposed) return;

        try
        {
            _connection.Resize(cols, rows);
        }
        catch (Exception)
        {
            // Ignore resize errors
        }
    }

    public void Kill()
    {
        if (_connection == null || _disposed) return;

        try
        {
            _connection.Kill();
        }
        catch (Exception)
        {
            // Ignore kill errors
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _readCts?.Cancel();

        try
        {
            _readTask?.Wait(TimeSpan.FromSeconds(1));
        }
        catch { }

        _readCts?.Dispose();
        _connection?.Dispose();
        _connection = null;
    }

    private static string GetDefaultShell()
    {
        if (OperatingSystem.IsWindows())
        {
            // Prefer PowerShell Core, then Windows PowerShell, then cmd
            var pwshPath = FindInPath("pwsh.exe");
            if (pwshPath != null) return pwshPath;

            var powershellPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.System),
                "WindowsPowerShell", "v1.0", "powershell.exe");
            if (File.Exists(powershellPath)) return powershellPath;

            return Environment.GetEnvironmentVariable("COMSPEC") ?? "cmd.exe";
        }
        else
        {
            return Environment.GetEnvironmentVariable("SHELL") ?? "/bin/bash";
        }
    }

    private static string? FindInPath(string executable)
    {
        var pathEnv = Environment.GetEnvironmentVariable("PATH");
        if (pathEnv == null) return null;

        var separator = OperatingSystem.IsWindows() ? ';' : ':';
        foreach (var path in pathEnv.Split(separator))
        {
            var fullPath = Path.Combine(path, executable);
            if (File.Exists(fullPath)) return fullPath;
        }
        return null;
    }

    private static Dictionary<string, string> GetEnvironment()
    {
        var env = new Dictionary<string, string>();

        // Copy current environment
        foreach (System.Collections.DictionaryEntry entry in Environment.GetEnvironmentVariables())
        {
            if (entry.Key is string key && entry.Value is string value)
            {
                env[key] = value;
            }
        }

        // Set TERM for better terminal compatibility
        if (!env.ContainsKey("TERM"))
        {
            env["TERM"] = "xterm-256color";
        }

        return env;
    }
}
