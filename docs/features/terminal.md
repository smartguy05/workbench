# Terminal Features

The integrated terminal provides native pseudo-terminal (PTY) support with multiple tabs, splits, and Claude Code detection.

## Terminal Basics

### Platform Support

| Platform | Technology | Requirements |
|----------|------------|--------------|
| Windows | ConPTY | Windows 10 1809+ |
| Linux | forkpty | Standard libc |

### Shell Detection

The terminal automatically detects and uses your default shell:

- **Windows:** `COMSPEC` environment variable (fallback: cmd.exe)
- **Linux:** `SHELL` environment variable (fallback: /bin/bash)

### Preferred Shell Override

You can set a preferred shell in settings (persisted across sessions).

**Allowed Shells (Security):**

Windows:
- cmd.exe, powershell.exe, pwsh.exe, bash.exe, wsl.exe, git-bash.exe, nu.exe

Linux:
- bash, zsh, fish, sh, dash, ksh, tcsh, csh, nu, pwsh

## Multiple Terminals

### Tabs

- Click `+` to create new terminal tab
- Click tab to activate
- Click `×` to close tab
- Tab shows terminal title (from shell OSC codes)

### Splits

Terminals can be split horizontally or vertically:

```
┌─────────────┬─────────────┐
│ Terminal 1  │ Terminal 2  │
│             │             │
├─────────────┼─────────────┤
│ Terminal 3  │ Terminal 4  │
│             │             │
└─────────────┴─────────────┘
```

**Split Operations:**
- Split horizontal: Divides current terminal top/bottom
- Split vertical: Divides current terminal left/right
- Close: Removes terminal, promotes sibling
- Resize: Drag splitter to adjust sizes

## Terminal Features

### VT100/ANSI Support

Full escape sequence support:

| Feature | Support |
|---------|---------|
| 256 colors | Yes |
| RGB colors | Yes |
| Cursor movement | Yes |
| Screen clearing | Yes |
| Scrolling | Yes |
| Alternate buffer | Yes (vim, less, etc.) |
| Bold, italic, underline | Yes |

### Copy & Paste

| Action | Shortcut |
|--------|----------|
| Copy | `Ctrl+C` (with selection) |
| Paste | `Ctrl+V` |

**Paste Security:**
- Bracketed paste mode enabled
- Prevents command injection from clipboard

### Resize

Terminal automatically resizes when:
- Window resizes
- Panel resizes
- Splitter moves

## Claude Code Detection

The terminal monitors for Claude Code CLI processes.

### Status Indicators

| Status | Color | Meaning |
|--------|-------|---------|
| **Inactive** | None | Claude not running |
| **Active** | Blue (#007ACC) | Claude actively processing |
| **Waiting** | Amber (#CCA700) | Claude waiting for input |

### Visual Indicators

- Border color around active terminal
- Status bar shows Claude status
- Tab badge (when Claude detected)

### Detection Method

- Polls process tree every 2.5 seconds
- Looks for "claude" in child process names
- Monitors CPU activity for active/waiting distinction

## Performance

### Buffer Batching

Terminal output is batched at 60fps (16ms intervals) to prevent UI overload during high-output commands.

### Scrollback

- Maximum 10,000 lines scrollback
- Efficient memory usage
- Instant scroll to bottom

## Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `` Ctrl+` `` | Toggle terminal panel |
| `Ctrl+C` | Copy (with selection) or SIGINT |
| `Ctrl+V` | Paste from clipboard |

## Implementation Details

### Deferred Start Pattern

Ensures no output is lost before view subscribes:

```csharp
// 1. Create session with deferred start
session.DeferStart(workingDir, shell);

// 2. View subscribes to OutputReceived
session.OutputReceived += OnOutput;

// 3. View triggers actual start
session.StartIfPending(rows, cols);
```

### Resize Guard

Prevents issues with zero-size terminals:
- Skips resize if either dimension < 2 cells
- Prevents content loss and cmd.exe redraw issues

## Related Documentation

- [Architecture: Terminal](../architecture/terminal.md)
- [Architecture: ViewModels](../architecture/viewmodels.md)
- [Common Gotchas](../development/gotchas.md)
