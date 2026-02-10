using Workbench.Core.Models;

namespace Workbench.Core.Tests.Models;

public class FileNodeTests
{
    [Fact]
    public void Constructor_SetsDefaults()
    {
        var node = new FileNode();

        Assert.Equal(string.Empty, node.Name);
        Assert.Equal(string.Empty, node.FullPath);
        Assert.False(node.IsDirectory);
        Assert.NotNull(node.Children);
        Assert.Empty(node.Children);
    }

    [Fact]
    public void Children_CanAddNodes()
    {
        var parent = new FileNode { Name = "src", IsDirectory = true };
        var child = new FileNode { Name = "file.cs" };

        parent.Children.Add(child);

        Assert.Single(parent.Children);
        Assert.Same(child, parent.Children[0]);
    }

    [Fact]
    public void HasChildren_DefaultsFalse()
    {
        var node = new FileNode();

        Assert.False(node.HasChildren);
    }

    [Fact]
    public void HasChildren_CanBeSet()
    {
        var node = new FileNode { HasChildren = true };

        Assert.True(node.HasChildren);
    }
}
