using Workbench.Core.Enums;

namespace Workbench.Core.Models;

public class GitFileStatus
{
    public string FilePath { get; set; } = string.Empty;
    public string RelativePath { get; set; } = string.Empty;
    public GitFileStatusKind Status { get; set; }
    public bool IsStaged { get; set; }
}
