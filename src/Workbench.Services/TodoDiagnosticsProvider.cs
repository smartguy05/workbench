using Workbench.Core.Enums;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;

namespace Workbench.Services;

public class TodoDiagnosticsProvider : IDiagnosticsProvider
{
    private static readonly (string Marker, DiagnosticSeverity Severity)[] Markers =
    {
        ("TODO", DiagnosticSeverity.Hint),
        ("FIXME", DiagnosticSeverity.Warning),
        ("HACK", DiagnosticSeverity.Warning)
    };

    public string Name => "TODO";

    public bool CanHandle(string filePath)
    {
        // Supports all file types
        return true;
    }

    public Task<IReadOnlyList<DiagnosticEntry>> AnalyzeAsync(
        string filePath, string content, CancellationToken cancellationToken = default)
    {
        var diagnostics = new List<DiagnosticEntry>();

        if (string.IsNullOrEmpty(content))
        {
            return Task.FromResult<IReadOnlyList<DiagnosticEntry>>(diagnostics);
        }

        var lines = content.Split('\n');
        for (var i = 0; i < lines.Length; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var line = lines[i];
            foreach (var (marker, severity) in Markers)
            {
                var index = line.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
                if (index >= 0)
                {
                    diagnostics.Add(new DiagnosticEntry
                    {
                        FilePath = filePath,
                        Line = i + 1,
                        Column = index + 1,
                        Message = $"{marker}: {line.Trim()}",
                        Severity = severity,
                        Source = "TODO"
                    });
                }
            }
        }

        return Task.FromResult<IReadOnlyList<DiagnosticEntry>>(diagnostics);
    }
}
