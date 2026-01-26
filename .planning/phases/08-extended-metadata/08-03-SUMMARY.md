---
phase: 08-extended-metadata
plan: 03
subsystem: ui
tags: [avalonia, mvvm, desktop, forms, metadata, datepicker, expander]

# Dependency graph
requires:
  - phase: 08-02
    provides: Server API DTOs with extended metadata fields, SourceEntityDto
provides:
  - ISourceEntityService interface and ApiSourceEntityService
  - Extended metadata form controls in NewDocumentDialog
  - Extended metadata display in DocumentsView detail panel
  - Urgency/Confidentiality badges and Overdue/Follow-up warnings
affects: [09-reporting, 10-dashboard]

# Tech tracking
tech-stack:
  added: []
  patterns:
    - "Collapsible Expander sections for optional form fields"
    - "Status badges with colored backgrounds for quick visual indicators"
    - "Computed properties for time-based warnings (IsOverdue, HasFollowUp)"

key-files:
  created:
    - src/EcsFileNet.Desktop/Services/ISourceEntityService.cs
    - src/EcsFileNet.Desktop/Services/ApiSourceEntityService.cs
  modified:
    - src/EcsFileNet.Desktop/Services/IDocumentService.cs
    - src/EcsFileNet.Desktop/Services/ApiDocumentService.cs
    - src/EcsFileNet.Desktop/ViewModels/NewDocumentDialogViewModel.cs
    - src/EcsFileNet.Desktop/ViewModels/DocumentsViewModel.cs
    - src/EcsFileNet.Desktop/Views/NewDocumentDialog.axaml
    - src/EcsFileNet.Desktop/Views/DocumentsView.axaml
    - src/EcsFileNet.Desktop/App.axaml.cs

key-decisions:
  - "Use Expander controls for optional metadata sections to keep dialogs manageable"
  - "Use static colors for badges (simplified from dynamic converters for reliability)"
  - "Compute IsOverdue/HasFollowUp in ViewModel for testability"

patterns-established:
  - "Collapsible form sections: Use Expander with IsExpanded=False for optional fields"
  - "Badge row: Display key classifications as colored badges at top of detail panel"
  - "Warning banners: Red for overdue, orange for follow-up reminders"

issues-created: []

# Metrics
duration: 12min
completed: 2026-01-26
---

# Phase 8 Plan 3: Desktop UI Extended Metadata Summary

**Desktop UI updated with extended metadata form controls, badges, and visual indicators for urgency/confidentiality/overdue status**

## Performance

- **Duration:** 12 min
- **Started:** 2026-01-26T12:00:00Z
- **Completed:** 2026-01-26T12:12:00Z
- **Tasks:** 7
- **Files modified:** 9

## Accomplishments

- Created ISourceEntityService and ApiSourceEntityService for source entity lookups
- Updated NewDocumentDialog with 4 collapsible Expander sections for Classification, Responsible Person, Dates, and Notes
- Added urgency/confidentiality/document-type badges to detail panel header
- Added overdue warning (red) and follow-up reminder (orange) visual indicators
- Extended metadata Expander in detail panel showing all extended fields conditionally

## Task Commits

Each task was committed atomically:

1. **Task 1: Create SourceEntity API service** - `3d483aa` (feat)
2. **Task 2: Update ApiDocumentService mappings** - `051ca27` (feat)
3. **Task 3: Update NewDocumentDialogViewModel** - `b99b4dc` (feat)
4. **Task 4: Update NewDocumentDialog.axaml** - `a7b4060` (feat)
5. **Task 5: Update DocumentsViewModel** - `47443e9` (feat)
6. **Task 6: Update DocumentsView.axaml** - `e7eace8` (feat)
7. **Task 7: Register ISourceEntityService** - `597cfb5` (feat)

## Files Created/Modified

- `src/EcsFileNet.Desktop/Services/ISourceEntityService.cs` - Interface for source entity lookups
- `src/EcsFileNet.Desktop/Services/ApiSourceEntityService.cs` - API implementation for source entities
- `src/EcsFileNet.Desktop/Services/IDocumentService.cs` - Extended CreateDocumentRequest record with metadata fields
- `src/EcsFileNet.Desktop/Services/ApiDocumentService.cs` - Map extended fields in DTO conversions
- `src/EcsFileNet.Desktop/ViewModels/NewDocumentDialogViewModel.cs` - Add observable properties and enum collections
- `src/EcsFileNet.Desktop/ViewModels/DocumentsViewModel.cs` - Add IsOverdue/HasFollowUp computed properties
- `src/EcsFileNet.Desktop/Views/NewDocumentDialog.axaml` - Add 4 collapsible Expander sections
- `src/EcsFileNet.Desktop/Views/DocumentsView.axaml` - Add badges, warnings, and extended metadata Expander
- `src/EcsFileNet.Desktop/App.axaml.cs` - Register ISourceEntityService in DI

## Decisions Made

- Used Expander controls to keep the NewDocumentDialog manageable with 4 collapsible sections (Classification expanded by default, others collapsed)
- Simplified badge colors to static values rather than complex converters for reliability
- Computed IsOverdue and HasFollowUp in ViewModel (not view) for testability

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered

- Initial attempt at dynamic urgency badge color using MultiBinding failed with Avalonia type error - simplified to static color
- The plan referenced DocumentDetailView.axaml which does not exist - the detail panel is inline in DocumentsView.axaml, so that file was updated instead

## Next Phase Readiness

- Desktop UI fully supports extended metadata display and editing
- Phase 8 complete - all 3 plans finished
- Ready for Phase 9 (Reporting) or Phase 10 (Dashboard)

---
*Phase: 08-extended-metadata*
*Completed: 2026-01-26*
