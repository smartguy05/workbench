# Terminal Integration

The `Workbench.Terminal` project provides cross-platform pseudo-terminal (PTY) support for embedded terminal emulation.

## Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    Workbench.App                             │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────────────┐  │
│  │TerminalView │  │VtParser     │  │TerminalBuffer       │  │
│  │ (XAML)      │→ │ (ANSI)      │→ │ (Grid Model)        │  │
│  └─────────────┘  └─────────────┘  └─────────────────────┘  │
└──────────────────────────┬──────────────────────────────────┘
                           │ OutputReceived event
┌──────────────────────────┴──────────────────────────────────┐
│                   Workbench.Terminal                         │
│  ┌─────────────────────────────────────────────────────────┐ │
│  │                  ITerminalService                        │ │
│  │  - Start(workingDir, shell, rows, cols)                 │ │
│  │  - Write(byte[])                                        │ │
│  │  - Resize(rows, cols)                                   │ │
│  │  - Kill()                                               │ │
│  │  - event OutputReceived<byte[]>                         │ │
│  │  - event ProcessExited<int>                             │ │
│  └─────────────────────────────────────────────────────────┘ │
│                           │                                  │
│           ┌───────────────┴───────────────┐                  │
│           ▼                               ▼                  │
│  ┌─────────────────┐           ┌─────────────────┐          │
│  │ Windows         │           │ Linux           │          │
│  │ ConPTY          │           │ forkpty         │          │
│  │ (kernel32.dll)  │           │ (libc)          │          │
│  └─────────────────┘           └─────────────────┘          │
└─────────────────────────────────────────────────────────────┘
```

## Platform Implementations

### Windows: ConPTY

**File:** `src/Workbench.Terminal/WindowsTerminalService.cs`
**Interop:** `src/Workbench.Terminal/Interop/WindowsConPty.cs`

Uses Windows Pseudo Console API (requires Windows 10 1809+):

```csharp
// P/Invoke functions from kernel32.dll
CreatePseudoConsole()     // Create virtual console
ResizePseudoConsole()     // Handle window resize
ClosePseudoConsole()      // Cleanup
CreateProcessW()          // Launch shell with STARTUPINFOEX
```

**Critical Requirements:**
1. Must use `CreateProcessW` with `EXTENDED_STARTUPINFO_PRESENT`
2. Must attach `PROC_THREAD_ATTRIBUTE_PSEUDOCONSOLE` to startup info
3. Keep ALL pipe handles alive (ConPTY may not duplicate)
4. Keep native process handle alive
5. For WinExe apps: Call `AllocConsole()` + `ShowWindow(SW_HIDE)` before `CreatePseudoConsole`

### Linux: forkpty

**File:** `src/Workbench.Terminal/LinuxTerminalService.cs`
**Interop:** `src/Workbench.Terminal/Interop/LinuxPty.cs`

Uses POSIX forkpty:

```csharp
// P/Invoke functions from libc
forkpty()    // Create PTY master/slave pair
execvp()     // Execute shell in child
read/write() // I/O operations
ioctl()      // Window sizing (TIOCSWINSZ)
waitpid()    // Process monitoring
kill()       // Signal handling
```

### Cross-Platform: PtyTerminalService

**File:** `src/Workbench.Terminal/PtyTerminalService.cs`
**Dependency:** Pty.Net NuGet package

Recommended implementation using Microsoft's PTY wrapper:

```csharp
public class PtyTerminalService : ITerminalService
{
    private IPtyConnection? _pty;

    public void Start(string workingDirectory, string shellPath, int rows, int cols)
    {
        var options = new PtyOptions
        {
            Name = "Workbench Terminal",
            Rows = rows,
            Cols = cols,
            Cwd = workingDirectory,
            App = shellPath,
            Environment = new Dictionary<string, string>
            {
                ["TERM"] = "xterm-256color"
            }
        };
        _pty = await PtyProvider.SpawnAsync(options, _cts.Token);
        StartReadLoop();
    }
}
```

## Shell Detection

**File:** `src/Workbench.Terminal/ShellDetector.cs`

```csharp
public string GetDefaultShell()
{
    if (PlatformHelper.IsWindows)
        return Environment.GetEnvironmentVariable("COMSPEC") ?? "cmd.exe";
    else
        return Environment.GetEnvironmentVariable("SHELL") ?? "/bin/bash";
}
```

**Shell Allowlists (Security):**

Windows:
- cmd.exe, powershell.exe, pwsh.exe, bash.exe, wsl.exe, git-bash.exe, nu.exe

Linux:
- bash, zsh, fish, sh, dash, ksh, tcsh, csh, nu, pwsh

## Terminal Buffer (App Layer)

**File:** `src/Workbench.App/Terminal/TerminalBuffer.cs`

Grid-based terminal model:

```csharp
public class TerminalBuffer
{
    public int Rows { get; private set; }
    public int Cols { get; private set; }
    public int CursorRow { get; set; }
    public int CursorCol { get; set; }

    private TerminalCell[,] _cells;

    // Event batched at ~60fps
    public event EventHandler? BufferChanged;
}
```

**Features:**
- SGR attribute tracking (foreground/background RGB, bold, italic, underline)
- Scrollback buffer (max 10,000 lines)
- Alternate screen buffer (for TUI apps like vim)
- Cursor state save/restore (DECSC/DECRC)
- 16ms batching timer (60fps)

## VT Parser (App Layer)

**File:** `src/Workbench.App/Terminal/VtParser.cs`

ANSI escape sequence parser supporting:
- Cursor movement (CUU, CUD, CUF, CUB, CUP)
- SGR (colors, attributes)
- Screen clearing (ED, EL)
- Scrolling regions
- OSC sequences (window title)

## Claude Code Detection

**File:** `src/Workbench.Services/ClaudeCodeDetector.cs`

Monitors for Claude Code CLI process:

```csharp
public class ClaudeCodeDetector : IClaudeCodeDetector
{
    // Polls every 2.5 seconds
    // Status: Inactive -> Active (found) -> Waiting (idle)

    public ClaudeCodeStatus Status { get; }
    public event EventHandler<ClaudeCodeStatus>? StatusChanged;
}
```

## Deferred Start Pattern

Prevents output loss before view subscribes:

```csharp
// 1. Create session with deferred start
session.DeferStart(workingDir, shell);

// 2. View subscribes to OutputReceived
session.OutputReceived += OnOutput;

// 3. View triggers actual start after layout
session.StartIfPending(rows, cols);
```

## Related Documentation

- [Architecture Overview](./overview.md)
- [Terminal Feature Guide](../features/terminal.md)
- [Common Gotchas](../development/gotchas.md)
