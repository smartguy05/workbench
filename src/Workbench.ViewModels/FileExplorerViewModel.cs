using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Workbench.Core.Enums;
using Workbench.Core.Events;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;

namespace Workbench.ViewModels;

public partial class FileExplorerViewModel : ViewModelBase
{
    private readonly IFileSystemService _fileSystemService;
    private readonly IFileWatcherService _fileWatcherService;
    private readonly SynchronizationContext? _syncContext;
    private string _rootPath = string.Empty;
    private IEnumerable<string>? _hiddenPatterns;

    [ObservableProperty]
    private string _filterText = string.Empty;

    [ObservableProperty]
    private bool _showHiddenFiles;

    public ObservableCollection<FileNodeViewModel> RootNodes { get; } = new();
    public ObservableCollection<FileNodeViewModel> FilteredRootNodes { get; } = new();

    public event EventHandler<string>? FileSelected;

    public FileExplorerViewModel(IFileSystemService fileSystemService, IFileWatcherService fileWatcherService)
    {
        _fileSystemService = fileSystemService;
        _fileWatcherService = fileWatcherService;
        _syncContext = SynchronizationContext.Current;
        _fileWatcherService.FileChanged += OnFileChanged;
    }

    public void LoadDirectory(string rootPath, IEnumerable<string>? hiddenPatterns = null)
    {
        _rootPath = rootPath;
        _hiddenPatterns = hiddenPatterns;
        RefreshTree();

        _fileWatcherService.StartWatching(rootPath, hiddenPatterns);
    }

    [RelayCommand]
    public void RefreshTree()
    {
        if (string.IsNullOrEmpty(_rootPath)) return;

        var effectivePatterns = ShowHiddenFiles ? null : _hiddenPatterns;
        var children = _fileSystemService.GetDirectoryChildren(_rootPath, effectivePatterns);
        RootNodes.Clear();
        foreach (var child in children)
        {
            var node = FileNodeViewModel.FromShallowModel(child);
            SubscribeNodeExpansion(node);
            RootNodes.Add(node);
        }

        RebuildFilteredNodes();
    }

    public void LoadChildren(FileNodeViewModel node)
    {
        if (node.IsChildrenLoaded) return;

        var effectivePatterns = ShowHiddenFiles ? null : _hiddenPatterns;
        var children = _fileSystemService.GetDirectoryChildren(node.FullPath, effectivePatterns);
        node.Children.Clear();
        foreach (var child in children)
        {
            var childNode = FileNodeViewModel.FromShallowModel(child);
            SubscribeNodeExpansion(childNode);
            node.Children.Add(childNode);
        }
        node.IsChildrenLoaded = true;
    }

    private void SubscribeNodeExpansion(FileNodeViewModel node)
    {
        node.ExpandRequested += (sender, _) =>
        {
            if (sender is FileNodeViewModel expandedNode)
            {
                LoadChildren(expandedNode);
            }
        };
    }

    partial void OnFilterTextChanged(string value)
    {
        RebuildFilteredNodes();
    }

    [RelayCommand]
    public void ToggleShowHiddenFiles()
    {
        ShowHiddenFiles = !ShowHiddenFiles;
        RefreshTree();
    }

    public void RefreshGitStatus(IGitService gitService, string rootPath)
    {
        var statuses = gitService.GetStatus(rootPath);
        var statusMap = new Dictionary<string, string>();

        foreach (var status in statuses)
        {
            var indicator = status.Status switch
            {
                GitFileStatusKind.Modified => "M",
                GitFileStatusKind.Added => "A",
                GitFileStatusKind.Deleted => "D",
                GitFileStatusKind.Untracked => "U",
                GitFileStatusKind.Renamed => "R",
                GitFileStatusKind.Copied => "C",
                _ => ""
            };
            statusMap[status.FilePath] = indicator;
        }

        ApplyGitStatusToNodes(RootNodes, statusMap);
    }

    [RelayCommand]
    public void SelectFile(FileNodeViewModel node)
    {
        if (!node.IsDirectory)
        {
            FileSelected?.Invoke(this, node.FullPath);
        }
    }

    [RelayCommand]
    public void CreateFile(string filePath)
    {
        _fileSystemService.CreateFile(filePath);
    }

    [RelayCommand]
    public void CreateDirectory(string directoryPath)
    {
        _fileSystemService.CreateDirectory(directoryPath);
    }

    [RelayCommand]
    public void DeleteItem(string path)
    {
        _fileSystemService.Delete(path);
    }

    [RelayCommand]
    public void RenameItem((string OldPath, string NewPath) args)
    {
        _fileSystemService.Rename(args.OldPath, args.NewPath);
    }

    private void OnFileChanged(object? sender, FileChangedEventArgs e)
    {
        if (_syncContext != null)
        {
            _syncContext.Post(_ => RefreshTree(), null);
        }
        else
        {
            RefreshTree();
        }
    }

    private void RebuildFilteredNodes()
    {
        FilteredRootNodes.Clear();

        if (string.IsNullOrWhiteSpace(FilterText))
        {
            foreach (var node in RootNodes)
            {
                FilteredRootNodes.Add(node);
            }
            return;
        }

        foreach (var node in RootNodes)
        {
            var filtered = FilterNode(node, FilterText);
            if (filtered != null)
            {
                FilteredRootNodes.Add(filtered);
            }
        }
    }

    private static FileNodeViewModel? FilterNode(FileNodeViewModel node, string filter)
    {
        // Check if this node's name matches
        bool nameMatches = node.Name.Contains(filter, StringComparison.OrdinalIgnoreCase);

        if (node.IsDirectory)
        {
            // For directories, check if any children match
            var matchingChildren = new List<FileNodeViewModel>();
            foreach (var child in node.Children)
            {
                var filteredChild = FilterNode(child, filter);
                if (filteredChild != null)
                {
                    matchingChildren.Add(filteredChild);
                }
            }

            if (matchingChildren.Count > 0)
            {
                // Create a new node with only matching children
                var filteredNode = new FileNodeViewModel
                {
                    Name = node.Name,
                    FullPath = node.FullPath,
                    IsDirectory = true,
                    IsExpanded = true
                };
                foreach (var child in matchingChildren)
                {
                    filteredNode.Children.Add(child);
                }
                return filteredNode;
            }

            // If the directory name itself matches, include it (with all children)
            if (nameMatches)
            {
                return node;
            }

            return null;
        }

        // For files, just check if name matches
        return nameMatches ? node : null;
    }

    private static void ApplyGitStatusToNodes(
        ObservableCollection<FileNodeViewModel> nodes,
        Dictionary<string, string> statusMap)
    {
        foreach (var node in nodes)
        {
            if (statusMap.TryGetValue(node.FullPath, out var indicator))
            {
                node.GitStatusIndicator = indicator;
            }
            else
            {
                node.GitStatusIndicator = "";
            }

            if (node.IsDirectory && node.Children.Count > 0)
            {
                ApplyGitStatusToNodes(node.Children, statusMap);
            }
        }
    }
}
