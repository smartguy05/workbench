using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Workbench.ViewModels;

public partial class TerminalPanelViewModel : ViewModelBase
{
    [ObservableProperty]
    private TerminalTabViewModel? _activeTab;

    public ObservableCollection<TerminalTabViewModel> Tabs { get; } = new();

    public event Func<TerminalSessionViewModel>? CreateSessionRequested;

    [RelayCommand]
    public void CreateTab()
    {
        var session = CreateSessionRequested?.Invoke();
        if (session == null) return;

        var tab = new TerminalTabViewModel(session);
        Tabs.Add(tab);
        ActiveTab = tab;
    }

    [RelayCommand]
    public void CloseTab(TerminalTabViewModel tab)
    {
        var index = Tabs.IndexOf(tab);

        // Dispose all sessions in this tab
        foreach (var terminal in tab.RootSplit.GetAllTerminals())
        {
            terminal.Dispose();
        }

        Tabs.Remove(tab);

        if (ActiveTab == tab)
        {
            ActiveTab = Tabs.Count > 0
                ? Tabs[Math.Min(index, Tabs.Count - 1)]
                : null;
        }
    }
}
