using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;
using EcsFileNet.Desktop.Services;

namespace EcsFileNet.Desktop.ViewModels;

public partial class OcrPageThumbnail : ViewModelBase
{
    [ObservableProperty] private int _pageNumber;
    [ObservableProperty] private Bitmap? _thumbnail;
    [ObservableProperty] private bool _hasRegions;
    [ObservableProperty] private bool _isSelected;
}

public partial class OcrRegionEditorViewModel : ViewModelBase
{
    private readonly IDocumentRenderService _renderService;
    private readonly Dictionary<Guid, OcrRegion> _annotationToRegionMap = new();

    public OcrRegionEditorViewModel()
    {
        _renderService = ServiceLocator.GetService<IDocumentRenderService>();
    }

    [ObservableProperty] private ObservableCollection<OcrPageThumbnail> _thumbnails = new();
    [ObservableProperty] private OcrPageThumbnail? _selectedThumbnail;
    [ObservableProperty] private Bitmap? _currentPageBitmap;
    [ObservableProperty] private int _currentPageWidth;
    [ObservableProperty] private int _currentPageHeight;
    [ObservableProperty] private int _currentPageNumber = 1;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private int _totalPages;
    [ObservableProperty] private ObservableCollection<DocumentAnnotationDto> _currentPageAnnotations = new();
    [ObservableProperty] private ObservableCollection<OcrRegion> _ocrRegions = new();
    [ObservableProperty] private double _canvasScale = 1.0;

    private string? _filePath;

    public async Task LoadFileAsync(string filePath)
    {
        _filePath = filePath;
        IsLoading = true;
        Thumbnails.Clear();
        OcrRegions.Clear();
        _annotationToRegionMap.Clear();

        try
        {
            TotalPages = await _renderService.GetPageCountAsync(filePath);

            // Render thumbnails at low DPI
            for (int i = 1; i <= TotalPages; i++)
            {
                var result = await _renderService.RenderPageAsync(filePath, i, 72);
                Thumbnails.Add(new OcrPageThumbnail
                {
                    PageNumber = i,
                    Thumbnail = result.Bitmap,
                    HasRegions = false,
                    IsSelected = i == 1
                });
            }

            // Select page 1
            if (Thumbnails.Count > 0)
            {
                SelectedThumbnail = Thumbnails[0];
                await LoadPageAsync(1);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SelectPage(OcrPageThumbnail thumbnail)
    {
        if (thumbnail == null || _filePath == null) return;

        // Update selection state
        foreach (var t in Thumbnails)
            t.IsSelected = false;
        thumbnail.IsSelected = true;

        SelectedThumbnail = thumbnail;
        await LoadPageAsync(thumbnail.PageNumber);
    }

    private async Task LoadPageAsync(int pageNumber)
    {
        if (_filePath == null) return;

        var result = await _renderService.RenderPageAsync(_filePath, pageNumber, 150);
        CurrentPageBitmap = result.Bitmap;
        CurrentPageWidth = result.RenderedWidth;
        CurrentPageHeight = result.RenderedHeight;
        CurrentPageNumber = pageNumber;

        // Sync annotations for this page from OcrRegions
        SyncAnnotationsForPage(pageNumber);
    }

    private void SyncAnnotationsForPage(int pageNumber)
    {
        CurrentPageAnnotations.Clear();
        // Clear mappings for annotations not on this page
        var toRemove = _annotationToRegionMap.Where(kv => kv.Value.PageNumber != pageNumber).Select(kv => kv.Key).ToList();
        foreach (var key in toRemove)
            _annotationToRegionMap.Remove(key);

        var pageRegions = OcrRegions.Where(r => r.PageNumber == pageNumber).ToList();
        foreach (var region in pageRegions)
        {
            var id = Guid.NewGuid();
            _annotationToRegionMap[id] = region;

            CurrentPageAnnotations.Add(new DocumentAnnotationDto
            {
                Id = id,
                DocumentId = Guid.Empty,
                PageNumber = pageNumber,
                Type = AnnotationType.Rectangle,
                X = region.X,
                Y = region.Y,
                Width = region.Width,
                Height = region.Height,
                Color = "#00CC00",
                Opacity = 0.3,
                CreatedAt = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// Called by the code-behind when the AnnotationCanvas fires AnnotationCreated.
    /// </summary>
    public void OnAnnotationCreated(DocumentAnnotationDto annotation)
    {
        var region = new OcrRegion
        {
            PageNumber = CurrentPageNumber,
            X = annotation.X,
            Y = annotation.Y,
            Width = annotation.Width,
            Height = annotation.Height
        };

        _annotationToRegionMap[annotation.Id] = region;
        OcrRegions.Add(region);

        // Re-sync annotations so the rectangle renders with green fill (opacity 0.3)
        SyncAnnotationsForPage(CurrentPageNumber);

        // Update thumbnail indicator
        UpdateThumbnailIndicator(CurrentPageNumber);
    }

    /// <summary>
    /// Called by the code-behind when the AnnotationCanvas fires AnnotationDeleted.
    /// </summary>
    public void OnAnnotationDeleted(Guid annotationId)
    {
        if (_annotationToRegionMap.TryGetValue(annotationId, out var region))
        {
            OcrRegions.Remove(region);
            _annotationToRegionMap.Remove(annotationId);
            SyncAnnotationsForPage(CurrentPageNumber);
            UpdateThumbnailIndicator(region.PageNumber);
        }
    }

    private void UpdateThumbnailIndicator(int pageNumber)
    {
        var thumbnail = Thumbnails.FirstOrDefault(t => t.PageNumber == pageNumber);
        if (thumbnail != null)
        {
            thumbnail.HasRegions = OcrRegions.Any(r => r.PageNumber == pageNumber);
        }
    }

    /// <summary>
    /// Loads existing OCR regions (e.g., from a saved document).
    /// Call after LoadFileAsync.
    /// </summary>
    public void LoadExistingRegions(List<OcrRegion> regions)
    {
        OcrRegions.Clear();
        _annotationToRegionMap.Clear();

        foreach (var region in regions)
        {
            OcrRegions.Add(region);
        }

        // Update all thumbnail indicators
        foreach (var t in Thumbnails)
        {
            t.HasRegions = OcrRegions.Any(r => r.PageNumber == t.PageNumber);
        }

        // Refresh annotations for current page
        SyncAnnotationsForPage(CurrentPageNumber);
    }
}
