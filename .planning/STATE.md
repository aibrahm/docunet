# Project State

## Project Reference

See: .planning/PROJECT.md (updated 2026-03-06)

**Core value:** Enable clerks to register, track, and route government correspondence reliably — with barcode stamping, admin review workflows, conversation threading, deadline tracking, and full audit trails
**Current focus:** Phase 6 — Topics & Links (complete)

## Current Position

Phase: 6 of 10 (Topics & Links)
Plan: 3 of 3 in current phase
Status: Phase complete
Last activity: 2026-03-08 — Phase 6 complete (3 plans: 06-01 sequential, 06-02+06-03 parallel)

Progress: ██████████░░░ 64%

## Performance Metrics

**Velocity:**
- Total plans completed: 16
- Average duration: ~10 min
- Total execution time: ~154 min

**By Phase:**

| Phase | Plans | Total | Avg/Plan |
|-------|-------|-------|----------|
| 1. Cleanup & Foundation | 3/3 | ~15 min | ~5 min |
| 2. Authentication & Authorization | 2/2 | ~10 min | ~5 min |
| 3. Document Registration | 3/3 | ~7 min | ~2 min |
| 4. PDF Operations | 3/3 | ~13 min | ~4 min |
| 5. Document Workflow | 2/2 | ~44 min | ~22 min |
| 6. Topics & Links | 3/3 | ~57 min | ~19 min |

**Recent Trend:**
- Last 5 plans: 05-01, 05-02, 06-01, 06-02, 06-03
- Trend: Stable (parallel execution for Wave 2)

## Accumulated Context

### Decisions

- Blazor Server replaces Avalonia desktop
- SQLite with WAL mode replaces SQL Server
- ASP.NET Identity with cookie auth replaces Windows auth
- ApplicationUser in Server project (not Shared) to avoid Identity deps in Shared
- Login page uses static SSR with form POST (avoids Blazor interactive + HttpContext issue)
- Relaxed password policy (4-char min, no complexity) for government office LAN
- Default admin: admin/admin with both Admin + Clerk roles
- Confidentiality: Admin sees all levels, Clerk sees Public/Internal only

### Phase 1 Results

- Desktop removed from solution, domain models rewritten, Blazor shell working
- Server builds with 0 errors, 0 warnings

### Phase 2 Results

- ASP.NET Identity with cookie auth (8-hour expiry)
- Login/logout pages, AuthorizeRouteView protecting all routes
- Admin/Clerk roles seeded, default admin user created
- User management page at /users (admin-only)
- ConfidentialityService for document query filtering
- Controllers have [Authorize] attributes

### Phase 3 Results

- DocumentService with CRUD, ref# generation (Arabic suffixes), barcode string, deadline calc
- BarcodeService generating Code 128 PNG images via ZXing.SkiaSharp
- DocumentsController with create/get/list/delete/barcode-image endpoints
- Registration form at /documents/register with direction-aware fields, file upload
- Document list at /documents with table/card view toggle, pagination, direction filter
- Document detail at /documents/{id} with full metadata, barcode image, timeline, versions

### Phase 4 Results

- PDF.js 4.x viewer integrated via JS interop module (ES modules)
- File download endpoint with inline/attachment modes
- PDFSharp 6.x for server-side PDF manipulation
- PdfService: barcode stamping at percentage coordinates, page 1 replacement (PDF or image), page 1 extraction
- Interactive barcode drag-to-place overlay on PDF viewer (mouse + touch)
- AddVersionAsync for document file versioning
- Re-scan upload replaces page 1 after admin signs
- Print page 1 opens extracted page in new tab
- Full incoming workflow: register → upload → view → stamp barcode → print → re-scan

### Phase 5 Results

- Outgoing registration file-optional (drafts = metadata only, file uploaded after approval)
- Workflow service methods: ApproveAsync, RejectAsync, ResubmitAsync, MarkAsSentAsync, GetPendingReviewAsync
- Status transitions: Draft → Approved → Sent, with rejection loop (Draft/Approved → Rejected → Draft)
- Admin review queue at /admin/review with FIFO ordering and nav badge
- Document detail page: approve/reject buttons (Admin), resubmit (Clerk), file upload + mark-as-sent form
- Color-coded status badges, enhanced timeline with OldValue → NewValue display
- All workflow actions create audit trail TimelineEntries

### Phase 6 Results

- TopicService with CRUD, auto-creation from document subject, document tagging/untagging
- Topics auto-created when documents registered (from subject text, reuses existing if name matches)
- TopicsController with 8 REST endpoints (list, get, create, update, delete, topic documents, tag, untag)
- DocumentLinkService: Response To (single, auto-threads into target's topic) and References (multiple, bidirectional)
- 6 linking API endpoints on DocumentsController (set/clear response-to, add/remove reference, get references, search for linking)
- Document detail page: Links & References card (response-to, responses, references with search+CRUD), Topics card (primary + tags)
- Topic list page at /topics with search, pagination, inline CRUD (admin-only create/edit/delete)
- Topic detail page at /topics/{id} with chronological document timeline, response chain indicators, direction badges
- Nav menu: Topics link added for all authenticated users

### Deferred Issues

None yet.

### Blockers/Concerns

None yet.

## Session Continuity

Last session: 2026-03-08
Stopped at: Phase 6 complete, ready for Phase 7
Resume file: None
