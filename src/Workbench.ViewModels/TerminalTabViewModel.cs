using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Workbench.ViewModels;

public partial class TerminalTabViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _title = "Terminal";

    [ObservableProperty]
    private TerminalSplitViewModel _rootSplit;

    private readonly TerminalSessionViewModel _initialSession;

    public TerminalTabViewModel(TerminalSessionViewModel initialSession)
    {
        _initialSession = initialSession;
        RootSplit = TerminalSplitViewModel.CreateLeaf(initialSession);
        Title = initialSession.Title;

        initialSession.PropertyChanged += OnSessionPropertyChanged;
    }

    private void OnSessionPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TerminalSessionViewModel.Title))
        {
            Title = _initialSession.Title;
        }
    }
}
