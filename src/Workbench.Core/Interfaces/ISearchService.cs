using Workbench.Core.Models;

namespace Workbench.Core.Interfaces;

public interface ISearchService
{
    Task<IReadOnlyList<SearchResultGroup>> SearchAsync(
        string rootPath,
        string query,
        bool isRegex = false,
        bool caseSensitive = false,
        string? fileGlob = null,
        IEnumerable<string>? excludePatterns = null,
        IProgress<SearchResultGroup>? progress = null,
        CancellationToken cancellationToken = default);
}
