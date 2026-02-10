using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Workbench.Core.Interfaces;

namespace Workbench.ViewModels;

public partial class EditorViewModel : ViewModelBase
{
    private readonly IFileSystemService _fileSystemService;
    private readonly IDiagnosticsAggregator _diagnosticsAggregator;

    [ObservableProperty]
    private EditorTabViewModel? _activeTab;

    partial void OnActiveTabChanged(EditorTabViewModel? oldValue, EditorTabViewModel? newValue)
    {
        if (oldValue != null)
            oldValue.IsActive = false;
        if (newValue != null)
            newValue.IsActive = true;
    }

    public ObservableCollection<EditorTabViewModel> Tabs { get; } = new();

    public event EventHandler<EditorTabViewModel>? TabActivated;

    public EditorViewModel(IFileSystemService fileSystemService, IDiagnosticsAggregator diagnosticsAggregator)
    {
        _fileSystemService = fileSystemService;
        _diagnosticsAggregator = diagnosticsAggregator;
    }

    private const long LargeFileSizeThreshold = 1_048_576; // 1MB

    public async Task OpenFileAsync(string filePath)
    {
        var existing = Tabs.FirstOrDefault(t =>
            string.Equals(t.FilePath, filePath, StringComparison.OrdinalIgnoreCase));

        if (existing != null)
        {
            ActiveTab = existing;
            TabActivated?.Invoke(this, existing);
            return;
        }

        try
        {
            var fileSize = await _fileSystemService.GetFileSizeAsync(filePath);
            var content = await _fileSystemService.ReadFileAsync(filePath);
            var tab = new EditorTabViewModel(filePath, content);

            if (fileSize > LargeFileSizeThreshold)
            {
                tab.IsLargeFile = true;
            }

            Tabs.Add(tab);
            ActiveTab = tab;
            TabActivated?.Invoke(this, tab);

            await RunDiagnosticsAsync(tab);
        }
        catch (IOException)
        {
            // File is inaccessible (e.g., Windows reserved names like NUL, CON, PRN)
        }
        catch (UnauthorizedAccessException)
        {
            // Permission denied
        }
    }

    [RelayCommand]
    public void CloseTab(EditorTabViewModel tab)
    {
        var index = Tabs.IndexOf(tab);
        Tabs.Remove(tab);

        if (ActiveTab == tab)
        {
            ActiveTab = Tabs.Count > 0
                ? Tabs[Math.Min(index, Tabs.Count - 1)]
                : null;
        }
    }

    [RelayCommand]
    public async Task SaveActiveTabAsync()
    {
        if (ActiveTab == null || !ActiveTab.IsDirty) return;

        await _fileSystemService.WriteFileAsync(ActiveTab.FilePath, ActiveTab.Content);
        ActiveTab.MarkSaved();
    }

    public void HandleExternalFileChange(string filePath)
    {
        var tab = Tabs.FirstOrDefault(t =>
            string.Equals(t.FilePath, filePath, StringComparison.OrdinalIgnoreCase));

        if (tab == null) return;

        if (!tab.IsDirty)
        {
            // Auto-reload clean files
            _ = ReloadTabAsync(tab);
        }
        // If dirty, we'd need to prompt - handled at view level
    }

    public async Task ReloadTabAsync(EditorTabViewModel tab)
    {
        try
        {
            var content = await _fileSystemService.ReadFileAsync(tab.FilePath);
            tab.ReloadContent(content);
            await RunDiagnosticsAsync(tab);
        }
        catch
        {
            // File may have been deleted
        }
    }

    public async Task RunDiagnosticsAsync(EditorTabViewModel tab)
    {
        try
        {
            var results = await _diagnosticsAggregator.GetDiagnosticsAsync(tab.FilePath, tab.Content);
            tab.UpdateDiagnostics(results);
        }
        catch
        {
            // Diagnostics are non-critical; don't fail the editor
        }
    }
}
