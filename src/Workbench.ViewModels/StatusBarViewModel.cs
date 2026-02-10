using CommunityToolkit.Mvvm.ComponentModel;

namespace Workbench.ViewModels;

public partial class StatusBarViewModel : ViewModelBase
{
    [ObservableProperty]
    private int _cursorLine = 1;

    [ObservableProperty]
    private int _cursorColumn = 1;

    [ObservableProperty]
    private string _encoding = "UTF-8";

    [ObservableProperty]
    private string _lineEnding = "LF";

    [ObservableProperty]
    private string _language = "Plain Text";

    [ObservableProperty]
    private string _branchName = "";

    [ObservableProperty]
    private string _claudeCodeSummary = "";

    [ObservableProperty]
    private int _errorCount;

    [ObservableProperty]
    private int _warningCount;
}
