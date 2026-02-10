using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Workbench.Core.Models;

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
        DetectedLanguage = LanguageDetector.DetectLanguage(filePath);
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
