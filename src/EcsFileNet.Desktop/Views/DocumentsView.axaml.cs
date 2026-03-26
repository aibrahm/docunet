using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using EcsFileNet.Shared.Models;
using EcsFileNet.Desktop.ViewModels;

namespace EcsFileNet.Desktop.Views;

public partial class DocumentsView : UserControl
{
    private static readonly string[] SupportedExtensions = { ".pdf", ".tif", ".tiff", ".png", ".jpg", ".jpeg" };

    public DocumentsView()
    {
        InitializeComponent();

        // Wire up drag-drop event handlers
        AddHandler(DragDrop.DragEnterEvent, OnDragEnter);
        AddHandler(DragDrop.DragLeaveEvent, OnDragLeave);
        AddHandler(DragDrop.DropEvent, OnDrop);

        DataContextChanged += (s, e) =>
        {
            if (DataContext is DocumentsViewModel vm)
            {
                vm.ShowNewDocumentDialog = ShowNewDocumentDialogAsync;
                vm.OpenFilePickerForImport = OpenFilePickerForImportAsync;
            }
        };

        AttachedToVisualTree += (s, e) =>
        {
            if (DataContext is DocumentsViewModel vm)
            {
                vm.OwnerWindow = TopLevel.GetTopLevel(this) as Window;
            }

            // Wire double-click on DataGrid to open document detail
            var grid = this.FindControl<DataGrid>("DocumentsGrid");
            if (grid != null)
            {
                grid.DoubleTapped += OnDataGridDoubleTapped;
            }
        };
    }

    private void OnDataGridDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (DataContext is DocumentsViewModel vm && vm.SelectedDocument != null)
        {
            vm.OpenDocumentDetailCommand.Execute(null);
        }
    }

    private void OnDragEnter(object? sender, DragEventArgs e)
    {
        if (e.Data.Contains(DataFormats.Files))
        {
            DropOverlay.IsVisible = true;
            e.DragEffects = DragDropEffects.Copy;
        }
        else
        {
            e.DragEffects = DragDropEffects.None;
        }
    }

    private void OnDragLeave(object? sender, DragEventArgs e)
    {
        DropOverlay.IsVisible = false;
    }

    private async void OnDrop(object? sender, DragEventArgs e)
    {
        DropOverlay.IsVisible = false;

        if (!e.Data.Contains(DataFormats.Files)) return;

        var files = e.Data.GetFiles();
        if (files == null) return;

        var filePaths = files
            .Select(f => f.TryGetLocalPath())
            .Where(p => p != null && IsSupportedFile(p))
            .Cast<string>()
            .ToList();

        if (filePaths.Count > 0 && DataContext is DocumentsViewModel vm)
        {
            await vm.ImportFilesAsync(filePaths);
        }
    }

    private static bool IsSupportedFile(string filePath)
    {
        var extension = System.IO.Path.GetExtension(filePath).ToLowerInvariant();
        return SupportedExtensions.Contains(extension);
    }

    private async Task<IReadOnlyList<string>?> OpenFilePickerForImportAsync()
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return null;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Import Document Files",
            AllowMultiple = true,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Documents")
                {
                    Patterns = new[] { "*.pdf", "*.tif", "*.tiff", "*.png", "*.jpg", "*.jpeg" }
                },
                new FilePickerFileType("All Files") { Patterns = new[] { "*" } }
            }
        });

        if (files.Count == 0) return null;

        var filePaths = files
            .Select(f => f.TryGetLocalPath())
            .Where(p => p != null)
            .Cast<string>()
            .ToList();

        return filePaths.Count > 0 ? filePaths : null;
    }

    private async Task<Document?> ShowNewDocumentDialogAsync()
    {
        var viewModel = new NewDocumentDialogViewModel();
        var dialog = new NewDocumentDialog { DataContext = viewModel };

        var parentWindow = TopLevel.GetTopLevel(this) as Window;
        if (parentWindow != null)
        {
            await dialog.ShowDialog(parentWindow);
        }

        return viewModel.DialogResult ? viewModel.CreatedDocument : null;
    }
}
