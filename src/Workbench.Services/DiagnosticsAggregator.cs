using Workbench.Core.Interfaces;
using Workbench.Core.Models;

namespace Workbench.Services;

public class DiagnosticsAggregator : IDiagnosticsAggregator
{
    private readonly IReadOnlyList<IDiagnosticsProvider> _providers;

    public DiagnosticsAggregator(IEnumerable<IDiagnosticsProvider> providers)
    {
        _providers = providers.ToList();
    }

    public async Task<IReadOnlyList<DiagnosticEntry>> GetDiagnosticsAsync(
        string filePath, string content, CancellationToken cancellationToken = default)
    {
        var diagnostics = new List<DiagnosticEntry>();

        foreach (var provider in _providers)
        {
            if (!provider.CanHandle(filePath))
            {
                continue;
            }

            var results = await provider.AnalyzeAsync(filePath, content, cancellationToken);
            diagnostics.AddRange(results);
        }

        return diagnostics;
    }
}
