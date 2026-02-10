using NSubstitute;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;
using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class SearchPanelViewModelTests
{
    private readonly ISearchService _searchService;
    private readonly SearchPanelViewModel _vm;

    public SearchPanelViewModelTests()
    {
        _searchService = Substitute.For<ISearchService>();
        _vm = new SearchPanelViewModel(_searchService);
    }

    [Fact]
    public async Task ExecuteSearchAsync_WithEmptyQuery_DoesNothing()
    {
        _vm.Query = "";
        _vm.RootPath = "/root";

        await _vm.ExecuteSearchAsync();

        await _searchService.DidNotReceive().SearchAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(),
            Arg.Any<bool>(), Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteSearchAsync_CallsSearchService()
    {
        _searchService.SearchAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(),
            Arg.Any<bool>(), Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>())
            .Returns(new List<SearchResultGroup>());

        _vm.Query = "test";
        _vm.RootPath = "/root";

        await _vm.ExecuteSearchAsync();

        await _searchService.Received(1).SearchAsync(
            "/root", "test", false, false,
            Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteSearchAsync_SetsIsSearching()
    {
        var tcs = new TaskCompletionSource<IReadOnlyList<SearchResultGroup>>();
        _searchService.SearchAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(),
            Arg.Any<bool>(), Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>())
            .Returns(tcs.Task);

        _vm.Query = "test";
        _vm.RootPath = "/root";

        var task = _vm.ExecuteSearchAsync();

        Assert.True(_vm.IsSearching);

        tcs.SetResult(new List<SearchResultGroup>());
        await task;

        Assert.False(_vm.IsSearching);
    }

    [Fact]
    public void CancelSearch_SetsIsSearchingFalse()
    {
        _vm.CancelSearch();

        Assert.False(_vm.IsSearching);
    }

    [Fact]
    public void SelectResult_RaisesNavigateEvent()
    {
        SearchResult? navigated = null;
        _vm.NavigateToResult += (_, r) => navigated = r;

        var result = new SearchResult { FilePath = "/path/file.cs", LineNumber = 10 };
        _vm.SelectResult(result);

        Assert.NotNull(navigated);
        Assert.Equal("/path/file.cs", navigated.FilePath);
    }

    [Fact]
    public void Defaults_AreCorrect()
    {
        Assert.Equal(string.Empty, _vm.Query);
        Assert.False(_vm.IsRegex);
        Assert.False(_vm.IsCaseSensitive);
        Assert.Equal(string.Empty, _vm.FileGlob);
        Assert.False(_vm.IsSearching);
        Assert.Equal(0, _vm.TotalMatchCount);
    }

    [Fact]
    public async Task ExecuteSearchAsync_WithRegex_PassesRegexToService()
    {
        _searchService.SearchAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(),
            Arg.Any<bool>(), Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>())
            .Returns(new List<SearchResultGroup>());

        _vm.Query = "pattern";
        _vm.RootPath = "/root";
        _vm.IsRegex = true;

        await _vm.ExecuteSearchAsync();

        await _searchService.Received(1).SearchAsync(
            "/root", "pattern", true, false,
            Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteSearchAsync_WithCaseSensitive_PassesCaseSensitiveToService()
    {
        _searchService.SearchAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(),
            Arg.Any<bool>(), Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>())
            .Returns(new List<SearchResultGroup>());

        _vm.Query = "pattern";
        _vm.RootPath = "/root";
        _vm.IsCaseSensitive = true;

        await _vm.ExecuteSearchAsync();

        await _searchService.Received(1).SearchAsync(
            "/root", "pattern", false, true,
            Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteSearchAsync_WithFileGlob_PassesGlobToService()
    {
        _searchService.SearchAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(),
            Arg.Any<bool>(), Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>())
            .Returns(new List<SearchResultGroup>());

        _vm.Query = "pattern";
        _vm.RootPath = "/root";
        _vm.FileGlob = "*.cs";

        await _vm.ExecuteSearchAsync();

        await _searchService.Received(1).SearchAsync(
            "/root", "pattern", false, false,
            "*.cs", Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>());
    }

    // --- Live Debounced Search Tests ---

    private SearchPanelViewModel CreateDebouncedVm(int debounceMs = 50)
    {
        var vm = new SearchPanelViewModel(_searchService, debounceMs);
        vm.RootPath = "/root";
        return vm;
    }

    private void SetupSearchReturns()
    {
        _searchService.SearchAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(),
            Arg.Any<bool>(), Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>())
            .Returns(new List<SearchResultGroup>());
    }

    [Fact]
    public async Task QueryChanged_TriggersSearchAfterDebounce()
    {
        SetupSearchReturns();
        using var vm = CreateDebouncedVm();

        vm.Query = "hello";

        // Search should not have been called yet (within debounce period)
        await _searchService.DidNotReceive().SearchAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(),
            Arg.Any<bool>(), Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>());

        // Wait for debounce to fire
        await Task.Delay(150);

        await _searchService.Received(1).SearchAsync(
            "/root", "hello", Arg.Any<bool>(), Arg.Any<bool>(),
            Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RapidQueryChanges_CoalesceIntoSingleSearch()
    {
        SetupSearchReturns();
        using var vm = CreateDebouncedVm();

        vm.Query = "a";
        await Task.Delay(10);
        vm.Query = "ab";
        await Task.Delay(10);
        vm.Query = "abc";

        // Wait for debounce to fire
        await Task.Delay(150);

        // Should have only searched once, with the final query
        await _searchService.Received(1).SearchAsync(
            "/root", "abc", Arg.Any<bool>(), Arg.Any<bool>(),
            Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task QueryChangedToEmpty_DoesNotTriggerSearch()
    {
        SetupSearchReturns();
        using var vm = CreateDebouncedVm();

        vm.Query = "   ";

        await Task.Delay(150);

        await _searchService.DidNotReceive().SearchAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(),
            Arg.Any<bool>(), Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task IsRegexChanged_TriggersReSearchWhenQueryNonEmpty()
    {
        SetupSearchReturns();
        using var vm = CreateDebouncedVm();

        vm.Query = "pattern";
        await Task.Delay(150);
        _searchService.ClearReceivedCalls();

        vm.IsRegex = true;
        await Task.Delay(150);

        await _searchService.Received(1).SearchAsync(
            "/root", "pattern", true, Arg.Any<bool>(),
            Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task IsCaseSensitiveChanged_TriggersReSearchWhenQueryNonEmpty()
    {
        SetupSearchReturns();
        using var vm = CreateDebouncedVm();

        vm.Query = "pattern";
        await Task.Delay(150);
        _searchService.ClearReceivedCalls();

        vm.IsCaseSensitive = true;
        await Task.Delay(150);

        await _searchService.Received(1).SearchAsync(
            "/root", "pattern", Arg.Any<bool>(), true,
            Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task FileGlobChanged_TriggersReSearchWhenQueryNonEmpty()
    {
        SetupSearchReturns();
        using var vm = CreateDebouncedVm();

        vm.Query = "pattern";
        await Task.Delay(150);
        _searchService.ClearReceivedCalls();

        vm.FileGlob = "*.cs";
        await Task.Delay(150);

        await _searchService.Received(1).SearchAsync(
            "/root", "pattern", Arg.Any<bool>(), Arg.Any<bool>(),
            "*.cs", Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task OptionChanged_WithEmptyQuery_DoesNotTriggerSearch()
    {
        SetupSearchReturns();
        using var vm = CreateDebouncedVm();

        vm.IsRegex = true;
        await Task.Delay(150);

        await _searchService.DidNotReceive().SearchAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(),
            Arg.Any<bool>(), Arg.Any<string?>(), Arg.Any<IEnumerable<string>?>(),
            Arg.Any<IProgress<SearchResultGroup>?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public void Dispose_CleansUpDebounceTimer()
    {
        var vm = CreateDebouncedVm();

        // Should not throw
        vm.Dispose();
        vm.Dispose(); // Double dispose should be safe
    }
}
