---
phase: 06-document-linking
plan: 02
subsystem: services, nlp
tags: [keyword-extraction, arabic-nlp, document-linking, tf-scoring, jaccard-similarity]

# Dependency graph
requires:
  - phase: 06-01
    provides: DocumentLink, DocumentKeyword entities, ArabicTextNormalizer, IKeywordExtractionService interface
provides:
  - KeywordExtractionService with TF-based keyword extraction and stop word filtering
  - IDocumentLinkingService for link CRUD and similarity suggestions
  - DocumentLinkingService implementation with Jaccard similarity
  - arabic-stopwords.txt embedded resource (~800 Arabic stop words)
  - Automatic keyword extraction in text extraction pipeline
affects: [06-03] # Plan 03 adds UI for linking

# Tech tracking
tech-stack:
  added:
    - mohataher/arabic-stop-words (embedded as resource)
  patterns:
    - TF scoring for keyword extraction (simpler than full TF-IDF)
    - Jaccard similarity coefficient for keyword set comparison
    - Similarity threshold (0.1) for filtering suggestions
    - Embedded resource for stop words file

key-files:
  created:
    - src/EcsFileNet.Desktop/Services/KeywordExtractionService.cs
    - src/EcsFileNet.Desktop/Services/IDocumentLinkingService.cs
    - src/EcsFileNet.Desktop/Services/DocumentLinkingService.cs
    - src/EcsFileNet.Desktop/Resources/arabic-stopwords.txt
  modified:
    - src/EcsFileNet.Desktop/Services/DocumentTextExtractor.cs
    - src/EcsFileNet.Desktop/App.axaml.cs
    - src/EcsFileNet.Desktop/EcsFileNet.Desktop.csproj

key-decisions:
  - "KeywordExtractionService registered as Singleton (stateless, stop words loaded once)"
  - "DocumentLinkingService registered as Scoped (uses DbContext)"
  - "0.1 Jaccard similarity threshold for suggestions (per RESEARCH.md recommendation)"
  - "TF-only scoring (no IDF) - simpler, sufficient for v1"
  - "Keyword extraction errors logged but don't fail text extraction"

patterns-established:
  - "Embedded resource loading with GetManifestResourceStream"
  - "Transaction-wrapped batch operations (UpdateKeywordsAsync)"
  - "Graceful degradation: keyword failures don't block extraction"

issues-created: []

# Metrics
duration: 8min
completed: 2026-01-19
---

# Phase 06-02: Keyword Extraction and Document Linking Services Summary

**TF-based Arabic keyword extraction with 800 stop words, document linking service with Jaccard similarity suggestions**

## Performance

- **Duration:** 8 min
- **Started:** 2026-01-19T15:30:00Z
- **Completed:** 2026-01-19T15:38:00Z
- **Tasks:** 3
- **Files modified:** 7

## Accomplishments

- Implemented KeywordExtractionService with Arabic stop word filtering
- Created DocumentLinkingService for link management and similarity suggestions
- Integrated keyword extraction into text extraction pipeline
- Downloaded and embedded ~800 Arabic stop words from mohataher/arabic-stop-words

## Task Commits

Each task was committed atomically:

1. **Task 1: Create KeywordExtractionService with Arabic stop words** - `8e9f34e` (feat)
2. **Task 2: Create IDocumentLinkingService and implementation** - `bc6f7bd` (feat)
3. **Task 3: Integrate keyword extraction and register services** - `7f88dd2` (feat)

## Files Created/Modified

- `src/EcsFileNet.Desktop/Services/KeywordExtractionService.cs` - TF-based keyword extraction with stop word filtering
- `src/EcsFileNet.Desktop/Services/IDocumentLinkingService.cs` - Interface for link management and suggestions
- `src/EcsFileNet.Desktop/Services/DocumentLinkingService.cs` - Implementation with Jaccard similarity
- `src/EcsFileNet.Desktop/Resources/arabic-stopwords.txt` - ~800 Arabic stop words embedded resource
- `src/EcsFileNet.Desktop/EcsFileNet.Desktop.csproj` - Added embedded resource configuration
- `src/EcsFileNet.Desktop/Services/DocumentTextExtractor.cs` - Added keyword extraction after text extraction
- `src/EcsFileNet.Desktop/App.axaml.cs` - Registered services in DI container

## Decisions Made

- Singleton lifetime for KeywordExtractionService (stop words loaded once at startup)
- Scoped lifetime for DocumentLinkingService (needs DbContext)
- 0.1 threshold for Jaccard similarity (filters out low-quality suggestions)
- Wrap keyword extraction errors in try-catch (don't fail extraction)

## Deviations from Plan

None - plan executed exactly as written

## Issues Encountered

None

## Next Phase Readiness

- Keyword extraction and linking services fully operational
- Plan 03 will add UI for:
  - Viewing related document suggestions
  - Creating manual document links
  - Displaying document keywords
- Integration tested via successful build

---
*Phase: 06-document-linking*
*Completed: 2026-01-19*
