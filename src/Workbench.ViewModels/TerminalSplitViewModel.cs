using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Workbench.Core.Enums;

namespace Workbench.ViewModels;

public partial class TerminalSplitViewModel : ViewModelBase
{
    [ObservableProperty]
    private bool _isLeaf = true;

    [ObservableProperty]
    private TerminalSessionViewModel? _session;

    [ObservableProperty]
    private TerminalSplitViewModel? _first;

    [ObservableProperty]
    private TerminalSplitViewModel? _second;

    [ObservableProperty]
    private SplitOrientation _orientation;

    [ObservableProperty]
    private double _splitRatio = 0.5;

    public static TerminalSplitViewModel CreateLeaf(TerminalSessionViewModel session)
    {
        return new TerminalSplitViewModel
        {
            IsLeaf = true,
            Session = session
        };
    }

    public void Split(SplitOrientation orientation, TerminalSessionViewModel newSession)
    {
        if (!IsLeaf) return;

        var existingSession = Session;
        Session = null;
        IsLeaf = false;
        Orientation = orientation;
        SplitRatio = 0.5;
        First = CreateLeaf(existingSession!);
        Second = CreateLeaf(newSession);
    }

    public bool TryClose(TerminalSessionViewModel sessionToClose)
    {
        if (IsLeaf)
            return Session == sessionToClose;

        if (First?.IsLeaf == true && First.Session == sessionToClose)
        {
            PromoteSibling(Second!);
            return true;
        }

        if (Second?.IsLeaf == true && Second.Session == sessionToClose)
        {
            PromoteSibling(First!);
            return true;
        }

        if (First?.TryClose(sessionToClose) == true) return true;
        if (Second?.TryClose(sessionToClose) == true) return true;

        return false;
    }

    private void PromoteSibling(TerminalSplitViewModel sibling)
    {
        IsLeaf = sibling.IsLeaf;
        Session = sibling.Session;
        First = sibling.First;
        Second = sibling.Second;
        Orientation = sibling.Orientation;
        SplitRatio = sibling.SplitRatio;
    }

    public IEnumerable<TerminalSessionViewModel> GetAllTerminals()
    {
        if (IsLeaf && Session != null)
        {
            yield return Session;
        }
        else
        {
            if (First != null)
                foreach (var t in First.GetAllTerminals())
                    yield return t;
            if (Second != null)
                foreach (var t in Second.GetAllTerminals())
                    yield return t;
        }
    }
}
