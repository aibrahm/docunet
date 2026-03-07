---
phase: 04-pdf-operations
plan: 01
subsystem: pdf-viewer
tags: [pdf, viewer, pdfjs, blazor, interop]
requires: [03-document-registration]
provides: [inline-pdf-viewer, file-download-api]
affects: [DocumentDetail.razor, DocumentsController.cs]
tech-stack: [PDF.js 4.9.155, Blazor Server, IJSRuntime]
key-files:
  - src/EcsFileNet.Server/wwwroot/lib/pdfjs/pdf.min.mjs
  - src/EcsFileNet.Server/wwwroot/lib/pdfjs/pdf.worker.min.mjs
  - src/EcsFileNet.Server/wwwroot/js/pdf-viewer.js
  - src/EcsFileNet.Server/Controllers/DocumentsController.cs
  - src/EcsFileNet.Server/Components/Pages/DocumentDetail.razor
key-decisions:
  - PDF.js 4.9.155 from cdnjs, served locally (no CDN dependency at runtime)
  - ES module format for JS interop (import/export, not window globals)
  - All pages rendered at once (canvas per page) in scrollable container
  - 1.5x scale for readability
  - File endpoint serves inline by default, download with ?download=true
duration: ~15 minutes
completed: 2026-03-07
---

## Performance

Both tasks completed successfully. Build passes with 0 errors and 0 warnings.

## Accomplishments

1. **PDF.js static files** — Downloaded PDF.js 4.9.155 (pdf.min.mjs + pdf.worker.min.mjs) to wwwroot/lib/pdfjs/ for local serving without internet dependency.

2. **File download API endpoint** — Added `GET /api/documents/{id}/file` with optional `?version=N` and `?download=true` query parameters. Serves latest version by default, streams file inline for PDF.js, or as attachment for download.

3. **PDF viewer JS module** — Rewrote pdf-viewer.js as ES module with `initPdfViewer`, `destroyPdfViewer`, and `getPageCount` exports. Renders all PDF pages into canvas elements with loading spinner and error handling.

4. **Blazor integration** — Added Document Viewer card to DocumentDetail.razor left column with IJSRuntime module import, IAsyncDisposable cleanup, page count badge, and download button.

## Task Commits

| # | Task | Commit |
|---|------|--------|
| 1 | Add PDF.js static files and file download API endpoint | `59a187d` |
| 2 | Create PDF viewer JS interop and Blazor component | `f4b55f2` |

## Files Created/Modified

**Created:**
- `src/EcsFileNet.Server/wwwroot/lib/pdfjs/pdf.min.mjs`
- `src/EcsFileNet.Server/wwwroot/lib/pdfjs/pdf.worker.min.mjs`

**Modified:**
- `src/EcsFileNet.Server/Controllers/DocumentsController.cs` — added IFileStorageService injection + file endpoint
- `src/EcsFileNet.Server/Components/Pages/DocumentDetail.razor` — added PDF viewer card + JS interop lifecycle
- `src/EcsFileNet.Server/wwwroot/js/pdf-viewer.js` — complete rewrite as ES module

## Decisions Made

- Used PDF.js 4.9.155 from cdnjs, stored locally to avoid runtime internet dependency
- ES module import pattern (`import()`) instead of `<script>` tags for cleaner Blazor interop
- Render all pages at once rather than single-page-with-navigation, matching plan spec
- Used `JSDisconnectedException` catch in DisposeAsync to handle Blazor circuit disconnect gracefully

## Deviations from Plan

None. All actions followed the plan exactly.

## Issues Encountered

None.

## Next Phase Readiness

The PDF viewer is ready for the next plans:
- **04-02 (Barcode drag-to-place)** — can build on the pdf-container canvas rendering
- **04-03 (Page replacement)** — file download endpoint supports version parameter for re-scanning workflows
