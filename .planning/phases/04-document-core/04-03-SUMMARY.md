---
phase: 04-document-core
plan: 03
subsystem: document-ui
tags: [viewmodel, ui, master-detail, datagrid, search, filter]

# Dependency graph
requires:
  - phase: 04-01
    provides: IDocumentService with GetAllAsync, SearchAsync, GetByIdAsync
  - phase: 04-02
    provides: ICategoryService with GetActiveAsync for category filter
provides:
  - DocumentsViewModel with reactive document list and search
  - DocumentDetailViewModel for detail panel display
  - DocumentsView with master-detail DataGrid layout
affects: [05-search, 06-document-create-edit]

# Tech tracking
tech-stack:
  added: []
  patterns:
    - "Master-detail layout: DataGrid on left, detail panel on right"
    - "Reactive search with ObservableCollection"
    - "GridSplitter for resizable columns"
    - "Loading overlay during async operations"

key-files:
  created:
    - src/EcsFileNet.Desktop/ViewModels/DocumentDetailViewModel.cs
  modified:
    - src/EcsFileNet.Desktop/ViewModels/DocumentsViewModel.cs
    - src/EcsFileNet.Desktop/Views/DocumentsView.axaml

key-decisions:
  - "Direct binding to SelectedDocument for detail panel (no separate detail ViewModel instantiation)"
  - "Fire-and-forget async loading in constructor with _ = LoadDocumentsAsync()"
  - "Category filter dropdown bound to active categories only"
  - "Search combines text query and category filter"

patterns-established:
  - "Master-detail pattern: DataGrid for list, Border panel for details"
  - "Loading overlay: Semi-transparent background with centered text"
  - "Search pattern: Text + Category filter combined in SearchAsync"

issues-created: []

# Metrics
duration: 5min
completed: 2026-01-17
---

# Plan 04-03: Document UI Summary

**Implemented Documents UI with master-detail layout, search/filter, and detail panel**

## Performance

- **Duration:** 5 min
- **Started:** 2026-01-17
- **Completed:** 2026-01-17
- **Tasks:** 3
- **Files modified:** 3

## Accomplishments

- Rewrote DocumentsViewModel with full MVVM functionality
- Added reactive ObservableCollection for documents and categories
- Implemented search with text query and category filter
- Created DocumentDetailViewModel for detailed document display
- Built master-detail layout with DataGrid and detail panel
- Added loading overlay for async operations
- Detail panel shows metadata, version history, and attachments

## Task Commits

Each task was committed atomically:

1. **Task 1: Implement DocumentsViewModel with list and search** - `671dce5` (feat)
2. **Task 2: Create DocumentDetailViewModel for detail panel** - `115ef2b` (feat)
3. **Task 3: Update DocumentsView with DataGrid and detail panel** - `ba532b6` (feat)

## Files Created/Modified

**Created:**
- `src/EcsFileNet.Desktop/ViewModels/DocumentDetailViewModel.cs` - Detail panel ViewModel

**Modified:**
- `src/EcsFileNet.Desktop/ViewModels/DocumentsViewModel.cs` - Full ViewModel implementation
- `src/EcsFileNet.Desktop/Views/DocumentsView.axaml` - Master-detail layout

## UI Components

### Search Bar
- TextBox for search query with watermark
- ComboBox for category filter (active categories)
- Search button triggers SearchAsync
- Refresh button reloads all documents

### DataGrid Columns
| Column | Binding | Width |
|--------|---------|-------|
| Reference | ReferenceNumber | 100 |
| Subject | Subject | * (flex) |
| Sender | Sender | 150 |
| Category | Category.Name | 120 |
| Status | Status | 80 |
| Date | ReceivedDate (yyyy-MM-dd) | 100 |

### Detail Panel
Shows when document is selected:
- Reference number
- Subject (with text wrapping)
- Sender
- Category name
- Status
- Received date
- Version history (v{number} - {filename})
- Attachments list

### Loading Overlay
- Semi-transparent dark background (#80000000)
- Centered "Loading..." text
- Visible when IsLoading is true

## ViewModel API

### DocumentsViewModel
| Property | Type | Description |
|----------|------|-------------|
| Documents | ObservableCollection<Document> | Bound to DataGrid |
| Categories | ObservableCollection<Category> | Bound to ComboBox |
| SelectedDocument | Document? | Triggers detail panel |
| SearchQuery | string | Text search input |
| SelectedCategory | Category? | Category filter |
| IsLoading | bool | Loading overlay |

| Command | Description |
|---------|-------------|
| LoadDocumentsCommand | Reload all documents |
| SearchCommand | Search with query and category |

### DocumentDetailViewModel
| Property | Type | Description |
|----------|------|-------------|
| Document | Document? | Full document details |
| Versions | ObservableCollection<DocumentVersion> | Ordered by version desc |
| Attachments | ObservableCollection<Attachment> | Attachment list |
| IsLoading | bool | Loading state |

| Method | Description |
|--------|-------------|
| LoadDocumentAsync(Guid) | Load full document details |
| Clear() | Reset all properties |

## Deviations from Plan

None - plan executed exactly as written

## Issues Encountered

None

## Verification Checklist

- [x] `dotnet build` succeeds without errors
- [x] DocumentsViewModel has Documents collection with reactive binding
- [x] Search filters by query text
- [x] Category dropdown filters by category
- [x] Selecting document shows detail panel
- [x] Detail panel shows metadata, versions, attachments
- [x] Loading indicator appears during operations

## Next Steps

- Phase 05: Arabic OCR and full-text search integration
- Future: Document create/edit functionality
- Future: Attachment download and preview

---
*Phase: 04-document-core*
*Plan: 03*
*Completed: 2026-01-17*
