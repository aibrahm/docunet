---
phase: 05-document-workflow
plan: 01
subsystem: api
tags: [workflow, status-transitions, outgoing-documents]
started: 2026-03-07
completed: 2026-03-07
---

# Phase 5 Plan 1: Workflow Backend Summary

**Implemented outgoing document draft registration (file-optional) and full workflow API endpoints for approve, reject, resubmit, and mark-as-sent with status transition validation and audit trail.**

## Performance

- 2 tasks completed, 2 commits
- Build: 0 errors, 0 warnings throughout

## Accomplishments

- Outgoing/internal document registration no longer requires a file upload; incoming still requires PDF
- Helper text on the registration form indicates file can be uploaded after approval
- Five new service methods on IDocumentService/DocumentService:
  - `ApproveAsync` — Draft -> Approved (outgoing/internal only)
  - `RejectAsync` — Draft/Approved -> Rejected (with required comment)
  - `ResubmitAsync` — Rejected -> Draft
  - `MarkAsSentAsync` — Approved -> Sent (with optional delivery details)
  - `GetPendingReviewAsync` — returns Draft non-incoming docs for admin review queue
- Five new REST API endpoints on DocumentsController:
  - `POST /api/documents/{id}/approve` (Admin only)
  - `POST /api/documents/{id}/reject` (Admin only)
  - `POST /api/documents/{id}/resubmit` (Authorized)
  - `POST /api/documents/{id}/send` (Authorized)
  - `GET /api/documents/pending-review` (Admin only)
- Three new request DTOs: ApproveDocumentRequest, RejectDocumentRequest, MarkAsSentRequest
- Every workflow action creates a TimelineEntry with OldValue/NewValue for audit trail
- Invalid status transitions throw InvalidOperationException, returned as 400 Bad Request

## Task Commits

| Task | Commit | Description |
|------|--------|-------------|
| 1 | ecb86fa | Make outgoing registration file-optional |
| 2 | a6e8c3a | Add workflow service methods and API endpoints |

## Files Created/Modified

**Created:**
- `src/EcsFileNet.Shared/DTOs/ApproveDocumentRequest.cs`
- `src/EcsFileNet.Shared/DTOs/RejectDocumentRequest.cs`
- `src/EcsFileNet.Shared/DTOs/MarkAsSentRequest.cs`

**Modified:**
- `src/EcsFileNet.Server/Components/Pages/DocumentRegister.razor` — file-optional for outgoing, required for incoming
- `src/EcsFileNet.Server/Services/IDocumentService.cs` — 5 new workflow method signatures
- `src/EcsFileNet.Server/Services/DocumentService.cs` — 5 new workflow method implementations
- `src/EcsFileNet.Server/Controllers/DocumentsController.cs` — 5 new API endpoints

## Decisions Made

- **Reject requires comment**: RejectDocumentRequest.Comment is `[Required]` since rejections must explain why
- **Approve comment is optional**: Admins can approve without explanation
- **Resubmit has no body**: Simple status reset, no additional input needed
- **MarkAsSent defaults sentDate to UtcNow**: If clerk doesn't specify, uses current time
- **GetPendingReview ordered by CreatedAt ascending**: FIFO review queue (oldest first)
- **No separate AdminAction entry for reject**: The rejection comment is embedded in the StatusChanged timeline entry content

## Deviations from Plan

- **GetPendingReviewAsync signature simplified**: Plan specified `(int page, int pageSize, string userId)` but userId was not needed as a parameter since confidentiality filtering uses HttpContext internally. Changed to `(int page, int pageSize)`.

## Issues Encountered

None.

## Next Phase Readiness

Plan 05-02 (admin approval flow UI / review queue page) can proceed. All backend endpoints are in place and tested via build. The pending-review endpoint provides the data source for the admin review queue page.
