using Workbench.Core.Models;

namespace Workbench.Core.Interfaces;

public interface IDiagnosticsProvider
{
    string Name { get; }
    bool CanHandle(string filePath);
    Task<IReadOnlyList<DiagnosticEntry>> AnalyzeAsync(string filePath, string content, CancellationToken cancellationToken = default);
}

public interface IDiagnosticsAggregator
{
    Task<IReadOnlyList<DiagnosticEntry>> GetDiagnosticsAsync(string filePath, string content, CancellationToken cancellationToken = default);
}
