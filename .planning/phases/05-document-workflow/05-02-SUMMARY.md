---
phase: 05-document-workflow
plan: 02
subsystem: ui
tags: [blazor, admin-review, workflow-ui, document-detail]
started: 2026-03-07
completed: 2026-03-07
---

# Phase 5 Plan 2: Workflow UI Summary

**Built admin review queue page and added full workflow action controls (approve, reject, resubmit, upload, mark-as-sent) to the document detail page.**

## Performance

- 2 tasks completed, 2 commits
- Build: 0 errors, 0 warnings throughout

## Accomplishments

- Admin review queue page at `/admin/review` with paginated table of Draft outgoing/internal documents in FIFO order
- NavMenu updated with "Review Queue" link visible only to Admin role users (clipboard-check icon)
- Approve/Reject controls on document detail for Admin users viewing Draft outgoing/internal documents
- Approve has optional comment; Reject requires a reason (textarea with validation)
- Resubmit button shown on Rejected documents for any authenticated user
- Finalize & Send section on Approved documents with file upload and mark-as-sent form (sent date, delivery method, notes)
- File upload creates a new version and timeline entry (FileScanUploaded)
- Timeline enhanced: StatusChanged entries now show OldValue -> NewValue as badges with arrow
- Rejection comments rendered in red text in the timeline
- Workflow feedback messages (success/error) displayed inline above workflow controls
- All actions reload document data after completion to reflect updated status and timeline

## Task Commits

| Task | Commit | Description |
|------|--------|-------------|
| 1 | d2f664e | Create admin review queue page with nav menu link |
| 2 | 9d32208 | Add workflow actions to document detail page |

## Files Created/Modified

**Created:**
- `src/EcsFileNet.Server/Components/Pages/AdminReviewQueue.razor` — admin review queue page

**Modified:**
- `src/EcsFileNet.Server/Components/Layout/NavMenu.razor` — added Review Queue nav link for admins
- `src/EcsFileNet.Server/Components/Pages/DocumentDetail.razor` — workflow action controls, enhanced timeline

## Decisions Made

- **CascadingParameter for auth state**: Used `Task<AuthenticationState>` cascading parameter for role/user detection in the interactive Blazor Server page, with HttpContextAccessor as fallback
- **Workflow actions inline, not modal**: Approve/reject/send forms render inline within cards rather than modal dialogs, keeping the UI simple and accessible
- **Separate feedback channels**: Workflow messages use `_workflowMessage` distinct from existing `_stampMessage` to avoid conflicts with barcode/replace operations
- **File upload on Approved docs only**: Upload section appears only when Status == Approved, matching the real workflow where the physical document is signed and scanned after approval
- **Sent date defaults to today**: `_sentDate` initialized to `DateTime.Today` for convenience

## Deviations from Plan

None. All planned features implemented as specified.

## Issues Encountered

None.

## Next Phase Readiness

Phase 5 is complete. The full outgoing document workflow is now functional end-to-end:
- Draft -> Approved (admin) -> file upload + Mark as Sent
- Draft -> Rejected (admin) -> Resubmit -> Draft (loops back for review)
- All transitions recorded in timeline with audit trail

Ready for Phase 6 (Topics and document linking) or any subsequent phase.
