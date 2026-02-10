using Avalonia.Controls;
using Workbench.Core.Enums;
using Workbench.ViewModels;

namespace Workbench.App.Views;

public partial class TerminalSplitView : UserControl
{
    public TerminalSplitView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (DataContext is TerminalSplitViewModel vm)
        {
            vm.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName is nameof(TerminalSplitViewModel.IsLeaf) or
                    nameof(TerminalSplitViewModel.Orientation) or
                    nameof(TerminalSplitViewModel.First) or
                    nameof(TerminalSplitViewModel.Second))
                {
                    RebuildSplitGrid();
                }
            };
            RebuildSplitGrid();
        }
    }

    private void RebuildSplitGrid()
    {
        SplitGrid.Children.Clear();
        SplitGrid.ColumnDefinitions.Clear();
        SplitGrid.RowDefinitions.Clear();

        if (DataContext is not TerminalSplitViewModel vm || vm.IsLeaf) return;

        var first = new TerminalSplitView { DataContext = vm.First };
        var splitter = new GridSplitter
        {
            Background = Avalonia.Media.Brushes.Gray
        };
        var second = new TerminalSplitView { DataContext = vm.Second };

        if (vm.Orientation == SplitOrientation.Vertical)
        {
            SplitGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            SplitGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(3)));
            SplitGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

            Grid.SetColumn(first, 0);
            Grid.SetColumn(splitter, 1);
            Grid.SetColumn(second, 2);
            splitter.Width = 3;
        }
        else
        {
            SplitGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
            SplitGrid.RowDefinitions.Add(new RowDefinition(new GridLength(3)));
            SplitGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));

            Grid.SetRow(first, 0);
            Grid.SetRow(splitter, 1);
            Grid.SetRow(second, 2);
            splitter.Height = 3;
        }

        SplitGrid.Children.Add(first);
        SplitGrid.Children.Add(splitter);
        SplitGrid.Children.Add(second);
    }
}
