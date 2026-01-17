---
phase: 05-arabic-ocr-search
plan: 03
subsystem: full-text-search
tags: [search, fts, sql-server, arabic]

# Dependency graph
requires:
  - phase: 05-02
    provides: Document.Content populated with extracted text
provides:
  - ISearchService interface
  - SearchService with FREETEXT queries
  - FTS catalog and index migration
  - Enhanced search UI with result count
  - Content preview in document detail panel
affects: []

# Tech tracking
tech-stack:
  added:
    - Microsoft.EntityFrameworkCore.InMemory (test project)
  patterns:
    - "SQL Server Full-Text Search with FREETEXT"
    - "Arabic language support (LCID 1025)"
    - "Automatic change tracking for FTS index"
    - "Graceful fallback to LIKE queries when FTS unavailable"

key-files:
  created:
    - src/EcsFileNet.Desktop/Data/Migrations/20260117174803_AddFullTextSearch.cs
    - src/EcsFileNet.Desktop/Data/Migrations/20260117174803_AddFullTextSearch.Designer.cs
    - src/EcsFileNet.Desktop/Services/ISearchService.cs
    - src/EcsFileNet.Desktop/Services/SearchService.cs
    - src/EcsFileNet.Desktop/Models/SearchResult.cs
    - tests/EcsFileNet.Desktop.Tests/Services/SearchServiceTests.cs
    - docs/FULL_TEXT_SEARCH.md
  modified:
    - src/EcsFileNet.Desktop/App.axaml.cs
    - src/EcsFileNet.Desktop/Services/DocumentService.cs
    - src/EcsFileNet.Desktop/ViewModels/DocumentsViewModel.cs
    - src/EcsFileNet.Desktop/Views/DocumentsView.axaml
    - tests/EcsFileNet.Desktop.Tests/EcsFileNet.Desktop.Tests.csproj

key-decisions:
  - Use FREETEXT for natural language queries instead of CONTAINS
  - Arabic LCID 1025 for word breaking on Content and Subject columns
  - AUTO change tracking to keep FTS index current
  - Graceful fallback to LIKE queries when FTS catalog is unavailable
  - Show search result count only when searching (not when loading all)
  - Content preview shows max 10 lines with ellipsis truncation

patterns-established:
  - ISearchService abstraction for search operations
  - FTS availability check with fallback behavior
  - In-memory database for unit testing EF Core services
  - Integration tests marked with Skip for CI runs

issues-created: []

# Metrics
duration: 25min
completed: 2026-01-17
---

# Plan 05-03: SQL Server Full-Text Search Summary

Implemented SQL Server Full-Text Search (FTS) for Arabic and English document content search. The search service uses FREETEXT queries with Arabic language support (LCID 1025) and gracefully falls back to LIKE queries when FTS is unavailable.

## Task Commits

1. Task 1: Create Full-Text Catalog Migration - `b390a8b` (chore)
2. Task 2: Create ISearchService Interface - `2da3f65` (feat)
3. Task 3: Create SearchService Implementation - `961c20d` (feat)
4. Task 4: Register SearchService in DI - `4b90e23` (chore)
5. Task 5: Update DocumentService.SearchAsync - `4f4da9e` (feat)
6. Task 6: Add Search Results Preview - `ca8b888` (feat)
7. Task 7: Update DocumentsViewModel for FTS - `83590d8` (feat)
8. Task 8: Update DocumentsView Search UI - `cb49e03` (feat)
9. Task 9: Add Content Preview to Detail Panel - `da2a910` (feat)
10. Task 10: Create SearchService Tests - `8637fac` (test)
11. Task 11: Document FTS Requirements - `9dca9de` (docs)
12. Task 12: Verify End-to-End Search - `ffa19f8` (chore)

## Verification

- [x] dotnet build succeeds (0 warnings, 0 errors)
- [x] dotnet test passes (32 passed, 3 skipped)
- [x] FTS migration created with catalog and index
- [x] SearchService with FREETEXT and LIKE fallback
- [x] UI enhancements with search result count
- [x] Content preview in detail panel

## Architecture

```
ISearchService (interface)
    |
SearchService (FREETEXT queries with fallback)
    |
DocumentService (delegates search to SearchService)
    |
DocumentsViewModel (uses SearchService for FTS)
    |
DocumentsView (enhanced search UI)
```

## FTS Configuration

- **Catalog**: DocumentCatalog
- **Indexed Columns**: Content, Subject
- **Language**: Arabic (LCID 1025)
- **Change Tracking**: AUTO
