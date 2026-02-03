# Project State

## Project Reference

See: .planning/PROJECT.md (updated 2026-01-16)

**Core value:** Enable staff to find any document instantly, route correspondence reliably, and track approval status transparently
**Current focus:** Phase 11 complete — Ready for Phase 12 (Document Viewer)

## Current Position

Phase: 11 of 17 (Barcode System - COMPLETE)
Plan: 4 of 4 in current phase
Status: Complete
Last activity: 2026-02-02 — Completed Phase 11 via parallel execution (4 plans)

Progress: ███████░░░ 65%

## Performance Metrics

**Velocity:**
- Total plans completed: 32
- Average duration: 7 min
- Total execution time: 203 min

**By Phase:**

| Phase | Plans | Total | Avg/Plan |
|-------|-------|-------|----------|
| 1. Foundation | 2 | 20 min | 10 min |
| 2. Database & Storage | 2 | 23 min | 11.5 min |
| 3. Authentication | 2 | 15 min | 7.5 min |
| 4. Document Core | 3 | 15 min | 5 min |
| 5. Arabic OCR & Search | 3 | 15 min | 5 min |
| 6. Document Linking | 3 | 15 min | 5 min |
| 7. Server API | 4 | 28 min | 7 min |
| 8. Extended Metadata | 3 | 32 min | 11 min |
| 9. Workflow Engine | 4 | 20 min | 5 min |
| 10. Scanner Integration | 4 | 20 min | 5 min |
| 11. Barcode System | 4 | 20 min | 5 min |

**Recent Trend:**
- Last 5 plans: 10-04 (5m), 11-01 (5m), 11-02 (5m), 11-03 (5m), 11-04 (15m)
- Trend: Parallel execution via subagents efficient

## Accumulated Context

### Decisions

Decisions are logged in PROJECT.md Key Decisions table.
Recent decisions affecting current work:

- Cross-platform development with Avalonia UI (Mac dev, Windows deploy)
- SQL Server in Docker for Mac development
- 17-phase comprehensive roadmap (expanded with PRD + Server API)
- .NET 8 (LTS) instead of .NET 10 (template default)
- CommunityToolkit.Mvvm for MVVM pattern
- Grid-based sidebar navigation with ContentControl view switching
- EF Core 8.0.11 for database access
- ServiceLocator pattern for ViewModel DI access
- File storage with configurable BasePath for production network shares
- IAuthenticationService abstraction for cross-platform auth
- Platform-aware DI: WindowsAuth on Windows, DevAuth on Mac/Linux
- Config-driven UseDevAuth flag for testing on Windows
- TesseractOCR 5.5.1 (Sicos1977 fork) for Arabic/English OCR
- Magick.NET for image preprocessing (deskew, threshold, despeckle)
- PdfPig for native PDF text extraction with OCR fallback
- SQL Server Full-Text Search with FREETEXT and Arabic LCID 1025
- Fire-and-forget background extraction pattern (non-blocking UI)
- TF-based keyword extraction (simpler than TF-IDF, sufficient for v1)
- Jaccard similarity with 0.1 threshold for document suggestions
- Arabic stop words from mohataher/arabic-stop-words (~800 words)
- Self-referencing DocumentLink entity for many-to-many document relationships
- API-based architecture for security (files not on network share)
- Cloudflare Tunnel for remote/mobile access without exposing ports
- Expander UI pattern for optional form sections (Classification, Dates, etc.)
- Badge row for quick classification visibility (DocumentType, Urgency, Confidentiality)
- Computed ViewModel properties for IsOverdue/HasFollowUp warnings
- WorkflowStage enum with 10 stages (Draft → PendingReview → UnderReview → PendingApproval → Approved → PendingInstructions → InExecution → Completed → Archived, plus Rejected)
- Static AllowedTransitions dictionary for workflow state machine validation
- WorkflowAssignment entity tracks document assignments with IsActive flag
- WorkflowTransition entity records full audit trail of stage changes
- DeadlineService queries overdue, due-soon, and follow-up documents
- Dashboard shows summary cards (Overdue/DueSoon/FollowUp/MyTasks) on startup
- NTwain 3.7.2 for Windows TWAIN scanner integration
- IScannerService abstraction with TwainScannerService (Windows) and FallbackScannerService (Mac/Linux file picker)
- Platform-aware scanner DI registration following auth service pattern
- Single scanned page creates single document; multiple pages create document with attachments
- Drag-drop file import to DocumentsView with visual drop overlay
- ZXing.Net.Bindings.SkiaSharp for cross-platform barcode generation (Code 128)
- Barcode format: ECS-YYYY-NNNNNN (year-prefixed, zero-padded sequence)
- Save-to-file for barcode label printing (native printing deferred)

### Deferred Issues

None yet.

### Blockers/Concerns

None yet.

## Session Continuity

Last session: 2026-02-02
Stopped at: Completed Phase 11 (Barcode System) via parallel subagent execution
Resume file: None
Next up: Plan Phase 12 (Document Viewer)
