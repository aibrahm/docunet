using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using EcsFileNet.Desktop.ViewModels;

namespace EcsFileNet.Desktop.Views;

/// <summary>
/// Code-behind for the DocumentViewerView.
/// Handles keyboard shortcuts and scroll-based page loading.
/// </summary>
public partial class DocumentViewerView : UserControl
{
    private ScrollViewer? _scrollViewer;
    private DocumentViewerViewModel? _viewModel;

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

        if (_scrollViewer != null)
        {
            _scrollViewer.ScrollChanged += OnScrollChanged;
        }

        if (DataContext is DocumentViewerViewModel vm)
        {
            _viewModel = vm;
        }
    }

    private void OnUnloaded(object? sender, RoutedEventArgs e)
    {
        if (_scrollViewer != null)
        {
            _scrollViewer.ScrollChanged -= OnScrollChanged;
        }

        // Dispose resources when view is unloaded
        _viewModel?.Dispose();
        _viewModel = null;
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

            case Key.Escape:
                _viewModel.CloseCommand.Execute(null);
                e.Handled = true;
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
        _scrollViewer.Offset = new Avalonia.Vector(_scrollViewer.Offset.X, scrollTarget);
    }
}
