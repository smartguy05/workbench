using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Workbench.Core.Models;
using System.Windows.Input;

namespace Workbench.ViewModels;

public partial class EditorTabViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private string _fileName = string.Empty;

    [ObservableProperty]
    private string _content = string.Empty;

    [ObservableProperty]
    private bool _isDirty;

    [ObservableProperty]
    private bool _isLargeFile;

    [ObservableProperty]
    private string _detectedLanguage = "Plain Text";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCodeFile))]
    private bool _isImage;

    [ObservableProperty]
    private int _imageStretchMode; // 0=Fit, 1=Actual, 2=Fill

    [RelayCommand]
    private void SetStretch(string mode)
    {
        if (int.TryParse(mode, out var modeInt))
        {
            ImageStretchMode = modeInt;
        }
    }

    [ObservableProperty]
    private bool _isActive;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCodeFile))]
    private bool _isMarkdown;

    /// <summary>
    /// True when the file is a code file (not an image or markdown).
    /// </summary>
    public bool IsCodeFile => !IsImage && !IsMarkdown;

    [ObservableProperty]
    private int _markdownViewMode; // 0=Source, 1=Preview, 2=Split

    [RelayCommand]
    private void SetMarkdownViewMode(string mode)
    {
        if (int.TryParse(mode, out var modeInt))
        {
            MarkdownViewMode = modeInt;
        }
    }

    private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".ico", ".webp", ".svg"
    };

    private static readonly HashSet<string> MarkdownExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".md", ".markdown"
    };

    [ObservableProperty]
    private int _cursorLine = 1;

    [ObservableProperty]
    private int _cursorColumn = 1;

    [ObservableProperty]
    private int _diagnosticCount;

    [ObservableProperty]
    private bool _hasDiagnostics;

    public ObservableCollection<DiagnosticEntry> Diagnostics { get; } = new();

    private string _savedContent = string.Empty;

    public EditorTabViewModel(string filePath, string content)
    {
        FilePath = filePath;
        FileName = Path.GetFileName(filePath);
        Content = content;
        _savedContent = content;

        var extension = Path.GetExtension(filePath);
        IsImage = ImageExtensions.Contains(extension);
        IsMarkdown = MarkdownExtensions.Contains(extension);
        DetectedLanguage = IsImage ? "Image" : LanguageDetector.DetectLanguage(filePath);
    }

    public void UpdateContent(string newContent)
    {
        Content = newContent;
        IsDirty = Content != _savedContent;
    }

    public void MarkSaved()
    {
        _savedContent = Content;
        IsDirty = false;
    }

    public void ReloadContent(string newContent)
    {
        Content = newContent;
        _savedContent = newContent;
        IsDirty = false;
    }

    public void UpdateDiagnostics(IReadOnlyList<DiagnosticEntry> entries)
    {
        Diagnostics.Clear();
        foreach (var entry in entries)
        {
            Diagnostics.Add(entry);
        }
        DiagnosticCount = Diagnostics.Count;
        HasDiagnostics = Diagnostics.Count > 0;
    }
}
