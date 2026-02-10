using Workbench.Services;

namespace Workbench.Services.Tests;

public class GlobMatcherTests
{
    [Theory]
    [InlineData("*.cs", "file.cs", true)]
    [InlineData("*.cs", "file.txt", false)]
    [InlineData("*.cs", "FILE.CS", true)]
    [InlineData("test*", "test123.cs", true)]
    [InlineData("test*", "nope.cs", false)]
    [InlineData("?est.cs", "test.cs", true)]
    [InlineData("?est.cs", "best.cs", true)]
    [InlineData("*.{cs,js}", "file.cs", true)]
    [InlineData("*.{cs,js}", "file.js", true)]
    [InlineData("*.{cs,js}", "file.py", false)]
    public void IsMatch_HandlesPatterns(string pattern, string fileName, bool expected)
    {
        Assert.Equal(expected, GlobMatcher.IsMatch(fileName, pattern));
    }
}
