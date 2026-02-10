using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Workbench.Core.Models;

namespace Workbench.ViewModels;

public partial class DiffHunkViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _header = string.Empty;

    public ObservableCollection<DiffLine> Lines { get; } = new();

    public DiffHunkViewModel(DiffHunk hunk)
    {
        Header = hunk.Header;
        foreach (var line in hunk.Lines)
        {
            Lines.Add(line);
        }
    }
}
