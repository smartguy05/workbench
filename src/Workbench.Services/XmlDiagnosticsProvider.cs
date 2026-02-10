using System.Xml;
using System.Xml.Linq;
using Workbench.Core.Enums;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;

namespace Workbench.Services;

public class XmlDiagnosticsProvider : IDiagnosticsProvider
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".xml", ".axaml", ".xaml", ".csproj", ".props", ".targets", ".config"
    };

    public string Name => "XML";

    public bool CanHandle(string filePath)
    {
        var extension = Path.GetExtension(filePath);
        return SupportedExtensions.Contains(extension);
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
            XDocument.Parse(content);
        }
        catch (XmlException ex)
        {
            diagnostics.Add(new DiagnosticEntry
            {
                FilePath = filePath,
                Line = ex.LineNumber,
                Column = ex.LinePosition,
                Message = $"XML syntax error: {ex.Message}",
                Severity = DiagnosticSeverity.Error,
                Source = "XML"
            });
        }

        return Task.FromResult<IReadOnlyList<DiagnosticEntry>>(diagnostics);
    }
}
