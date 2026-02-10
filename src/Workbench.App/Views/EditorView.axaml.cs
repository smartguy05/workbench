using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Workbench.ViewModels;

namespace Workbench.App.Views;

public partial class EditorView : UserControl
{
    public EditorView()
    {
        InitializeComponent();

        // Add middle-click handler for closing tabs
        TabsControl.AddHandler(PointerPressedEvent, OnTabsPointerPressed, Avalonia.Interactivity.RoutingStrategies.Tunnel);
    }

    private void OnTabsPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        // Check for middle mouse button
        if (!e.GetCurrentPoint(this).Properties.IsMiddleButtonPressed)
            return;

        // Find the tab that was clicked
        if (e.Source is Control source)
        {
            // Walk up the visual tree to find the Border with DataContext of EditorTabViewModel
            var current = source;
            while (current != null)
            {
                if (current.DataContext is EditorTabViewModel tab)
                {
                    // Close the tab
                    if (DataContext is EditorViewModel editor)
                    {
                        editor.CloseTabCommand.Execute(tab);
                        e.Handled = true;
                    }
                    return;
                }
                current = current.GetVisualParent() as Control;
            }
        }
    }

    private void OnTabPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        // Activate the tab when left-clicked
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        if (sender is Control control && control.DataContext is EditorTabViewModel tab)
        {
            if (DataContext is EditorViewModel editor)
            {
                editor.ActiveTab = tab;
            }
        }
    }
}
