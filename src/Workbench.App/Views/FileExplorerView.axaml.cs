using Avalonia.Controls;
using Avalonia.Input;
using Workbench.ViewModels;

namespace Workbench.App.Views;

public partial class FileExplorerView : UserControl
{
    public FileExplorerView()
    {
        InitializeComponent();

        var fileTree = this.FindControl<TreeView>("FileTree");
        if (fileTree != null)
        {
            fileTree.DoubleTapped += OnFileTreeDoubleTapped;
        }
    }

    private void OnFileTreeDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (sender is TreeView tree &&
            tree.SelectedItem is FileNodeViewModel node &&
            DataContext is FileExplorerViewModel vm)
        {
            vm.SelectFileCommand.Execute(node);
        }
    }
}
