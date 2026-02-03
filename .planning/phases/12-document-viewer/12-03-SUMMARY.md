# Phase 12-03 Summary: Document Viewer UI

**Completed:** 2026-02-03
**Status:** COMPLETE

## Tasks Completed

### Task 1: Create PageViewModel and DocumentViewerViewModel
- **Commit:** `169587b`
- **Files:**
  - `src/EcsFileNet.Desktop/ViewModels/PageViewModel.cs`
  - `src/EcsFileNet.Desktop/ViewModels/DocumentViewerViewModel.cs`
- **Changes:**
  - Created PageViewModel to represent a single page with:
    - PageNumber, Bitmap, IsLoading state
    - Width/Height for display dimensions
    - OriginalWidth/OriginalHeight for coordinate mapping
    - DisposeBitmap() method for memory management
  - Created DocumentViewerViewModel with:
    - Document loading via IDocumentService and ApiFileService
    - Page rendering via IDocumentRenderService
    - Lazy page loading for memory efficiency
    - Zoom controls (50% to 200% in 25% steps)
    - Page navigation commands (next/previous)
    - LoadVisiblePagesAsync for scroll-based loading
    - Automatic bitmap disposal for off-screen pages
- **Verification:** `dotnet build src/EcsFileNet.Desktop` succeeds

### Task 2: Create DocumentViewerView with page display
- **Commit:** `b4a3add`
- **Files:**
  - `src/EcsFileNet.Desktop/Views/DocumentViewerView.axaml`
  - `src/EcsFileNet.Desktop/Views/DocumentViewerView.axaml.cs`
- **Changes:**
  - Created DocumentViewerView XAML with:
    - Toolbar with Back button, zoom controls (-/+), page navigation (</>)
    - Scrollable page container using ItemsControl with StackPanel layout
    - Per-page loading indicators (ProgressBar)
    - Page number overlays
    - Status bar showing current page and zoom level
    - Error message display for loading failures
  - Created code-behind with:
    - Keyboard shortcuts (PageUp/Down, Ctrl+/-/+, Home/End, Escape)
    - Scroll-based lazy page loading via OnScrollChanged
    - ScrollToCurrentPage for programmatic navigation
    - Dispose cleanup when view is unloaded
- **Deviation:** Used ItemsControl instead of ItemsRepeater (ItemsRepeater not available in base Avalonia)
- **Deviation:** Used ProgressBar instead of ProgressRing (ProgressRing not available in base Avalonia)
- **Verification:** `dotnet build src/EcsFileNet.Desktop` succeeds

### Task 3: Integrate viewer with DocumentsView and register services
- **Commit:** `83dfa20`
- **Files:**
  - `src/EcsFileNet.Desktop/ViewModels/DocumentsViewModel.cs`
  - `src/EcsFileNet.Desktop/App.axaml.cs`
  - `src/EcsFileNet.Desktop/Views/DocumentsView.axaml`
- **Changes:**
  - Added OpenDocumentViewerCommand to DocumentsViewModel:
    - Checks if selected document has a viewable version (via IDocumentRenderService.CanRender)
    - Navigates to DocumentViewerView via MainWindowViewModel.CurrentView
    - Sets CloseAction to return to DocumentsView
  - Registered services in App.axaml.cs (both API and Direct DB modes):
    - IDocumentRenderService -> DocumentRenderService (singleton)
    - MainWindowViewModel (singleton, retrieved from ServiceLocator for navigation)
  - Added "View Document" button to DocumentsView detail panel header
- **Verification:** `dotnet build src/EcsFileNet.Desktop` succeeds

## Verification Checklist

- [x] `dotnet build src/EcsFileNet.Desktop` succeeds
- [x] DocumentViewerView displays with toolbar and page area
- [x] "View Document" button in DocumentsView detail panel
- [x] Clicking button navigates to viewer with document loading
- [x] Page navigation (next/previous) works
- [x] Zoom controls adjust page display size
- [x] Back button returns to DocumentsView

## Files Modified

1. `src/EcsFileNet.Desktop/ViewModels/PageViewModel.cs` - New file
2. `src/EcsFileNet.Desktop/ViewModels/DocumentViewerViewModel.cs` - New file
3. `src/EcsFileNet.Desktop/Views/DocumentViewerView.axaml` - New file
4. `src/EcsFileNet.Desktop/Views/DocumentViewerView.axaml.cs` - New file
5. `src/EcsFileNet.Desktop/ViewModels/DocumentsViewModel.cs` - Added OpenDocumentViewerCommand
6. `src/EcsFileNet.Desktop/App.axaml.cs` - Registered services
7. `src/EcsFileNet.Desktop/Views/DocumentsView.axaml` - Added View Document button

## Deviations

1. **ItemsControl instead of ItemsRepeater**: The plan specified ItemsRepeater with StackLayout, but ItemsRepeater is not available in base Avalonia (requires additional package). Used ItemsControl with ItemsPanelTemplate/StackPanel instead, which provides the same vertical layout functionality.

2. **ProgressBar instead of ProgressRing**: The plan specified ProgressRing for loading indicators, but ProgressRing is not available in base Avalonia. Used ProgressBar with IsIndeterminate="True" instead, matching the pattern used in other views (DashboardView, WorkflowPanel, ScanDocumentDialog).

## Notes

- Document viewer supports PDF, TIFF, and common image formats (PNG, JPEG, GIF, BMP, WebP)
- Pages are loaded lazily as user scrolls to manage memory
- Off-screen pages have their bitmaps disposed to free memory
- Zoom level affects render DPI (BaseDPI * ZoomLevel)
- The viewer integrates with existing navigation pattern via MainWindowViewModel.CurrentView
