using Workbench.Core.Enums;
using Workbench.Core.Events;

namespace Workbench.Core.Tests.Events;

public class FileChangedEventArgsTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var args = new FileChangedEventArgs("/path/file.cs", FileChangeKind.Created);

        Assert.Equal("/path/file.cs", args.FullPath);
        Assert.Equal(FileChangeKind.Created, args.ChangeType);
        Assert.Null(args.OldFullPath);
    }

    [Fact]
    public void Constructor_WithOldPath_SetsAllProperties()
    {
        var args = new FileChangedEventArgs("/path/new.cs", FileChangeKind.Renamed, "/path/old.cs");

        Assert.Equal("/path/new.cs", args.FullPath);
        Assert.Equal(FileChangeKind.Renamed, args.ChangeType);
        Assert.Equal("/path/old.cs", args.OldFullPath);
    }
}
