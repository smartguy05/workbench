using Workbench.Core.Enums;
using Workbench.Services;

namespace Workbench.Services.Tests;

public class TodoDiagnosticsProviderTests
{
    private readonly TodoDiagnosticsProvider _provider = new();

    [Fact]
    public async Task AnalyzeAsync_ContentWithTodo_ReturnsHint()
    {
        var content = "// TODO: fix this later";

        var results = await _provider.AnalyzeAsync("file.cs", content);

        Assert.Single(results);
        var entry = results[0];
        Assert.Equal(DiagnosticSeverity.Hint, entry.Severity);
        Assert.Equal("TODO", entry.Source);
        Assert.Equal(1, entry.Line);
        Assert.Equal("file.cs", entry.FilePath);
        Assert.Contains("TODO", entry.Message);
    }

    [Fact]
    public async Task AnalyzeAsync_ContentWithFixme_ReturnsWarning()
    {
        var content = "// FIXME: this is broken";

        var results = await _provider.AnalyzeAsync("file.cs", content);

        Assert.Single(results);
        var entry = results[0];
        Assert.Equal(DiagnosticSeverity.Warning, entry.Severity);
        Assert.Equal("TODO", entry.Source);
        Assert.Contains("FIXME", entry.Message);
    }

    [Fact]
    public async Task AnalyzeAsync_ContentWithHack_ReturnsWarning()
    {
        var content = "// HACK: temporary workaround";

        var results = await _provider.AnalyzeAsync("file.cs", content);

        Assert.Single(results);
        var entry = results[0];
        Assert.Equal(DiagnosticSeverity.Warning, entry.Severity);
        Assert.Equal("TODO", entry.Source);
        Assert.Contains("HACK", entry.Message);
    }

    [Fact]
    public async Task AnalyzeAsync_ContentWithMultipleMarkers_ReturnsAll()
    {
        var content = """
            line one
            // TODO: first task
            some code here
            // FIXME: broken thing
            more code
            // HACK: workaround
            """;

        var results = await _provider.AnalyzeAsync("file.cs", content);

        Assert.Equal(3, results.Count);
        Assert.Contains(results, r => r.Message.Contains("TODO"));
        Assert.Contains(results, r => r.Message.Contains("FIXME"));
        Assert.Contains(results, r => r.Message.Contains("HACK"));
    }

    [Fact]
    public void CanHandle_AnyExtension_ReturnsTrue()
    {
        Assert.True(_provider.CanHandle("file.cs"));
        Assert.True(_provider.CanHandle("file.json"));
        Assert.True(_provider.CanHandle("file.xml"));
        Assert.True(_provider.CanHandle("file.txt"));
        Assert.True(_provider.CanHandle("file.py"));
        Assert.True(_provider.CanHandle("file.md"));
    }

    [Fact]
    public void Name_ReturnsTodo()
    {
        Assert.Equal("TODO", _provider.Name);
    }

    [Fact]
    public async Task AnalyzeAsync_CaseInsensitive_FindsLowerCase()
    {
        var content = "// todo: lowercase marker";

        var results = await _provider.AnalyzeAsync("file.cs", content);

        Assert.Single(results);
    }

    [Fact]
    public async Task AnalyzeAsync_NoMarkers_ReturnsEmpty()
    {
        var content = "just some normal code without any markers";

        var results = await _provider.AnalyzeAsync("file.cs", content);

        Assert.Empty(results);
    }

    [Fact]
    public async Task AnalyzeAsync_CorrectLineNumbers()
    {
        var content = "line1\nline2\n// TODO: on line 3\nline4";

        var results = await _provider.AnalyzeAsync("file.cs", content);

        Assert.Single(results);
        Assert.Equal(3, results[0].Line);
    }
}
