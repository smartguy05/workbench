using Workbench.Core.Models;

namespace Workbench.Core.Tests.Models;

public class EditorTabTests
{
    [Fact]
    public void Constructor_SetsDefaults()
    {
        var tab = new EditorTab();

        Assert.Equal(string.Empty, tab.FilePath);
        Assert.Equal(string.Empty, tab.FileName);
        Assert.Equal(string.Empty, tab.Content);
        Assert.False(tab.IsDirty);
        Assert.Equal("Plain Text", tab.DetectedLanguage);
    }
}
