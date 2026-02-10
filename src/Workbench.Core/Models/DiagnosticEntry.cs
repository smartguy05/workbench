using Workbench.Core.Enums;

namespace Workbench.Core.Models;

public class DiagnosticEntry
{
    public string FilePath { get; set; } = string.Empty;
    public int Line { get; set; }
    public int Column { get; set; }
    public string Message { get; set; } = string.Empty;
    public DiagnosticSeverity Severity { get; set; }
    public string Source { get; set; } = string.Empty;
}
