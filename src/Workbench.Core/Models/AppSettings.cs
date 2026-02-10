using System.Text.Json.Serialization;

namespace Workbench.Core.Models;

public class AppSettings
{
    // Window
    public double WindowWidth { get; set; } = 1280;
    public double WindowHeight { get; set; } = 800;
    public double WindowX { get; set; } = double.NaN;
    public double WindowY { get; set; } = double.NaN;

    // Panel sizes
    public double FileExplorerWidth { get; set; } = 260;
    public double TerminalPanelHeight { get; set; } = 300;
    public double GitPanelWidth { get; set; } = 300;

    // Panel visibility
    public bool IsFileExplorerVisible { get; set; } = true;
    public bool IsTerminalPanelVisible { get; set; } = true;
    public bool IsGitPanelVisible { get; set; }

    // Projects
    public List<string> OpenProjectPaths { get; set; } = new();
    public int ActiveProjectIndex { get; set; }

    // Theme
    public string Theme { get; set; } = "Dark";

    // File explorer
    public List<string> HiddenDirectoryPatterns { get; set; } = new()
    {
        ".git", "node_modules", "bin", "obj", ".vs",
        "__pycache__", ".idea", ".vscode"
    };

    // Editor
    public int FontSize { get; set; } = 14;

    // Shell
    public string? PreferredShell { get; set; }
}
