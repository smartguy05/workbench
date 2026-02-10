# Search Features

The search panel provides full-text search across all files in your project with regex support and live results.

## Basic Search

1. Open the search panel
2. Type your search query
3. Results appear automatically (300ms debounce)

## Search Options

### Regex Mode

Enable regex mode for pattern matching:

- `.` - Any character
- `*` - Zero or more of previous
- `+` - One or more of previous
- `?` - Zero or one of previous
- `[]` - Character class
- `()` - Grouping
- `|` - Alternation
- `^` - Start of line
- `$` - End of line
- `\d` - Digit
- `\w` - Word character
- `\s` - Whitespace

**Security:** Regex has a 2-second timeout to prevent ReDoS attacks.

### Case Sensitivity

Toggle case-sensitive matching on/off.

- **Case-insensitive (default):** "hello" matches "Hello", "HELLO", "hello"
- **Case-sensitive:** "hello" only matches "hello"

### File Glob Filter

Filter results by file pattern:

| Pattern | Matches |
|---------|---------|
| `*.cs` | All C# files |
| `*.{ts,tsx}` | TypeScript files |
| `src/**/*.js` | JS files in src directory |
| `!*.min.js` | Exclude minified files |

## Search Results

### Result Grouping

Results are grouped by file:

```
📄 src/Services/SearchService.cs (3 matches)
   15: public async Task<IReadOnlyList<SearchResult>> SearchAsync(
   23:     var results = new List<SearchResult>();
   45:     return results;

📄 src/ViewModels/SearchPanelViewModel.cs (2 matches)
   12: private ISearchService _searchService;
   34:     var results = await _searchService.SearchAsync(query);
```

### Result Information

Each result shows:
- **Line number** - Line where match was found
- **Context** - The matching line content
- **Match highlight** - (visual emphasis on match)

### Navigation

Click a result to:
1. Open the file in the editor
2. Scroll to the matching line
3. Position cursor at match

## Performance

### Debouncing

Search is debounced at 300ms to prevent excessive searches while typing.

### Skipped Files

The following are automatically skipped:
- **Binary files** - Detected by null bytes in first 8KB
- **Large files** - Files over 1MB
- **Hidden directories** - `.git`, `node_modules`, etc.

### Progress Indication

For long-running searches:
- Progress indicator shown
- Can be cancelled
- Results stream as found

## Live Search

Results update automatically as you type:

1. Type search query
2. Wait 300ms (debounce)
3. Search executes
4. Results appear
5. Continue typing to refine

Changing any option (regex, case, glob) also triggers a new search.

## Implementation Notes

### SearchPanelViewModel

**Key Properties:**
```csharp
string Query                                    // Search text
bool IsRegex                                    // Regex mode
bool IsCaseSensitive                           // Case sensitivity
string? FileGlob                               // File filter pattern
bool IsSearching                               // Search in progress
int TotalMatchCount                            // Total matches found
ObservableCollection<SearchResultGroupViewModel> ResultGroups
```

**Debounce Implementation:**
```csharp
private void ScheduleSearch()
{
    _debounceTimer?.Dispose();
    _debounceTimer = new Timer(
        _ => _ = ExecuteSearchAsync(),
        null,
        _debounceMs,  // 300ms default
        Timeout.Infinite
    );
}
```

### SearchService

**Security Features:**
```csharp
// Regex timeout prevents catastrophic backtracking
var regex = new Regex(pattern, options, TimeSpan.FromSeconds(2));

// Per-file timeout handling
try { /* search */ }
catch (RegexMatchTimeoutException) { /* skip file */ }
```

## Related Documentation

- [Architecture: Services](../architecture/services.md)
- [Architecture: ViewModels](../architecture/viewmodels.md)
