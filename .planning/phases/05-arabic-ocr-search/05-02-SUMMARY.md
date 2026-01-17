---
phase: 05-arabic-ocr-search
plan: 02
subsystem: text-extraction
tags: [pdf, ocr, extraction, background-processing]

# Dependency graph
requires:
  - phase: 05-01
    provides: IOcrService for OCR fallback
provides:
  - ITextExtractionService interface
  - TextExtractionService with PDF/OCR coordination
  - DocumentTextExtractor for background extraction
  - OcrStatus enum for tracking
affects: [05-03-search]

# Tech tracking
tech-stack:
  added: [PdfPig 0.1.13]
  patterns:
    - "Native PDF extraction with OCR fallback"
    - "Background fire-and-forget extraction"

key-files:
  created:
    - src/EcsFileNet.Desktop/Services/ITextExtractionService.cs
    - src/EcsFileNet.Desktop/Services/TextExtractionService.cs
    - src/EcsFileNet.Desktop/Services/DocumentTextExtractor.cs
    - src/EcsFileNet.Desktop/Data/Migrations/20260117223512_AddOcrStatus.cs
    - tests/EcsFileNet.Desktop.Tests/Services/TextExtractionServiceTests.cs
  modified:
    - src/EcsFileNet.Desktop/EcsFileNet.Desktop.csproj
    - src/EcsFileNet.Desktop/App.axaml.cs
    - src/EcsFileNet.Desktop/Models/Document.cs
    - src/EcsFileNet.Desktop/Services/DocumentService.cs
    - src/EcsFileNet.Desktop/Migrations/EcsFileNetDbContextModelSnapshot.cs

key-decisions:
  - Use PdfPig for native PDF text extraction (no external dependencies)
  - OCR fallback triggers when native extraction yields <50 characters
  - Fire-and-forget pattern for background extraction to avoid blocking UI
  - OcrStatus enum added to track extraction state per document
  - IServiceScopeFactory used to create scoped DbContext in background tasks

patterns-established:
  - Background extraction with fire-and-forget Task.Run pattern
  - Scoped service resolution in background tasks via IServiceScopeFactory
  - Status tracking through enum state machine (Pending -> Processing -> Completed/Failed/NotApplicable)
  - Extraction triggered after version save in AddVersionInternalAsync

issues-created: []

# Metrics
duration: 25min
completed: 2026-01-17
---

# Plan 05-02: Text Extraction Pipeline Summary

Successfully implemented a complete text extraction pipeline that coordinates native PDF text extraction with OCR fallback. The pipeline automatically extracts searchable text from uploaded documents in the background without blocking the UI.

## Architecture Overview

1. **ITextExtractionService**: Interface defining text extraction contract
2. **TextExtractionService**: Coordinates PDF (PdfPig) and OCR extraction
3. **DocumentTextExtractor**: Background worker that updates Document.Content
4. **OcrStatus**: Enum tracking extraction progress (Pending/Processing/Completed/Failed/NotApplicable)

## Extraction Flow

1. User uploads document via `CreateAsync` or `AddVersionAsync`
2. `DocumentService` triggers background extraction via `TriggerBackgroundTextExtraction`
3. Background task creates new scope and resolves `DocumentTextExtractor`
4. `DocumentTextExtractor` sets `OcrStatus = Processing` and extracts text
5. For PDFs: tries native extraction first, falls back to OCR if <50 chars
6. For images: uses OCR directly
7. Updates `Document.Content` and `OcrStatus` based on result

## Task Commits

1. Task 1: Add PdfPig NuGet package - `f4a1896` (chore)
2. Task 2: Create ITextExtractionService interface - `9944681` (feat)
3. Task 3: Create TextExtractionService implementation - `a963c60` (feat)
4. Task 4: Register TextExtractionService in DI - `7d4c2c2` (chore)
5. Task 5: Create DocumentTextExtractor background worker - `92226b7` (feat)
6. Task 6: Update DocumentService to trigger text extraction - `8557052` (feat)
7. Task 7: Update CreateAsync to extract initial file - (included in Task 6, calls AddVersionInternalAsync)
8. Task 8: Add IServiceScopeFactory to DocumentService - `c370983` (refactor)
9. Task 9: Register DocumentTextExtractor in DI - `6da777e` (chore)
10. Task 10: Create OcrStatus extraction tracking - `f718946` (feat)
11. Task 11: Create migration for OcrStatus - `186845c` (chore)
12. Task 12: Verify integration (build/test) - `824bc4e` (test)

## Verification

- [x] dotnet build succeeds
- [x] dotnet test passes (22 passed, 1 skipped)
- [x] Migration created for OcrStatus
- [x] PdfPig package added and restores
- [x] TextExtractionService correctly extracts text from PDFs
- [x] TextExtractionService falls back to OCR for scanned PDFs
- [x] Background extraction doesn't block UI
- [x] OcrStatus reflects extraction state

## Notes

- Task 7 (Update CreateAsync) was effectively completed by Task 6 since `CreateAsync` calls `AddVersionInternalAsync` which now triggers extraction
- The extraction pipeline is now ready for search integration in Plan 05-03
