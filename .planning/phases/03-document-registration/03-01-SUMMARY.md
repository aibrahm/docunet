# Plan 03-01 Summary: Document Service Layer & API Controller

**Status:** Complete
**Date:** 2026-03-07

## Tasks Completed

### Task 1: DocumentService with CRUD, ref# generation, and deadline calculation
- **Files:** `src/EcsFileNet.Server/Services/IDocumentService.cs`, `src/EcsFileNet.Server/Services/DocumentService.cs`
- **Commit:** `f1601b0`
- IDocumentService interface with Create/Get/List/Update/Delete operations
- Reference number generation with Arabic direction suffixes: `####/و/YYYY` (incoming), `####/ص/YYYY` (outgoing), `####/د/YYYY` (internal)
- Barcode string generation: `ECS-YYYY-NNNNNN` from global sequence number
- Deadline calculation: Normal 7d, Urgent 5d, VeryUrgent 48h, Custom Nd
- Transaction-safe sequence number generation (prevents race conditions)
- Confidentiality filtering via IConfidentialityService on all query operations
- File storage + DocumentVersion creation on upload
- TimelineEntry creation on document registration

### Task 2: BarcodeService, DocumentsController, and service registration
- **Files:** `src/EcsFileNet.Server/Services/IBarcodeService.cs`, `src/EcsFileNet.Server/Services/BarcodeService.cs`, `src/EcsFileNet.Server/Controllers/DocumentsController.cs`, `src/EcsFileNet.Server/Program.cs`
- **Commit:** `133d5eb`
- BarcodeService generates Code 128 barcode PNG images via ZXing.Net + SkiaSharp
- DocumentsController endpoints:
  - `POST /api/documents` — create with multipart form + optional file
  - `GET /api/documents` — paginated list with direction filter
  - `GET /api/documents/{id}` — get by ID
  - `GET /api/documents/barcode/{barcode}` — lookup by barcode
  - `GET /api/documents/ref/{refNumber}` — lookup by reference number
  - `GET /api/documents/{id}/barcode-image` — get barcode PNG
  - `DELETE /api/documents/{id}` — admin only
- Services registered in Program.cs DI: `IDocumentService` (scoped), `IBarcodeService` (singleton)

## Deviations
- None

## Verification
- [x] `dotnet build` succeeds with no errors
- [x] DocumentService handles ref# generation with Arabic direction suffixes
- [x] DocumentService handles barcode generation (ECS-YYYY-NNNNNN format)
- [x] DocumentService calculates deadlines per urgency level
- [x] BarcodeService generates Code 128 PNG images
- [x] DocumentsController has create/get/list/delete endpoints
- [x] Services registered in Program.cs
- [x] ConfidentialityService used in document queries
