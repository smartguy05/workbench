using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Workbench.Core.Models;

namespace Workbench.ViewModels;

public partial class DiffViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private string _oldContent = string.Empty;

    [ObservableProperty]
    private string _newContent = string.Empty;

    public ObservableCollection<DiffHunkViewModel> Hunks { get; } = new();

    public DiffViewModel(GitDiffResult diffResult)
    {
        FilePath = diffResult.FilePath;
        OldContent = diffResult.OldContent;
        NewContent = diffResult.NewContent;

        foreach (var hunk in diffResult.Hunks)
        {
            Hunks.Add(new DiffHunkViewModel(hunk));
        }
    }
}
