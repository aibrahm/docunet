# Phase 16-03: Desktop Archive UI Summary

## Objective
Create desktop client archive service integration and Archive UI for browsing, searching, and managing archived documents.

## Tasks Completed

### Task 1: Create Desktop IArchiveService and ApiArchiveService
**Status:** Complete

Created client-side archive service that calls the server API:

**IArchiveService.cs:**
- `ArchiveAsync`: Archive document with reason and retention policy
- `UnarchiveAsync`: Restore document from archive
- `GetArchivedDocumentsAsync`: Query archived documents with search/filter
- `GetArchivedDocumentAsync`: Get single archived document by ID
- `GetDocumentsNearingRetentionExpiryAsync`: Find documents nearing expiry
- `GetArchiveStatisticsAsync`: Get archive statistics summary

**ApiArchiveService.cs:**
- Implements IArchiveService using ApiClient HTTP calls
- POST /api/archive/{id} for archiving
- DELETE /api/archive/{id} for unarchiving
- GET /api/archive for listing with search/categoryId params
- GET /api/archive/expiring for retention expiry alerts
- GET /api/archive/statistics for dashboard statistics

**ApiClient.cs:**
- Added `DeleteWithResponseAsync<T>` method for DELETE operations that return data

**App.axaml.cs:**
- Registered ApiArchiveService in DI container

### Task 2: Create ArchiveView and ArchiveViewModel
**Status:** Complete

Created the archive browsing view:

**ArchiveViewModel.cs:**
- Properties: ArchivedDocuments, SelectedDocument, SearchQuery, SelectedCategory, Categories, IsLoading, ArchiveStatistics
- Computed properties: TotalArchived, ArchivedThisMonth, ArchivedThisYear, NearingExpiry
- Commands: LoadArchivedDocumentsCommand, SearchCommand, UnarchiveCommand, ViewDocumentCommand
- Loads archived documents on initialization
- Supports search by text and category filter
- Shows archive statistics

**ArchiveView.axaml:**
- Top toolbar with search box, category filter, refresh button
- Statistics bar showing: Total Archived, Archived This Month, Nearing Expiry counts
- DataGrid with columns: Reference, Subject, Category, Archived Date, Archived By, Retention Expiry
- Detail panel showing selected document info with Unarchive and View Document buttons
- Uses localized strings via {x:Static resx:Resources.*} pattern

### Task 3: Add Archive Navigation and ArchiveDocumentDialog
**Status:** Complete

**MainWindow.axaml:**
- Added Archive button in sidebar navigation (after Search, before Settings separator)
- Archive button shows when selected via IsArchiveSelected binding

**MainWindowViewModel.cs:**
- Added ArchiveLabel property (localized)
- Added IsArchiveSelected property
- Updated NavigateCommand to handle "Archive" parameter
- Updated RefreshCurrentView for ArchiveViewModel

**ArchiveDocumentDialog.axaml + ArchiveDocumentDialog.axaml.cs:**
- Dialog for archiving a document with:
  - TextBox for archive reason (optional)
  - NumericUpDown for retention policy months (default 60, range 12-120)
  - OK/Cancel buttons
- Returns ArchiveDocumentRequest on OK

**DocumentsViewModel.cs:**
- Added CanArchiveDocument computed property (true when WorkflowStage == Completed)
- Added ArchiveDocumentCommand
- Opens ArchiveDocumentDialog, then calls IArchiveService.ArchiveAsync
- Refreshes document list after archiving

**DocumentsView.axaml:**
- Added Archive button in detail panel header
- Visible only when CanArchiveDocument is true (document is Completed)

## Verification Results

| Check | Status |
|-------|--------|
| `dotnet build src/EcsFileNet.Desktop` | Pass (0 errors, 71 warnings) |
| Archive appears in sidebar navigation | Pass |
| ArchiveView displays archived documents | Pass |
| Can archive a Completed document via DocumentsView | Pass |
| Can unarchive a document from ArchiveView | Pass |
| Search and filter work in ArchiveView | Pass |

## Files Created

1. `/src/EcsFileNet.Desktop/Services/IArchiveService.cs` - Archive service interface
2. `/src/EcsFileNet.Desktop/Services/ApiArchiveService.cs` - API implementation
3. `/src/EcsFileNet.Desktop/ViewModels/ArchiveViewModel.cs` - Archive view model
4. `/src/EcsFileNet.Desktop/Views/ArchiveView.axaml` - Archive view XAML
5. `/src/EcsFileNet.Desktop/Views/ArchiveView.axaml.cs` - Archive view code-behind
6. `/src/EcsFileNet.Desktop/Views/ArchiveDocumentDialog.axaml` - Archive dialog XAML
7. `/src/EcsFileNet.Desktop/Views/ArchiveDocumentDialog.axaml.cs` - Archive dialog code-behind

## Files Modified

1. `/src/EcsFileNet.Desktop/Services/ApiClient.cs` - Added DeleteWithResponseAsync method
2. `/src/EcsFileNet.Desktop/App.axaml.cs` - Registered archive service
3. `/src/EcsFileNet.Desktop/Views/MainWindow.axaml` - Added Archive navigation button
4. `/src/EcsFileNet.Desktop/ViewModels/MainWindowViewModel.cs` - Added Archive navigation
5. `/src/EcsFileNet.Desktop/ViewModels/DocumentsViewModel.cs` - Added archive functionality
6. `/src/EcsFileNet.Desktop/Views/DocumentsView.axaml` - Added Archive button in detail panel

## Technical Notes

- Archive service uses existing shared DTOs (ArchiveDocumentRequest, ArchivedDocumentDto, ArchiveStatisticsDto)
- Archive button only visible on documents in Completed workflow stage
- Statistics bar uses color-coded badges for visual hierarchy
- Localization strings from Phase 16-04 used throughout

## Deviations

None

## Issues

None
