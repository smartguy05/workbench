using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;

namespace Workbench.ViewModels;

public partial class SearchPanelViewModel : ViewModelBase, IDisposable
{
    private readonly ISearchService _searchService;
    private CancellationTokenSource? _cts;
    private Timer? _debounceTimer;
    private readonly int _debounceMs;

    internal const int DefaultDebounceMs = 300;

    [ObservableProperty]
    private string _query = string.Empty;

    [ObservableProperty]
    private bool _isRegex;

    [ObservableProperty]
    private bool _isCaseSensitive;

    [ObservableProperty]
    private string _fileGlob = string.Empty;

    [ObservableProperty]
    private bool _isSearching;

    [ObservableProperty]
    private int _totalMatchCount;

    [ObservableProperty]
    private string _rootPath = string.Empty;

    public ObservableCollection<SearchResultGroupViewModel> ResultGroups { get; } = new();

    public event EventHandler<SearchResult>? NavigateToResult;

    public SearchPanelViewModel(ISearchService searchService)
        : this(searchService, DefaultDebounceMs)
    {
    }

    internal SearchPanelViewModel(ISearchService searchService, int debounceMs)
    {
        _searchService = searchService;
        _debounceMs = debounceMs;
    }

    partial void OnQueryChanged(string value)
    {
        ScheduleSearch();
    }

    partial void OnIsRegexChanged(bool value)
    {
        if (!string.IsNullOrWhiteSpace(Query))
            ScheduleSearch();
    }

    partial void OnIsCaseSensitiveChanged(bool value)
    {
        if (!string.IsNullOrWhiteSpace(Query))
            ScheduleSearch();
    }

    partial void OnFileGlobChanged(string value)
    {
        if (!string.IsNullOrWhiteSpace(Query))
            ScheduleSearch();
    }

    private void ScheduleSearch()
    {
        _debounceTimer?.Dispose();
        _debounceTimer = new Timer(
            _ => _ = ExecuteSearchAsync(),
            null,
            _debounceMs,
            Timeout.Infinite);
    }

    [RelayCommand]
    public async Task ExecuteSearchAsync()
    {
        if (string.IsNullOrWhiteSpace(Query) || string.IsNullOrEmpty(RootPath)) return;

        CancelSearch();
        _cts = new CancellationTokenSource();

        ResultGroups.Clear();
        TotalMatchCount = 0;
        IsSearching = true;

        try
        {
            var progress = new Progress<SearchResultGroup>(group =>
            {
                ResultGroups.Add(new SearchResultGroupViewModel(group));
                TotalMatchCount += group.Results.Count;
            });

            var glob = string.IsNullOrWhiteSpace(FileGlob) ? null : FileGlob;
            var excludes = new[] { ".git", "node_modules", "bin", "obj" };

            await _searchService.SearchAsync(RootPath, Query, IsRegex, IsCaseSensitive,
                glob, excludes, progress, _cts.Token);
        }
        catch (OperationCanceledException)
        {
            // Expected when cancelled
        }
        finally
        {
            IsSearching = false;
        }
    }

    [RelayCommand]
    public void CancelSearch()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
        IsSearching = false;
    }

    public void SelectResult(SearchResult result)
    {
        NavigateToResult?.Invoke(this, result);
    }

    public void Dispose()
    {
        _debounceTimer?.Dispose();
        _debounceTimer = null;
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }
}
