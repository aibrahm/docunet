---
phase: 06-document-linking
plan: 01
subsystem: database, services
tags: [ef-core, arabic-nlp, text-normalization, document-links, keywords]

# Dependency graph
requires:
  - phase: 05-arabic-ocr-search
    provides: Document entity with OCR text Content field, SQL Server FTS
provides:
  - DocumentLink entity for many-to-many document relationships
  - DocumentKeyword entity for extracted keywords with TF scores
  - LinkType enum (Related, Reference, Supersedes, Attachment)
  - ArabicTextNormalizer for consistent Arabic text preprocessing
  - IKeywordExtractionService interface for keyword extraction
  - AddDocumentLinking migration
affects: [06-02, 06-03] # Plan 02 implements keyword extraction service, Plan 03 adds UI

# Tech tracking
tech-stack:
  added: []
  patterns:
    - Arabic text normalization (Alif variants, Taa Marbuta, diacritics removal)
    - Many-to-many self-referencing relationships with EF Core
    - Composite unique indexes for preventing duplicate links/keywords

key-files:
  created:
    - src/EcsFileNet.Desktop/Models/DocumentLink.cs
    - src/EcsFileNet.Desktop/Models/DocumentKeyword.cs
    - src/EcsFileNet.Desktop/Models/LinkType.cs
    - src/EcsFileNet.Desktop/Services/ArabicTextNormalizer.cs
    - src/EcsFileNet.Desktop/Services/IKeywordExtractionService.cs
    - src/EcsFileNet.Desktop/Data/Migrations/20260119200141_AddDocumentLinking.cs
  modified:
    - src/EcsFileNet.Desktop/Models/Document.cs
    - src/EcsFileNet.Desktop/Data/EcsFileNetDbContext.cs

key-decisions:
  - "Used C# 12 GeneratedRegex for compiled regex patterns in normalizer"
  - "Cascade delete for OutgoingLinks and Keywords, Restrict for IncomingLinks"
  - "Unique composite index on (DocumentId, Keyword) to prevent duplicates"

patterns-established:
  - "Arabic normalization: remove diacritics, normalize Alif/Taa/Hamza variants"
  - "Document relationships: self-referencing via separate link table (not parent-child)"

issues-created: []

# Metrics
duration: 8min
completed: 2026-01-19
---

# Phase 06-01: Document Linking Data Infrastructure Summary

**DocumentLink and DocumentKeyword entities with EF Core configuration, Arabic text normalizer, and keyword extraction interface**

## Performance

- **Duration:** 8 min
- **Started:** 2026-01-19T15:00:00Z
- **Completed:** 2026-01-19T15:08:00Z
- **Tasks:** 3
- **Files modified:** 8

## Accomplishments

- Created DocumentLink entity for many-to-many document relationships with similarity scoring
- Created DocumentKeyword entity for storing extracted keywords with TF scores
- Implemented ArabicTextNormalizer with comprehensive character variant handling
- Configured EF Core with proper indexes and delete behaviors
- Generated migration for new tables

## Task Commits

Each task was committed atomically:

1. **Task 1: Create DocumentLink and DocumentKeyword models** - `1758da1` (feat)
2. **Task 2: Configure EF Core and create migration** - `73e5bdb` (feat)
3. **Task 3: Create ArabicTextNormalizer and IKeywordExtractionService** - `52b6bb8` (feat)

## Files Created/Modified

- `src/EcsFileNet.Desktop/Models/LinkType.cs` - Enum for document link types
- `src/EcsFileNet.Desktop/Models/DocumentLink.cs` - Many-to-many link entity
- `src/EcsFileNet.Desktop/Models/DocumentKeyword.cs` - Extracted keyword entity
- `src/EcsFileNet.Desktop/Models/Document.cs` - Added OutgoingLinks, IncomingLinks, Keywords navigation properties
- `src/EcsFileNet.Desktop/Data/EcsFileNetDbContext.cs` - DbSets and entity configuration
- `src/EcsFileNet.Desktop/Data/Migrations/20260119200141_AddDocumentLinking.cs` - Migration
- `src/EcsFileNet.Desktop/Services/ArabicTextNormalizer.cs` - Arabic text normalization utility
- `src/EcsFileNet.Desktop/Services/IKeywordExtractionService.cs` - Interface and KeywordScore record

## Decisions Made

- Used C# 12 source-generated regex for ArabicTextNormalizer (better performance)
- Cascade delete on OutgoingLinks (when source deleted, links removed)
- Restrict delete on IncomingLinks (can't delete target if referenced)
- Identity column for DocumentKeyword.Id for simpler auto-increment

## Deviations from Plan

None - plan executed exactly as written

## Issues Encountered

None

## Next Phase Readiness

- Data infrastructure complete for document linking feature
- Plan 02 will implement KeywordExtractionService with Arabic stop words
- Plan 03 will add UI for linking documents and viewing suggestions

---
*Phase: 06-document-linking*
*Completed: 2026-01-19*
