using Workbench.Core.Enums;
using Workbench.Services;

namespace Workbench.Services.Tests;

public class JsonDiagnosticsProviderTests
{
    private readonly JsonDiagnosticsProvider _provider = new();

    [Fact]
    public async Task AnalyzeAsync_ValidJson_ReturnsNoDiagnostics()
    {
        var content = """{ "name": "test", "value": 42 }""";

        var results = await _provider.AnalyzeAsync("file.json", content);

        Assert.Empty(results);
    }

    [Fact]
    public async Task AnalyzeAsync_InvalidJson_ReturnsSyntaxError()
    {
        var content = """
        {
            "name": "test",
            "value":
        }
        """;

        var results = await _provider.AnalyzeAsync("file.json", content);

        Assert.Single(results);
        var entry = results[0];
        Assert.Equal(DiagnosticSeverity.Error, entry.Severity);
        Assert.Equal("JSON", entry.Source);
        Assert.Equal("file.json", entry.FilePath);
        Assert.True(entry.Line > 0, "Line number should be set");
        Assert.True(entry.Column >= 0, "Column should be set");
        Assert.Contains("JSON", entry.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task AnalyzeAsync_EmptyContent_ReturnsNoDiagnostics()
    {
        var content = "";

        var results = await _provider.AnalyzeAsync("file.json", content);

        Assert.Empty(results);
    }

    [Fact]
    public void CanHandle_JsonExtension_ReturnsTrue()
    {
        Assert.True(_provider.CanHandle("test.json"));
        Assert.True(_provider.CanHandle("path/to/test.json"));
        Assert.True(_provider.CanHandle("TEST.JSON"));
    }

    [Fact]
    public void CanHandle_CsExtension_ReturnsFalse()
    {
        Assert.False(_provider.CanHandle("test.cs"));
        Assert.False(_provider.CanHandle("test.xml"));
        Assert.False(_provider.CanHandle("test.txt"));
    }

    [Fact]
    public void Name_ReturnsJson()
    {
        Assert.Equal("JSON", _provider.Name);
    }
}
