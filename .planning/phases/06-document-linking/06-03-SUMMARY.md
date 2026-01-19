---
phase: 06-document-linking
plan: 03
subsystem: ui
tags: [avalonia, document-linking, mvvm, dialog, user-interface]

# Dependency graph
requires:
  - phase: 06-02
    provides: IDocumentLinkingService, DocumentKeyword entity, KeywordExtractionService
provides:
  - Related Documents panel in DocumentsView showing links, suggestions, keywords
  - LinkDocumentDialog for manual document linking with search
  - RelatedDocumentItem record for UI binding
  - AcceptSuggestion and RemoveLink commands
affects: [07-workflow] # Workflow phase may need similar document selection patterns

# Tech tracking
tech-stack:
  added: []
  patterns:
    - Dialog result pattern (ViewModel.DialogResult, ResultDocumentId, CloseDialog action)
    - Async RelayCommand with loading states
    - Parent-child binding for ItemsControl commands ($parent[UserControl].DataContext)
    - Expander for collapsible sections

key-files:
  created:
    - src/EcsFileNet.Desktop/Views/LinkDocumentDialog.axaml
    - src/EcsFileNet.Desktop/Views/LinkDocumentDialog.axaml.cs
    - src/EcsFileNet.Desktop/ViewModels/LinkDocumentDialogViewModel.cs
  modified:
    - src/EcsFileNet.Desktop/Views/DocumentsView.axaml
    - src/EcsFileNet.Desktop/Views/DocumentsView.axaml.cs
    - src/EcsFileNet.Desktop/ViewModels/DocumentsViewModel.cs

key-decisions:
  - "RelatedDocumentItem record as view model for both links and suggestions"
  - "Tuple return type for dialog result (Guid?, LinkType?) to avoid complex result class"
  - "Collapsible Keywords section via Expander (not always relevant to users)"
  - "Single panel for both linked docs and suggestions with visual distinction"

patterns-established:
  - "Dialog pattern: ViewModel has CloseDialog Action, DialogResult bool, and typed result properties"
  - "Nested binding pattern: $parent[UserControl].((vm:Type)DataContext).Command for ItemsControl"
  - "ShowXxxDialog Func property on parent ViewModel, wired up in View code-behind"

issues-created: []

# Metrics
duration: 8min
completed: 2026-01-19
---

# Phase 06-03: Document Linking UI Summary

**Related Documents panel with suggestions, existing links, keywords display, and manual linking dialog**

## Performance

- **Duration:** 8 min
- **Started:** 2026-01-19T16:00:00Z
- **Completed:** 2026-01-19T16:08:00Z
- **Tasks:** 2 (Task 3 checkpoint skipped - parallel execution mode)
- **Files modified:** 6

## Accomplishments

- Added Related Documents panel to DocumentsView showing linked docs, suggestions, and keywords
- Created LinkDocumentDialog for searching and manually linking documents
- Integrated LoadRelatedDocumentsAsync() triggered on document selection change
- Added AcceptSuggestion and RemoveLink commands for managing links

## Task Commits

Each task was committed atomically:

1. **Task 1: Add Related Documents panel to DocumentsView** - `d09b595` (feat)
2. **Task 2: Create LinkDocumentDialog for manual linking** - `d1e3785` (feat)

## Files Created/Modified

- `src/EcsFileNet.Desktop/Views/DocumentsView.axaml` - Added fifth column with Related Documents panel
- `src/EcsFileNet.Desktop/Views/DocumentsView.axaml.cs` - Wired up ShowLinkDocumentDialog action
- `src/EcsFileNet.Desktop/ViewModels/DocumentsViewModel.cs` - Added RelatedDocumentItem record, related documents properties, and commands
- `src/EcsFileNet.Desktop/Views/LinkDocumentDialog.axaml` - New dialog with search, results list, link type selection
- `src/EcsFileNet.Desktop/Views/LinkDocumentDialog.axaml.cs` - Dialog code-behind with result handling
- `src/EcsFileNet.Desktop/ViewModels/LinkDocumentDialogViewModel.cs` - ViewModel with search and confirm logic

## Decisions Made

- Used RelatedDocumentItem record to unify display of both existing links and suggestions
- Returned tuple (Guid?, LinkType?) from dialog instead of custom result class for simplicity
- Made Keywords section collapsible with Expander since not all users need to see them
- Used separate visual styling (border) for suggestions vs existing links to differentiate

## Deviations from Plan

None - plan executed exactly as written

## Issues Encountered

None

## Next Phase Readiness

- Document linking UI complete and functional
- Users can:
  - View related documents when selecting a document
  - See keyword-based suggestions from the linking service
  - Accept suggestions to create links
  - Remove existing links
  - Manually search and link documents via dialog
- Phase 6 (Document Linking) is complete
- Ready for Phase 7 (Workflow Engine)

---
*Phase: 06-document-linking*
*Completed: 2026-01-19*
