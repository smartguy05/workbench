using Workbench.Core.Enums;
using Workbench.Services;

namespace Workbench.Services.Tests;

public class XmlDiagnosticsProviderTests
{
    private readonly XmlDiagnosticsProvider _provider = new();

    [Fact]
    public async Task AnalyzeAsync_ValidXml_ReturnsNoDiagnostics()
    {
        var content = """<root><child attr="val">text</child></root>""";

        var results = await _provider.AnalyzeAsync("file.xml", content);

        Assert.Empty(results);
    }

    [Fact]
    public async Task AnalyzeAsync_InvalidXml_ReturnsSyntaxError()
    {
        var content = """
        <root>
            <unclosed>
        </root>
        """;

        var results = await _provider.AnalyzeAsync("file.xml", content);

        Assert.Single(results);
        var entry = results[0];
        Assert.Equal(DiagnosticSeverity.Error, entry.Severity);
        Assert.Equal("XML", entry.Source);
        Assert.Equal("file.xml", entry.FilePath);
        Assert.True(entry.Line > 0, "Line number should be set");
        Assert.True(entry.Column >= 0, "Column should be set");
        Assert.Contains("XML", entry.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CanHandle_XmlExtension_ReturnsTrue()
    {
        Assert.True(_provider.CanHandle("test.xml"));
        Assert.True(_provider.CanHandle("test.XML"));
    }

    [Fact]
    public void CanHandle_AxamlExtension_ReturnsTrue()
    {
        Assert.True(_provider.CanHandle("test.axaml"));
        Assert.True(_provider.CanHandle("test.xaml"));
    }

    [Fact]
    public void CanHandle_CsprojExtension_ReturnsTrue()
    {
        Assert.True(_provider.CanHandle("test.csproj"));
        Assert.True(_provider.CanHandle("test.props"));
        Assert.True(_provider.CanHandle("test.targets"));
        Assert.True(_provider.CanHandle("test.config"));
    }

    [Fact]
    public void CanHandle_NonXmlExtension_ReturnsFalse()
    {
        Assert.False(_provider.CanHandle("test.cs"));
        Assert.False(_provider.CanHandle("test.json"));
        Assert.False(_provider.CanHandle("test.txt"));
    }

    [Fact]
    public void Name_ReturnsXml()
    {
        Assert.Equal("XML", _provider.Name);
    }

    [Fact]
    public async Task AnalyzeAsync_EmptyContent_ReturnsNoDiagnostics()
    {
        var content = "";

        var results = await _provider.AnalyzeAsync("file.xml", content);

        Assert.Empty(results);
    }
}
