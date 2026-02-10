using NSubstitute;
using Workbench.Core.Enums;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;
using Workbench.Services;

namespace Workbench.Services.Tests;

public class DiagnosticsAggregatorTests
{
    [Fact]
    public async Task GetDiagnosticsAsync_CombinesAllProviders()
    {
        var provider1 = Substitute.For<IDiagnosticsProvider>();
        provider1.CanHandle("file.json").Returns(true);
        provider1.AnalyzeAsync("file.json", Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new List<DiagnosticEntry>
            {
                new() { FilePath = "file.json", Line = 1, Message = "Error 1", Severity = DiagnosticSeverity.Error, Source = "P1" }
            });

        var provider2 = Substitute.For<IDiagnosticsProvider>();
        provider2.CanHandle("file.json").Returns(true);
        provider2.AnalyzeAsync("file.json", Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new List<DiagnosticEntry>
            {
                new() { FilePath = "file.json", Line = 2, Message = "Hint 1", Severity = DiagnosticSeverity.Hint, Source = "P2" }
            });

        var aggregator = new DiagnosticsAggregator(new[] { provider1, provider2 });

        var results = await aggregator.GetDiagnosticsAsync("file.json", "content");

        Assert.Equal(2, results.Count);
        Assert.Contains(results, r => r.Source == "P1");
        Assert.Contains(results, r => r.Source == "P2");
    }

    [Fact]
    public async Task GetDiagnosticsAsync_OnlyUsesMatchingProviders()
    {
        var jsonProvider = Substitute.For<IDiagnosticsProvider>();
        jsonProvider.CanHandle("file.json").Returns(true);
        jsonProvider.AnalyzeAsync("file.json", Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new List<DiagnosticEntry>
            {
                new() { FilePath = "file.json", Line = 1, Message = "JSON error", Severity = DiagnosticSeverity.Error, Source = "JSON" }
            });

        var xmlProvider = Substitute.For<IDiagnosticsProvider>();
        xmlProvider.CanHandle("file.json").Returns(false);

        var aggregator = new DiagnosticsAggregator(new[] { jsonProvider, xmlProvider });

        var results = await aggregator.GetDiagnosticsAsync("file.json", "content");

        Assert.Single(results);
        Assert.Equal("JSON", results[0].Source);

        // xmlProvider.AnalyzeAsync should NOT have been called
        await xmlProvider.DidNotReceive().AnalyzeAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetDiagnosticsAsync_EmptyProviders_ReturnsEmpty()
    {
        var aggregator = new DiagnosticsAggregator(Enumerable.Empty<IDiagnosticsProvider>());

        var results = await aggregator.GetDiagnosticsAsync("file.json", "content");

        Assert.Empty(results);
    }

    [Fact]
    public async Task GetDiagnosticsAsync_NoMatchingProviders_ReturnsEmpty()
    {
        var provider = Substitute.For<IDiagnosticsProvider>();
        provider.CanHandle("file.txt").Returns(false);

        var aggregator = new DiagnosticsAggregator(new[] { provider });

        var results = await aggregator.GetDiagnosticsAsync("file.txt", "content");

        Assert.Empty(results);
    }
}
