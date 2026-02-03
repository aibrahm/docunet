using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.ViewModels;

/// <summary>
/// Represents a single page in the document viewer.
/// </summary>
public partial class PageViewModel : ViewModelBase
{
    /// <summary>
    /// The 1-based page number.
    /// </summary>
    [ObservableProperty]
    private int _pageNumber;

    /// <summary>
    /// Collection of annotations on this page.
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<DocumentAnnotationDto> _annotations = new();

    /// <summary>
    /// The rendered bitmap for display.
    /// </summary>
    [ObservableProperty]
    private Avalonia.Media.Imaging.Bitmap? _bitmap;

    /// <summary>
    /// Indicates whether this page is currently being loaded.
    /// </summary>
    [ObservableProperty]
    private bool _isLoading;

    /// <summary>
    /// Display width (scaled by zoom level).
    /// </summary>
    [ObservableProperty]
    private int _width;

    /// <summary>
    /// Display height (scaled by zoom level).
    /// </summary>
    [ObservableProperty]
    private int _height;

    /// <summary>
    /// Original page width at 72 DPI (for coordinate mapping).
    /// </summary>
    public int OriginalWidth { get; set; }

    /// <summary>
    /// Original page height at 72 DPI (for coordinate mapping).
    /// </summary>
    public int OriginalHeight { get; set; }

    /// <summary>
    /// Disposes the bitmap to free memory when the page scrolls out of view.
    /// </summary>
    public void DisposeBitmap()
    {
        Bitmap?.Dispose();
        Bitmap = null;
    }
}
