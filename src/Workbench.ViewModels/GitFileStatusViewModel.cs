using CommunityToolkit.Mvvm.ComponentModel;
using Workbench.Core.Enums;
using Workbench.Core.Models;

namespace Workbench.ViewModels;

public partial class GitFileStatusViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private string _relativePath = string.Empty;

    [ObservableProperty]
    private GitFileStatusKind _status;

    [ObservableProperty]
    private bool _isStaged;

    public string StatusLabel => Status switch
    {
        GitFileStatusKind.Modified => "M",
        GitFileStatusKind.Added => "A",
        GitFileStatusKind.Deleted => "D",
        GitFileStatusKind.Untracked => "U",
        GitFileStatusKind.Renamed => "R",
        GitFileStatusKind.Copied => "C",
        _ => "?"
    };

    public GitFileStatusViewModel(GitFileStatus model)
    {
        FilePath = model.FilePath;
        RelativePath = model.RelativePath;
        Status = model.Status;
        IsStaged = model.IsStaged;
    }
}
