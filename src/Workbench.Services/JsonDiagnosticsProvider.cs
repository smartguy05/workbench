using System.Text.Json;
using Workbench.Core.Enums;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;

namespace Workbench.Services;

public class JsonDiagnosticsProvider : IDiagnosticsProvider
{
    public string Name => "JSON";

    public bool CanHandle(string filePath)
    {
        return Path.GetExtension(filePath).Equals(".json", StringComparison.OrdinalIgnoreCase);
    }

    public Task<IReadOnlyList<DiagnosticEntry>> AnalyzeAsync(
        string filePath, string content, CancellationToken cancellationToken = default)
    {
        var diagnostics = new List<DiagnosticEntry>();

        if (string.IsNullOrWhiteSpace(content))
        {
            return Task.FromResult<IReadOnlyList<DiagnosticEntry>>(diagnostics);
        }

        try
        {
            using var doc = JsonDocument.Parse(content);
        }
        catch (JsonException ex)
        {
            diagnostics.Add(new DiagnosticEntry
            {
                FilePath = filePath,
                Line = (int)(ex.LineNumber ?? 0) + 1,
                Column = (int)(ex.BytePositionInLine ?? 0),
                Message = $"JSON syntax error: {ex.Message}",
                Severity = DiagnosticSeverity.Error,
                Source = "JSON"
            });
        }

        return Task.FromResult<IReadOnlyList<DiagnosticEntry>>(diagnostics);
    }
}
