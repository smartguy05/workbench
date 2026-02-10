# TODO List

## Remaining Minor Items (Low Priority)

### Editor Underline Markers
- [ ] Wire diagnostics to AvaloniaEdit underline markers on error/warning lines (view-layer only)
- Note: Diagnostics panel now shows problems. Inline underline markers would be a further enhancement.

### P2: Live Debounced Search — COMPLETE
- [x] Search results update as user types, debounced 300ms

### Lazy Tree Loading — COMPLETE
- [x] Expand-on-demand implemented via GetDirectoryChildren + FromShallowModel + ExpandRequested event

## All Other Phase 13 Items - COMPLETE
- [x] 13a: Session restore (RestoreSession/SaveSessionAsync, window position/size)
- [x] 13b: File explorer filter, git status indicators, show hidden toggle
- [x] 13c: JsonDiagnosticsProvider, XmlDiagnosticsProvider, TodoDiagnosticsProvider, DiagnosticsAggregator
- [x] 13d: Terminal copy/paste, Claude status refinement, OSC title updates
- [x] 13e: Search regex/case/glob toggles wired, Enter key executes
- [x] 13f: Git auto-refresh on file changes, stage/unstage/discard commands
- [x] 13g: Keyboard shortcuts (Ctrl+B, Ctrl+`, Ctrl+Shift+G), LightTheme.axaml
- [x] 13h: 1MB large file flag, 60fps terminal batching, deferred startup verified
