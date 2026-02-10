using Workbench.Core.Models;

namespace Workbench.Core.Tests;

public class ThemeDefinitionTests
{
    [Fact]
    public void Constructor_SetsDefaultValues()
    {
        var theme = new ThemeDefinition();

        Assert.Equal("Custom", theme.Name);
        Assert.False(theme.IsBuiltIn);
        Assert.Equal("#1E1E1E", theme.EditorBackground);
        Assert.Equal("#D4D4D4", theme.Foreground);
        Assert.Equal("#007ACC", theme.AccentColor);
    }

    [Fact]
    public void Clone_CreatesDeepCopy()
    {
        var original = new ThemeDefinition
        {
            Name = "Test Theme",
            IsBuiltIn = true,
            EditorBackground = "#000000",
            Foreground = "#FFFFFF",
            AccentColor = "#FF0000"
        };

        var clone = original.Clone();

        Assert.Equal("Test Theme", clone.Name);
        Assert.False(clone.IsBuiltIn); // Clones are always custom
        Assert.Equal("#000000", clone.EditorBackground);
        Assert.Equal("#FFFFFF", clone.Foreground);
        Assert.Equal("#FF0000", clone.AccentColor);
    }

    [Fact]
    public void Clone_IsIndependent()
    {
        var original = new ThemeDefinition { Name = "Original" };
        var clone = original.Clone();

        clone.Name = "Modified";
        clone.EditorBackground = "#FFFFFF";

        Assert.Equal("Original", original.Name);
        Assert.Equal("#1E1E1E", original.EditorBackground);
    }
}
