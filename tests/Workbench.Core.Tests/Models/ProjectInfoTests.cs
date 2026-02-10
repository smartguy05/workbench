using Workbench.Core.Models;

namespace Workbench.Core.Tests.Models;

public class ProjectInfoTests
{
    [Fact]
    public void Constructor_SetsDefaults()
    {
        var project = new ProjectInfo();

        Assert.NotEqual(Guid.Empty, project.Id);
        Assert.Equal(string.Empty, project.Name);
        Assert.Equal(string.Empty, project.RootPath);
    }

    [Fact]
    public void Properties_CanBeSet()
    {
        var id = Guid.NewGuid();
        var project = new ProjectInfo
        {
            Id = id,
            Name = "TestProject",
            RootPath = "/path/to/project"
        };

        Assert.Equal(id, project.Id);
        Assert.Equal("TestProject", project.Name);
        Assert.Equal("/path/to/project", project.RootPath);
    }

    [Fact]
    public void TwoInstances_HaveDifferentIds()
    {
        var p1 = new ProjectInfo();
        var p2 = new ProjectInfo();

        Assert.NotEqual(p1.Id, p2.Id);
    }
}
