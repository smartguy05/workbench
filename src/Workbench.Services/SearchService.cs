using System.Text.RegularExpressions;
using Workbench.Core.Interfaces;
using Workbench.Core.Models;

namespace Workbench.Services;

public class SearchService : ISearchService
{
    private const long MaxFileSizeBytes = 1_048_576; // 1MB

    private static readonly TimeSpan RegexTimeout = TimeSpan.FromSeconds(2);

    public async Task<IReadOnlyList<SearchResultGroup>> SearchAsync(
        string rootPath,
        string query,
        bool isRegex = false,
        bool caseSensitive = false,
        string? fileGlob = null,
        IEnumerable<string>? excludePatterns = null,
        IProgress<SearchResultGroup>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var groups = new List<SearchResultGroup>();
        var excludeSet = new HashSet<string>(excludePatterns ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);

        Regex regex;
        try
        {
            var pattern = isRegex ? query : Regex.Escape(query);
            var options = caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase;
            regex = new Regex(pattern, options | RegexOptions.Compiled, RegexTimeout);
        }
        catch (ArgumentException)
        {
            return groups;
        }

        await Task.Run(() =>
        {
            var files = EnumerateFiles(rootPath, excludeSet, fileGlob);

            foreach (var filePath in files)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var fileInfo = new FileInfo(filePath);
                if (fileInfo.Length > MaxFileSizeBytes) continue;
                if (IsBinaryFile(filePath)) continue;

                try
                {
                    var results = SearchFile(filePath, regex);
                    if (results.Count > 0)
                    {
                        var relativePath = Path.GetRelativePath(rootPath, filePath);
                        var group = new SearchResultGroup
                        {
                            FilePath = filePath,
                            RelativePath = relativePath,
                            Results = results
                        };
                        groups.Add(group);
                        progress?.Report(group);
                    }
                }
                catch (RegexMatchTimeoutException)
                {
                    // Skip files where regex causes catastrophic backtracking
                }
                catch (IOException)
                {
                    // Skip files that can't be read
                }
                catch (UnauthorizedAccessException)
                {
                    // Skip files without permissions
                }
            }
        }, cancellationToken);

        return groups;
    }

    private static IEnumerable<string> EnumerateFiles(string rootPath, HashSet<string> excludeSet, string? fileGlob)
    {
        var stack = new Stack<string>();
        stack.Push(rootPath);

        while (stack.Count > 0)
        {
            var dir = stack.Pop();

            string[] files;
            try
            {
                files = Directory.GetFiles(dir);
            }
            catch
            {
                continue;
            }

            foreach (var file in files)
            {
                if (fileGlob != null && !GlobMatcher.IsMatch(Path.GetFileName(file), fileGlob))
                    continue;
                yield return file;
            }

            try
            {
                foreach (var subDir in Directory.GetDirectories(dir))
                {
                    var dirName = Path.GetFileName(subDir);
                    if (!excludeSet.Contains(dirName))
                    {
                        stack.Push(subDir);
                    }
                }
            }
            catch
            {
                // Skip directories we can't enumerate
            }
        }
    }

    private static List<SearchResult> SearchFile(string filePath, Regex regex)
    {
        var results = new List<SearchResult>();
        var lineNumber = 0;

        using var reader = new StreamReader(filePath);
        while (reader.ReadLine() is { } line)
        {
            lineNumber++;
            var match = regex.Match(line);
            if (match.Success)
            {
                results.Add(new SearchResult
                {
                    FilePath = filePath,
                    LineNumber = lineNumber,
                    LineText = line,
                    MatchStart = match.Index,
                    MatchLength = match.Length
                });
            }
        }

        return results;
    }

    private static bool IsBinaryFile(string filePath)
    {
        try
        {
            using var stream = File.OpenRead(filePath);
            var buffer = new byte[8192];
            var bytesRead = stream.Read(buffer, 0, buffer.Length);
            for (var i = 0; i < bytesRead; i++)
            {
                if (buffer[i] == 0) return true;
            }
            return false;
        }
        catch
        {
            return true;
        }
    }
}
