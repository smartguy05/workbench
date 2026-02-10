# Future Work

This document outlines remaining tasks and potential future enhancements.

## Remaining Tasks (Low Priority)

### Editor Underline Markers

**Status:** Placeholder
**Priority:** P2 (Low)

Add inline underline markers for diagnostics in the editor gutter.

**Current State:**
- Diagnostics panel shows problems list
- No inline markers in editor

**Implementation:**
- Wire diagnostics to AvaloniaEdit text markers
- Red underline for errors
- Orange underline for warnings
- View-layer only change

## Potential Enhancements

### LSP Integration

**Status:** Designed for, not implemented
**Priority:** Future

The diagnostics system is designed to support Language Server Protocol:

```csharp
public class LspDiagnosticsProvider : IDiagnosticsProvider
{
    private readonly ILspClient _client;

    public bool CanHandle(string filePath) => _client.SupportsFile(filePath);

    public async Task<IReadOnlyList<DiagnosticEntry>> AnalyzeAsync(...)
    {
        var diagnostics = await _client.GetDiagnosticsAsync(filePath);
        return diagnostics.Select(d => new DiagnosticEntry(...)).ToList();
    }
}
```

**Benefits:**
- Real compiler errors/warnings
- Type checking
- Go to definition
- Autocomplete

### Advanced Git Features

**Status:** Out of scope
**Priority:** Future

Currently read-only Git status. Potential additions:

- [ ] Commit creation
- [ ] Push/pull operations
- [ ] Branch management
- [ ] Merge conflict resolution
- [ ] Stash support
- [ ] History viewer

### Extension System

**Status:** Not started
**Priority:** Future

Plugin architecture for:
- Custom themes
- Additional language support
- Tool integrations
- Custom diagnostics providers

### Remote Development

**Status:** Not started
**Priority:** Future

SSH-based remote capabilities:
- Remote file browsing
- Remote terminal sessions
- Remote Claude Code integration

### Deep Claude Code Integration

**Status:** Basic detection only
**Priority:** Future

Current: Detects Claude Code process, shows status indicator.

Potential:
- Programmatic control of Claude Code
- Session management
- Two-way communication
- Conversation history viewer

## Technical Debt

### None Currently

All major technical debt has been addressed. The codebase is clean with:
- 310 tests passing
- 0 warnings
- Full TDD coverage
- Security hardening complete

## Completed Features

See [completed.md](../../.memories/completed.md) for full history.

**Summary:**
- All 13 phases complete
- All P0 (MVP) features implemented
- Most P1 features implemented
- Security hardening complete
- Performance optimizations complete

## Contributing

When working on future features:

1. **Follow TDD** - Write tests first
2. **Update documentation** - Keep docs under 500 lines, split if needed
3. **Update memory files** - Track progress in `.memories/`
4. **Maintain zero warnings** - Build must pass with `TreatWarningsAsErrors`

## Related Documentation

- [Getting Started](../development/getting-started.md)
- [Architecture Overview](../architecture/overview.md)
- [PRD](../prd.md)
