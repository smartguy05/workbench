namespace Workbench.Core.Models;

public class SearchResult
{
    public string FilePath { get; set; } = string.Empty;
    public int LineNumber { get; set; }
    public string LineText { get; set; } = string.Empty;
    public int MatchStart { get; set; }
    public int MatchLength { get; set; }
}

public class SearchResultGroup
{
    public string FilePath { get; set; } = string.Empty;
    public string RelativePath { get; set; } = string.Empty;
    public List<SearchResult> Results { get; set; } = new();
}
