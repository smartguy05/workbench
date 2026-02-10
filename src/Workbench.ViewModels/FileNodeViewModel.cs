using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Workbench.Core.Models;

namespace Workbench.ViewModels;

public partial class FileNodeViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _fullPath = string.Empty;

    [ObservableProperty]
    private bool _isDirectory;

    [ObservableProperty]
    private bool _isExpanded;

    [ObservableProperty]
    private string _gitStatusIndicator = string.Empty;

    [ObservableProperty]
    private bool _isChildrenLoaded;

    [ObservableProperty]
    private bool _hasChildren;

    public ObservableCollection<FileNodeViewModel> Children { get; } = new();

    public event EventHandler? ExpandRequested;

    public static FileNodeViewModel LoadingPlaceholder { get; } = new()
    {
        Name = "Loading...",
        FullPath = string.Empty
    };

    partial void OnIsExpandedChanged(bool value)
    {
        if (value && IsDirectory && !IsChildrenLoaded)
        {
            ExpandRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    public static FileNodeViewModel FromModel(FileNode model)
    {
        var vm = new FileNodeViewModel
        {
            Name = model.Name,
            FullPath = model.FullPath,
            IsDirectory = model.IsDirectory
        };

        foreach (var child in model.Children)
        {
            vm.Children.Add(FromModel(child));
        }

        return vm;
    }

    public static FileNodeViewModel FromShallowModel(FileNode model)
    {
        var vm = new FileNodeViewModel
        {
            Name = model.Name,
            FullPath = model.FullPath,
            IsDirectory = model.IsDirectory,
            HasChildren = model.HasChildren
        };

        if (model.IsDirectory && model.HasChildren)
        {
            vm.Children.Add(LoadingPlaceholder);
        }

        return vm;
    }
}
