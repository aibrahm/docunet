---
phase: 04-pdf-operations
plan: 03
subsystem: page1-replacement
tags: [pdf, page-replacement, print, re-scan, pdfsharp, blazor, upload]
requires: [04-02]
provides: [page1-replacement, page1-extraction, print-page1, incoming-workflow-complete]
affects: [DocumentDetail.razor, DocumentsController.cs, pdf-viewer.js, IPdfService.cs, PdfService.cs]
tech-stack: [PDFSharp 6.2.4, PDF.js, Blazor Server, IJSRuntime, InputFile]
key-files:
  - src/EcsFileNet.Server/Services/IPdfService.cs
  - src/EcsFileNet.Server/Services/PdfService.cs
  - src/EcsFileNet.Server/Controllers/DocumentsController.cs
  - src/EcsFileNet.Server/Components/Pages/DocumentDetail.razor
  - src/EcsFileNet.Server/wwwroot/js/pdf-viewer.js
key-decisions:
  - Image-to-PDF conversion for non-PDF uploads (JPEG/PNG drawn to match original page 1 dimensions)
  - PDFSharp page replacement via RemoveAt(0) + Insert(0, importedPage) pattern
  - Action toolbar with workflow-ordered buttons (Download, Print, Stamp, Replace)
  - Replace Page 1 button only visible after BarcodeStamped timeline entry exists
  - Print page 1 opens extracted single-page PDF in new browser tab with auto-print
  - 50 MB max upload size for scanned pages
duration: ~8 minutes
completed: 2026-03-07
---

## Performance

All 2 tasks completed successfully. Build passes with 0 errors and 0 warnings.

## Accomplishments

1. **ReplacePageOneAsync** -- Added to IPdfService/PdfService. Accepts a PDF or image (JPEG/PNG), replaces page 1 of the original document. For images, creates a temporary PDF page matching original page 1 dimensions, draws the image to fill, then imports the page. Uses RemoveAt(0) + Insert(0) for clean page swap.

2. **ExtractPageOneAsync** -- Added to IPdfService/PdfService. Extracts page 1 from any PDF as a separate single-page PDF document.

3. **API endpoints** -- Added POST /api/documents/{id}/replace-page1 (accepts IFormFile upload) and GET /api/documents/{id}/page1 (returns page 1 as inline PDF). Both include proper error handling and timeline entries.

4. **Action toolbar** -- Reorganized document detail UI with a dedicated actions card containing Download, Print Page 1, Stamp Barcode, and Replace Page 1 buttons in logical workflow order. Buttons are conditionally visible based on workflow state.

5. **Replace Page 1 UI** -- Collapsible upload panel with InputFile component accepting PDF, JPEG, PNG, TIFF. Shows loading spinner during processing, auto-refreshes PDF viewer and timeline after successful replacement.

6. **Print Page 1** -- JS interop function opens extracted page 1 in new browser tab and triggers print dialog. Records PagePrinted timeline entry.

## Task Commits

| # | Task | Commit |
|---|------|--------|
| 1 | Add page 1 replacement and extraction to PdfService and API | `9a8f644` |
| 2 | Add re-scan upload UI and print page 1 to DocumentDetail | `4b8838c` |

## Files Created/Modified

**Modified:**
- `src/EcsFileNet.Server/Services/IPdfService.cs` -- added ReplacePageOneAsync, ExtractPageOneAsync
- `src/EcsFileNet.Server/Services/PdfService.cs` -- implemented both new methods with image-to-PDF conversion
- `src/EcsFileNet.Server/Controllers/DocumentsController.cs` -- added replace-page1 and page1 endpoints
- `src/EcsFileNet.Server/Components/Pages/DocumentDetail.razor` -- added action toolbar, replace page 1 upload panel, print page 1 button
- `src/EcsFileNet.Server/wwwroot/js/pdf-viewer.js` -- added printPage1 JS interop function

## Decisions Made

- Used PDFSharp's Import mode (not ReadOnly which is obsolete) for reading original PDF dimensions during image conversion
- 50 MB max file size for scanned page uploads (generous for high-resolution scans)
- Print Page 1 uses window.open + setTimeout print approach for browser compatibility
- Reused existing _stampMessage/_stampSuccess pattern for all action feedback messages (single alert area)

## Deviations from Plan

- **Consolidated warning fix:** The plan did not mention fixing the PdfDocumentOpenMode.ReadOnly deprecation warning, but it was introduced by the new code and immediately fixed (auto-fix per Rule 1).

## Issues Encountered

None.

## Next Phase Readiness

Phase 4 (PDF Operations) is now complete. The full incoming document workflow is functional:
- **Register** document with metadata
- **Upload** PDF file
- **View** PDF in browser with PDF.js
- **Stamp barcode** with drag-to-place overlay
- **Print page 1** for admin signing
- **Replace page 1** with re-scanned signed version

Ready for **Phase 5 (Workflow)** which will add status transitions, admin actions, and document routing.
