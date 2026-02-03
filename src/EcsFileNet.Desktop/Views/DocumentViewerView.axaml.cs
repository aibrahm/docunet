using System;
using System.Collections.Generic;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using EcsFileNet.Desktop.Controls;
using EcsFileNet.Desktop.ViewModels;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.Views;

/// <summary>
/// Code-behind for the DocumentViewerView.
/// Handles keyboard shortcuts, scroll-based page loading, and annotation events.
/// </summary>
public partial class DocumentViewerView : UserControl
{
    private ScrollViewer? _scrollViewer;
    private DocumentViewerViewModel? _viewModel;
    private ItemsControl? _pagesItemsControl;
    private readonly List<AnnotationCanvas> _annotationCanvases = new();

    public DocumentViewerView()
    {
        InitializeComponent();

        // Subscribe to scroll events for lazy page loading
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;

        // Handle keyboard events
        KeyDown += OnKeyDown;
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        _scrollViewer = this.FindControl<ScrollViewer>("PageScrollViewer");
        _pagesItemsControl = this.FindControl<ItemsControl>("PagesItemsControl");

        if (_scrollViewer != null)
        {
            _scrollViewer.ScrollChanged += OnScrollChanged;
        }

        if (DataContext is DocumentViewerViewModel vm)
        {
            _viewModel = vm;
            // Subscribe to pages collection changes to wire up annotation canvases
            vm.Pages.CollectionChanged += OnPagesCollectionChanged;
        }

        // Wire up annotation canvases after initial load
        WireUpAnnotationCanvases();
    }

    private void OnUnloaded(object? sender, RoutedEventArgs e)
    {
        if (_scrollViewer != null)
        {
            _scrollViewer.ScrollChanged -= OnScrollChanged;
        }

        if (_viewModel != null)
        {
            _viewModel.Pages.CollectionChanged -= OnPagesCollectionChanged;
        }

        // Unsubscribe from annotation canvas events
        foreach (var canvas in _annotationCanvases)
        {
            canvas.AnnotationCreated -= OnAnnotationCreated;
            canvas.AnnotationDeleted -= OnAnnotationDeleted;
        }
        _annotationCanvases.Clear();

        // Dispose resources when view is unloaded
        _viewModel?.Dispose();
        _viewModel = null;
    }

    private void OnPagesCollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        // Re-wire annotation canvases when pages change
        // Use a dispatcher to ensure the visual tree is updated
        Avalonia.Threading.Dispatcher.UIThread.Post(WireUpAnnotationCanvases);
    }

    private void WireUpAnnotationCanvases()
    {
        // Clear old subscriptions
        foreach (var canvas in _annotationCanvases)
        {
            canvas.AnnotationCreated -= OnAnnotationCreated;
            canvas.AnnotationDeleted -= OnAnnotationDeleted;
        }
        _annotationCanvases.Clear();

        if (_pagesItemsControl == null)
            return;

        // Find all AnnotationCanvas controls in the visual tree
        foreach (var canvas in _pagesItemsControl.GetVisualDescendants())
        {
            if (canvas is AnnotationCanvas annotationCanvas)
            {
                annotationCanvas.AnnotationCreated += OnAnnotationCreated;
                annotationCanvas.AnnotationDeleted += OnAnnotationDeleted;
                _annotationCanvases.Add(annotationCanvas);
            }
        }
    }

    private async void OnAnnotationCreated(object? sender, DocumentAnnotationDto annotation)
    {
        if (_viewModel == null)
            return;

        await _viewModel.SaveAnnotationAsync(annotation);
    }

    private async void OnAnnotationDeleted(object? sender, Guid annotationId)
    {
        if (_viewModel == null)
            return;

        await _viewModel.DeleteAnnotationAsync(annotationId);
    }

    private void OnScrollChanged(object? sender, ScrollChangedEventArgs e)
    {
        if (_viewModel == null || _scrollViewer == null || _viewModel.Pages.Count == 0)
            return;

        // Calculate which pages are visible based on scroll position
        // This is a simplified calculation - in production you might want
        // to track actual page element positions
        var viewportHeight = _scrollViewer.Viewport.Height;
        var scrollOffset = _scrollViewer.Offset.Y;

        // Estimate page height (assume all pages similar size)
        var firstPage = _viewModel.Pages[0];
        var estimatedPageHeight = firstPage.Height > 0 ? firstPage.Height + 20 : 400; // 20 for spacing

        var firstVisiblePage = (int)(scrollOffset / estimatedPageHeight) + 1;
        var visiblePageCount = (int)Math.Ceiling(viewportHeight / estimatedPageHeight) + 1;
        var lastVisiblePage = firstVisiblePage + visiblePageCount;

        // Update current page based on scroll position
        if (firstVisiblePage >= 1 && firstVisiblePage <= _viewModel.TotalPages)
        {
            _viewModel.CurrentPage = firstVisiblePage;
        }

        // Load visible pages asynchronously
        _ = _viewModel.LoadVisiblePagesAsync(firstVisiblePage, lastVisiblePage);

        // Re-wire annotation canvases as new pages become visible
        WireUpAnnotationCanvases();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (_viewModel == null)
            return;

        switch (e.Key)
        {
            case Key.PageDown:
            case Key.Down:
                if (_viewModel.GoToNextPageCommand.CanExecute(null))
                {
                    _viewModel.GoToNextPageCommand.Execute(null);
                    ScrollToCurrentPage();
                    e.Handled = true;
                }
                break;

            case Key.PageUp:
            case Key.Up:
                if (_viewModel.GoToPreviousPageCommand.CanExecute(null))
                {
                    _viewModel.GoToPreviousPageCommand.Execute(null);
                    ScrollToCurrentPage();
                    e.Handled = true;
                }
                break;

            case Key.Home:
                _viewModel.CurrentPage = 1;
                ScrollToCurrentPage();
                e.Handled = true;
                break;

            case Key.End:
                _viewModel.CurrentPage = _viewModel.TotalPages;
                ScrollToCurrentPage();
                e.Handled = true;
                break;

            case Key.Add:
            case Key.OemPlus:
                if (e.KeyModifiers.HasFlag(KeyModifiers.Control))
                {
                    if (_viewModel.ZoomInCommand.CanExecute(null))
                    {
                        _viewModel.ZoomInCommand.Execute(null);
                        e.Handled = true;
                    }
                }
                break;

            case Key.Subtract:
            case Key.OemMinus:
                if (e.KeyModifiers.HasFlag(KeyModifiers.Control))
                {
                    if (_viewModel.ZoomOutCommand.CanExecute(null))
                    {
                        _viewModel.ZoomOutCommand.Execute(null);
                        e.Handled = true;
                    }
                }
                break;

            case Key.A:
                // Toggle annotation mode with Ctrl+A
                if (e.KeyModifiers.HasFlag(KeyModifiers.Control))
                {
                    _viewModel.ToggleAnnotationModeCommand.Execute(null);
                    e.Handled = true;
                }
                break;

            case Key.Escape:
                // Exit annotation mode first, then close if not in annotation mode
                if (_viewModel.IsAnnotationMode)
                {
                    _viewModel.IsAnnotationMode = false;
                    e.Handled = true;
                }
                else
                {
                    _viewModel.CloseCommand.Execute(null);
                    e.Handled = true;
                }
                break;
        }
    }

    private void ScrollToCurrentPage()
    {
        if (_viewModel == null || _scrollViewer == null || _viewModel.Pages.Count == 0)
            return;

        // Estimate scroll position for the current page
        var firstPage = _viewModel.Pages[0];
        var estimatedPageHeight = firstPage.Height > 0 ? firstPage.Height + 20 : 400;

        var scrollTarget = ((_viewModel.CurrentPage - 1) * estimatedPageHeight);
        _scrollViewer.Offset = new Vector(_scrollViewer.Offset.X, scrollTarget);
    }

    private async void OnSaveQrCodeClick(object? sender, RoutedEventArgs e)
    {
        if (_viewModel?.QrCodeImage == null)
            return;

        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null)
            return;

        var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save QR Code",
            SuggestedFileName = $"QRCode_{_viewModel.DocumentId:N}.png",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("PNG Image")
                {
                    Patterns = new[] { "*.png" },
                    MimeTypes = new[] { "image/png" }
                }
            }
        });

        if (file != null)
        {
            try
            {
                await using var stream = await file.OpenWriteAsync();
                _viewModel.QrCodeImage.Save(stream);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to save QR code: {ex.Message}");
            }
        }
    }
}
