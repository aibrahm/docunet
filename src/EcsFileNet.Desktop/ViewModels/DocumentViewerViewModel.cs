using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Desktop.Services;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.ViewModels;

/// <summary>
/// ViewModel for the document viewer, handling document loading, page rendering, navigation, and zoom.
/// </summary>
public partial class DocumentViewerViewModel : ViewModelBase
{
    private readonly IDocumentRenderService _renderService;
    private readonly IDocumentService _documentService;
    private readonly ApiFileService _fileService;
    private readonly IAnnotationService _annotationService;
    private readonly IQrCodeService _qrCodeService;
    private MemoryStream? _documentStream;
    private string? _mimeType;
    private Document? _document;

    /// <summary>
    /// Base DPI for rendering at 100% zoom.
    /// </summary>
    private const int BaseDpi = 150;

    /// <summary>
    /// Minimum zoom level (50%).
    /// </summary>
    private const double MinZoom = 0.5;

    /// <summary>
    /// Maximum zoom level (200%).
    /// </summary>
    private const double MaxZoom = 2.0;

    /// <summary>
    /// Zoom step for increment/decrement.
    /// </summary>
    private const double ZoomStep = 0.25;

    [ObservableProperty]
    private Guid _documentId;

    [ObservableProperty]
    private string _documentTitle = string.Empty;

    [ObservableProperty]
    private int _currentPage = 1;

    [ObservableProperty]
    private int _totalPages;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ZoomInCommand))]
    [NotifyCanExecuteChangedFor(nameof(ZoomOutCommand))]
    private double _zoomLevel = 1.0;  // 1.0 = 100%

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private ObservableCollection<PageViewModel> _pages = new();

    [ObservableProperty]
    private PageViewModel? _selectedPage;

    /// <summary>
    /// Current annotation tool type.
    /// </summary>
    [ObservableProperty]
    private AnnotationType _currentTool = AnnotationType.Highlight;

    /// <summary>
    /// Current annotation color (hex format).
    /// </summary>
    [ObservableProperty]
    private string _currentColor = "#FFFF00";

    /// <summary>
    /// Whether annotation mode is active.
    /// </summary>
    [ObservableProperty]
    private bool _isAnnotationMode;

    /// <summary>
    /// Whether QR code flyout is visible.
    /// </summary>
    [ObservableProperty]
    private bool _isQrCodeVisible;

    /// <summary>
    /// Generated QR code bitmap for display.
    /// </summary>
    [ObservableProperty]
    private Avalonia.Media.Imaging.Bitmap? _qrCodeImage;

    /// <summary>
    /// Zoom presets for the UI.
    /// </summary>
    public double[] ZoomPresets { get; } = { 0.5, 0.75, 1.0, 1.25, 1.5, 2.0 };

    /// <summary>
    /// Available annotation tools for the UI.
    /// </summary>
    public AnnotationType[] AnnotationTools { get; } =
    {
        AnnotationType.Highlight,
        AnnotationType.Note,
        AnnotationType.Rectangle,
        AnnotationType.Underline,
        AnnotationType.Strikethrough
    };

    /// <summary>
    /// Available colors for the UI.
    /// </summary>
    public string[] ColorOptions { get; } =
    {
        "#FFFF00", // Yellow
        "#FF0000", // Red
        "#00FF00", // Green
        "#0000FF", // Blue
        "#FF00FF", // Magenta
        "#00FFFF"  // Cyan
    };

    /// <summary>
    /// Action to close/navigate back (set by view or caller).
    /// </summary>
    public Action? CloseAction { get; set; }

    public DocumentViewerViewModel()
    {
        _renderService = ServiceLocator.GetService<IDocumentRenderService>();
        _documentService = ServiceLocator.GetService<IDocumentService>();
        _fileService = ServiceLocator.GetService<ApiFileService>();
        _annotationService = ServiceLocator.GetService<IAnnotationService>();
        _qrCodeService = ServiceLocator.GetService<IQrCodeService>();
    }

    /// <summary>
    /// Toggles annotation mode on/off.
    /// </summary>
    [RelayCommand]
    private void ToggleAnnotationMode()
    {
        IsAnnotationMode = !IsAnnotationMode;
    }

    /// <summary>
    /// Generates and shows the QR code for the current document.
    /// </summary>
    [RelayCommand]
    private void GenerateQrCode()
    {
        if (_document == null)
            return;

        try
        {
            QrCodeImage = _qrCodeService.GeneratePrintableQrPage(
                _document.Id,
                _document.ReferenceNumber,
                _document.Barcode,
                _document.Subject,
                null // No base URL - QR will contain barcode
            );
            IsQrCodeVisible = true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to generate QR code: {ex.Message}");
        }
    }

    /// <summary>
    /// Hides the QR code flyout.
    /// </summary>
    [RelayCommand]
    private void HideQrCode()
    {
        IsQrCodeVisible = false;
        QrCodeImage?.Dispose();
        QrCodeImage = null;
    }

    /// <summary>
    /// Saves the QR code to a file.
    /// Action to trigger file save dialog from View.
    /// </summary>
    public Action<Avalonia.Media.Imaging.Bitmap>? SaveQrCodeAction { get; set; }

    /// <summary>
    /// Saves a new annotation to the server.
    /// </summary>
    public async Task SaveAnnotationAsync(DocumentAnnotationDto annotation)
    {
        if (annotation == null || DocumentId == Guid.Empty)
            return;

        try
        {
            var request = new CreateAnnotationRequest
            {
                PageNumber = annotation.PageNumber,
                Type = annotation.Type,
                X = annotation.X,
                Y = annotation.Y,
                Width = annotation.Width,
                Height = annotation.Height,
                Text = annotation.Text,
                Color = annotation.Color,
                Opacity = annotation.Opacity
            };

            var saved = await _annotationService.CreateAnnotationAsync(DocumentId, request);

            // Add to the page's annotations collection
            var page = Pages.FirstOrDefault(p => p.PageNumber == annotation.PageNumber);
            page?.Annotations.Add(saved);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to save annotation: {ex.Message}");
        }
    }

    /// <summary>
    /// Deletes an annotation.
    /// </summary>
    public async Task DeleteAnnotationAsync(Guid annotationId)
    {
        try
        {
            await _annotationService.DeleteAnnotationAsync(annotationId);

            // Remove from page's annotations collection
            foreach (var page in Pages)
            {
                var annotation = page.Annotations.FirstOrDefault(a => a.Id == annotationId);
                if (annotation != null)
                {
                    page.Annotations.Remove(annotation);
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to delete annotation: {ex.Message}");
        }
    }

    /// <summary>
    /// Loads annotations for all pages.
    /// </summary>
    private async Task LoadAnnotationsAsync()
    {
        if (DocumentId == Guid.Empty)
            return;

        try
        {
            var annotations = await _annotationService.GetAnnotationsAsync(DocumentId);

            foreach (var page in Pages)
            {
                page.Annotations.Clear();
                foreach (var annotation in annotations.Where(a => a.PageNumber == page.PageNumber))
                {
                    page.Annotations.Add(annotation);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load annotations: {ex.Message}");
        }
    }

    /// <summary>
    /// Loads a document by ID for viewing.
    /// </summary>
    [RelayCommand]
    private async Task LoadDocumentAsync(Guid documentId)
    {
        if (documentId == Guid.Empty)
            return;

        IsLoading = true;
        ErrorMessage = null;
        DocumentId = documentId;

        try
        {
            // 1. Fetch document metadata
            _document = await _documentService.GetByIdAsync(documentId);
            if (_document == null)
            {
                ErrorMessage = "Document not found.";
                return;
            }

            DocumentTitle = _document.Subject;

            // 2. Get the latest version
            var latestVersion = _document.Versions
                .OrderByDescending(v => v.VersionNumber)
                .FirstOrDefault();

            if (latestVersion == null)
            {
                ErrorMessage = "Document has no versions.";
                return;
            }

            // 3. Check if we can render this MIME type
            _mimeType = latestVersion.MimeType;
            if (string.IsNullOrEmpty(_mimeType) || !_renderService.CanRender(_mimeType))
            {
                ErrorMessage = $"Cannot display documents of type '{_mimeType ?? "unknown"}'.";
                return;
            }

            // 4. Download the file content
            var stream = await _fileService.DownloadVersionAsync(latestVersion.Id);
            _documentStream = new MemoryStream();
            await stream.CopyToAsync(_documentStream);
            _documentStream.Position = 0;

            // 5. Get page count
            TotalPages = await _renderService.GetPageCountAsync(_documentStream, _mimeType);
            _documentStream.Position = 0;

            // 6. Create PageViewModel for each page (lazy - bitmap not loaded yet)
            Pages.Clear();
            for (int i = 1; i <= TotalPages; i++)
            {
                Pages.Add(new PageViewModel
                {
                    PageNumber = i,
                    IsLoading = false,
                    Width = 0,
                    Height = 0
                });
            }

            // 7. Load first page immediately
            if (Pages.Count > 0)
            {
                CurrentPage = 1;
                await LoadPageAsync(Pages[0]);
            }

            // 8. Load annotations for all pages
            await LoadAnnotationsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load document: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Renders a specific page.
    /// </summary>
    public async Task LoadPageAsync(PageViewModel page)
    {
        if (page.Bitmap != null || page.IsLoading || _documentStream == null || _mimeType == null)
            return;

        page.IsLoading = true;

        try
        {
            // Calculate DPI based on zoom level
            var dpi = (int)(BaseDpi * ZoomLevel);

            _documentStream.Position = 0;
            var result = await _renderService.RenderPageAsync(_documentStream, _mimeType, page.PageNumber, dpi);

            page.Bitmap = result.Bitmap;
            page.OriginalWidth = result.OriginalWidth;
            page.OriginalHeight = result.OriginalHeight;
            page.Width = result.RenderedWidth;
            page.Height = result.RenderedHeight;
        }
        catch (Exception ex)
        {
            // Log error, but don't throw - page will show loading failed state
            System.Diagnostics.Debug.WriteLine($"Failed to load page {page.PageNumber}: {ex.Message}");
        }
        finally
        {
            page.IsLoading = false;
        }
    }

    /// <summary>
    /// Loads visible pages based on the current scroll position.
    /// Call this from the view when scroll changes.
    /// </summary>
    /// <param name="firstVisiblePage">1-based first visible page number.</param>
    /// <param name="lastVisiblePage">1-based last visible page number.</param>
    public async Task LoadVisiblePagesAsync(int firstVisiblePage, int lastVisiblePage)
    {
        // Clamp to valid range
        firstVisiblePage = Math.Max(1, firstVisiblePage);
        lastVisiblePage = Math.Min(TotalPages, lastVisiblePage);

        // Load visible pages plus one buffer page on each side
        var bufferStart = Math.Max(1, firstVisiblePage - 1);
        var bufferEnd = Math.Min(TotalPages, lastVisiblePage + 1);

        for (int i = bufferStart; i <= bufferEnd; i++)
        {
            var page = Pages[i - 1];
            if (page.Bitmap == null && !page.IsLoading)
            {
                await LoadPageAsync(page);
            }
        }

        // Dispose pages that are far from view to free memory
        for (int i = 0; i < Pages.Count; i++)
        {
            var pageNum = i + 1;
            if (pageNum < bufferStart - 2 || pageNum > bufferEnd + 2)
            {
                Pages[i].DisposeBitmap();
            }
        }
    }

    [RelayCommand(CanExecute = nameof(CanGoToNextPage))]
    private void GoToNextPage()
    {
        if (CurrentPage < TotalPages)
        {
            CurrentPage++;
        }
    }

    private bool CanGoToNextPage() => CurrentPage < TotalPages;

    [RelayCommand(CanExecute = nameof(CanGoToPreviousPage))]
    private void GoToPreviousPage()
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
        }
    }

    private bool CanGoToPreviousPage() => CurrentPage > 1;

    [RelayCommand(CanExecute = nameof(CanZoomIn))]
    private async Task ZoomInAsync()
    {
        ZoomLevel = Math.Min(MaxZoom, ZoomLevel + ZoomStep);
        await ReloadAllPagesAsync();
    }

    private bool CanZoomIn() => ZoomLevel < MaxZoom;

    [RelayCommand(CanExecute = nameof(CanZoomOut))]
    private async Task ZoomOutAsync()
    {
        ZoomLevel = Math.Max(MinZoom, ZoomLevel - ZoomStep);
        await ReloadAllPagesAsync();
    }

    private bool CanZoomOut() => ZoomLevel > MinZoom;

    /// <summary>
    /// Reloads all currently loaded pages with the new zoom level.
    /// </summary>
    private async Task ReloadAllPagesAsync()
    {
        // Clear all bitmaps so they will be re-rendered at new DPI
        foreach (var page in Pages)
        {
            page.DisposeBitmap();
        }

        // Reload the current page and its neighbors
        if (CurrentPage >= 1 && CurrentPage <= TotalPages)
        {
            var start = Math.Max(1, CurrentPage - 1);
            var end = Math.Min(TotalPages, CurrentPage + 1);

            for (int i = start; i <= end; i++)
            {
                await LoadPageAsync(Pages[i - 1]);
            }
        }
    }

    [RelayCommand]
    private void Close()
    {
        CloseAction?.Invoke();
    }

    partial void OnCurrentPageChanged(int value)
    {
        // Update can-execute for navigation commands
        GoToNextPageCommand.NotifyCanExecuteChanged();
        GoToPreviousPageCommand.NotifyCanExecuteChanged();

        // Load the current page if not already loaded
        if (value >= 1 && value <= Pages.Count)
        {
            var page = Pages[value - 1];
            if (page.Bitmap == null && !page.IsLoading)
            {
                _ = LoadPageAsync(page);
            }
        }
    }

    /// <summary>
    /// Disposes all resources when the viewer is closed.
    /// </summary>
    public void Dispose()
    {
        foreach (var page in Pages)
        {
            page.DisposeBitmap();
        }

        _documentStream?.Dispose();
        _documentStream = null;
    }
}
