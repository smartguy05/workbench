namespace Workbench.Core.Models;

public class EditorTab
{
    public string FilePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsDirty { get; set; }
    public string DetectedLanguage { get; set; } = "Plain Text";
}
