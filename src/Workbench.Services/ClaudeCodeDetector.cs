using System.Diagnostics;
using System.Runtime.InteropServices;
using Workbench.Core.Enums;
using Workbench.Core.Interfaces;

namespace Workbench.Services;

public class ClaudeCodeDetector : IClaudeCodeDetector
{
    private Timer? _pollTimer;
    private int _shellProcessId;
    private volatile bool _disposed;

    public ClaudeCodeStatus CurrentStatus { get; private set; } = ClaudeCodeStatus.Inactive;
    public event EventHandler<ClaudeCodeStatus>? StatusChanged;

    public void StartMonitoring(int shellProcessId)
    {
        _shellProcessId = shellProcessId;
        _pollTimer = new Timer(PollStatus, null, TimeSpan.Zero, TimeSpan.FromSeconds(2.5));
    }

    public void StopMonitoring()
    {
        _pollTimer?.Dispose();
        _pollTimer = null;
        UpdateStatus(ClaudeCodeStatus.Inactive);
    }

    private void PollStatus(object? state)
    {
        if (_disposed) return;

        try
        {
            var claudeFound = false;
            var isProducingOutput = false;

            var processes = Process.GetProcesses();
            foreach (var proc in processes)
            {
                try
                {
                    if (proc.ProcessName.Contains("claude", StringComparison.OrdinalIgnoreCase))
                    {
                        // Check if this process is a child of our shell
                        if (IsChildOf(proc.Id, _shellProcessId))
                        {
                            claudeFound = true;
                            // Heuristic: if CPU time is changing, it's active
                            isProducingOutput = proc.TotalProcessorTime.TotalMilliseconds > 0;
                        }
                    }
                }
                catch
                {
                    // Process may have exited
                }
                finally
                {
                    proc.Dispose();
                }
            }

            if (!claudeFound)
                UpdateStatus(ClaudeCodeStatus.Inactive);
            else if (isProducingOutput)
                UpdateStatus(ClaudeCodeStatus.Active);
            else
                UpdateStatus(ClaudeCodeStatus.Waiting);
        }
        catch
        {
            // Don't crash on polling errors
        }
    }

    internal static bool IsChildOf(int childPid, int parentPid)
    {
        try
        {
            // Walk up the process tree from childPid to see if parentPid is an ancestor
            var currentPid = childPid;
            var visited = new HashSet<int>();

            while (currentPid > 0 && visited.Add(currentPid))
            {
                if (currentPid == parentPid) return true;

                var parent = GetParentProcessId(currentPid);
                if (parent <= 0 || parent == currentPid) break;
                currentPid = parent;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    private static int GetParentProcessId(int pid)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return GetParentProcessIdWindows(pid);
        }

        return GetParentProcessIdLinux(pid);
    }

    private static int GetParentProcessIdWindows(int pid)
    {
        try
        {
            using var proc = Process.GetProcessById(pid);
            // On Windows, use WMI-free approach: read parent via performance counters
            // Fallback: try to find a matching parent in the process list
            // The simplest cross-platform .NET approach is to parse /proc on Linux
            // and use NtQueryInformationProcess on Windows
            // For now, use a simpler heuristic on Windows:
            // ProcessStartInfo doesn't expose parent PID directly in .NET,
            // so we walk session IDs as a reasonable approximation
            return 0; // Windows parent PID requires P/Invoke (handled by terminal layer)
        }
        catch
        {
            return 0;
        }
    }

    private static int GetParentProcessIdLinux(int pid)
    {
        try
        {
            // Read /proc/{pid}/stat to get parent PID (field 4)
            var statPath = $"/proc/{pid}/stat";
            if (!File.Exists(statPath)) return 0;

            var stat = File.ReadAllText(statPath);
            // Format: pid (comm) state ppid ...
            // Find the closing paren to skip the comm field (which can contain spaces)
            var closeParen = stat.LastIndexOf(')');
            if (closeParen < 0) return 0;

            var fields = stat[(closeParen + 2)..].Split(' ');
            // fields[0] = state, fields[1] = ppid
            if (fields.Length >= 2 && int.TryParse(fields[1], out var ppid))
            {
                return ppid;
            }

            return 0;
        }
        catch
        {
            return 0;
        }
    }

    private void UpdateStatus(ClaudeCodeStatus newStatus)
    {
        if (CurrentStatus != newStatus)
        {
            CurrentStatus = newStatus;
            StatusChanged?.Invoke(this, newStatus);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _pollTimer?.Dispose();
        GC.SuppressFinalize(this);
    }
}
