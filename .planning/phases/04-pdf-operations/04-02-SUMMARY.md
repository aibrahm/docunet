---
phase: 04-pdf-operations
plan: 02
subsystem: barcode-stamp
tags: [pdf, barcode, pdfsharp, drag-drop, blazor, interop]
requires: [04-01]
provides: [barcode-stamp-api, barcode-drag-to-place, pdf-version-management]
affects: [DocumentDetail.razor, DocumentsController.cs, pdf-viewer.js, DocumentService.cs]
tech-stack: [PDFSharp 6.2.4, PDF.js, Blazor Server, IJSRuntime]
key-files:
  - src/EcsFileNet.Server/Services/IPdfService.cs
  - src/EcsFileNet.Server/Services/PdfService.cs
  - src/EcsFileNet.Server/Controllers/DocumentsController.cs
  - src/EcsFileNet.Server/Components/Pages/DocumentDetail.razor
  - src/EcsFileNet.Server/wwwroot/js/pdf-viewer.js
  - src/EcsFileNet.Server/Services/IDocumentService.cs
  - src/EcsFileNet.Server/Services/DocumentService.cs
key-decisions:
  - PDFSharp 6.2.4 for server-side PDF manipulation (no native dependencies)
  - Coordinates passed as percentages (0-1 range) between JS overlay and PDF stamping
  - Direct service injection in Blazor Server component instead of HTTP round-trip
  - Barcode overlay constrained to page 1 canvas boundaries with mouse and touch support
  - Timeline entry (BarcodeStamped) controls stamp button visibility
duration: ~12 minutes
completed: 2026-03-07
---

## Performance

All 3 tasks completed successfully. Build passes with 0 errors and 0 warnings.

## Accomplishments

1. **PDFSharp integration** -- Added PDFSharp 6.2.4 NuGet package and created IPdfService/PdfService with StampBarcodeAsync method that stamps a barcode PNG image onto page 1 of a PDF at percentage-based coordinates.

2. **Barcode stamp API endpoint** -- Added POST /api/documents/{id}/stamp-barcode endpoint accepting xPercent, yPercent, widthPercent, heightPercent coordinates. Generates barcode image, stamps it on the latest PDF version, saves as a new version, and records a BarcodeStamped timeline entry.

3. **AddVersionAsync** -- Added AddVersionAsync to IDocumentService/DocumentService for creating new document file versions with auto-incrementing version numbers.

4. **Drag-to-place JS overlay** -- Extended pdf-viewer.js with enableBarcodeStamp, getBarcodePosition, and disableBarcodeStamp functions. The overlay is a draggable barcode image positioned over the page 1 canvas with mouse and touch support, constrained to canvas boundaries.

5. **Blazor UI integration** -- Updated DocumentDetail.razor with "Stamp Barcode" button (hidden after stamping), confirm/cancel flow, success/error alerts, and automatic PDF viewer refresh after stamping. Uses direct service injection for performance.

## Task Commits

| # | Task | Commit |
|---|------|--------|
| 1 | Add PDFSharp and create PdfService with barcode stamp method | `ba82d04` |
| 2 | Add barcode-stamp API endpoint and AddVersionAsync to DocumentService | `7547a0f` |
| 3 | Create barcode drag-to-place JS overlay and Blazor UI | `5876519` |

## Files Created/Modified

**Created:**
- `src/EcsFileNet.Server/Services/IPdfService.cs`
- `src/EcsFileNet.Server/Services/PdfService.cs`

**Modified:**
- `src/EcsFileNet.Server/EcsFileNet.Server.csproj` -- added PDFsharp 6.2.4 package
- `src/EcsFileNet.Server/Program.cs` -- registered IPdfService/PdfService as scoped
- `src/EcsFileNet.Server/Services/IDocumentService.cs` -- added AddVersionAsync
- `src/EcsFileNet.Server/Services/DocumentService.cs` -- implemented AddVersionAsync
- `src/EcsFileNet.Server/Controllers/DocumentsController.cs` -- added IPdfService injection, stamp-barcode endpoint, StampBarcodeRequest DTO
- `src/EcsFileNet.Server/wwwroot/js/pdf-viewer.js` -- added barcode drag-to-place overlay functions
- `src/EcsFileNet.Server/Components/Pages/DocumentDetail.razor` -- added stamp barcode UI flow with service injections

## Decisions Made

- Used PDFSharp 6.2.4 (latest stable, .NET 6+ compatible, no native dependencies)
- Percentage-based coordinates (0-1 range) for clean mapping between screen pixels and PDF points
- Direct Blazor Server service injection (IPdfService, IBarcodeService, IFileStorageService, DbContext) instead of HTTP round-trip for the stamp workflow
- Injected IHttpContextAccessor to get the current username in Blazor Server interactive mode
- Default barcode overlay position: top-right (70% x, 3% y) at 25% page width -- matches typical incoming document barcode placement

## Deviations from Plan

- **DbContext injection approach:** The plan suggested using HttpContext.RequestServices to get DbContext for timeline entries. In Blazor Server interactive mode, HttpContext is not available. Injected EcsFileNetDbContext and IHttpContextAccessor directly instead. This is functionally equivalent and more correct for Blazor Server.

## Issues Encountered

None.

## Next Phase Readiness

The barcode drag-to-place workflow is complete and ready for:
- **04-03 (Page replacement)** -- AddVersionAsync is reusable for re-scan upload workflows
- **Phase 5 (Workflow)** -- BarcodeStamped timeline entry provides workflow state signal
