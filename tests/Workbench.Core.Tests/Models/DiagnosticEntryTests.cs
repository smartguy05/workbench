using Workbench.Core.Enums;
using Workbench.Core.Models;

namespace Workbench.Core.Tests.Models;

public class DiagnosticEntryTests
{
    [Fact]
    public void Constructor_SetsDefaults()
    {
        var entry = new DiagnosticEntry();

        Assert.Equal(string.Empty, entry.FilePath);
        Assert.Equal(0, entry.Line);
        Assert.Equal(0, entry.Column);
        Assert.Equal(string.Empty, entry.Message);
        Assert.Equal(DiagnosticSeverity.Error, entry.Severity);
        Assert.Equal(string.Empty, entry.Source);
    }
}
