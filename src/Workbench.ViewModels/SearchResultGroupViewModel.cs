using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Workbench.Core.Models;

namespace Workbench.ViewModels;

public partial class SearchResultGroupViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private string _relativePath = string.Empty;

    public ObservableCollection<SearchResult> Results { get; } = new();

    public SearchResultGroupViewModel(SearchResultGroup model)
    {
        FilePath = model.FilePath;
        RelativePath = model.RelativePath;
        foreach (var result in model.Results)
        {
            Results.Add(result);
        }
    }
}
