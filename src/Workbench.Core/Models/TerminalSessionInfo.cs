using Workbench.Core.Enums;

namespace Workbench.Core.Models;

public class TerminalSessionInfo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "Terminal";
    public string WorkingDirectory { get; set; } = string.Empty;
    public int? ProcessId { get; set; }
    public ClaudeCodeStatus ClaudeStatus { get; set; } = ClaudeCodeStatus.Inactive;
}
