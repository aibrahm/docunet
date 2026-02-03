using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using EcsFileNet.Desktop.Services;

namespace EcsFileNet.Desktop.ViewModels;

/// <summary>
/// ViewModel for the PrintBarcodeLabelDialog.
/// Handles barcode label preview and save-to-file functionality.
/// </summary>
public partial class PrintBarcodeLabelViewModel : ObservableObject
{
    private readonly Guid _documentId;
    private readonly ApiClient _apiClient;

    [ObservableProperty]
    private string _barcode;

    [ObservableProperty]
    private string? _subject;

    [ObservableProperty]
    private Bitmap? _labelImage;

    [ObservableProperty]
    private bool _isLoading;

    public PrintBarcodeLabelViewModel(Guid documentId, string barcode, string? subject)
    {
        _documentId = documentId;
        _barcode = barcode;
        _subject = subject;
        _apiClient = ServiceLocator.GetService<ApiClient>();

        // Load preview on construction
        _ = LoadLabelPreviewAsync();
    }

    private async Task LoadLabelPreviewAsync()
    {
        IsLoading = true;
        try
        {
            var imageBytes = await _apiClient.GetBytesAsync($"api/barcode/document/{_documentId}/label");

            if (imageBytes != null && imageBytes.Length > 0)
            {
                using var stream = new MemoryStream(imageBytes);
                LabelImage = new Bitmap(stream);
            }
        }
        catch (Exception)
        {
            // Preview failed - still allow save attempt
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SaveLabelAsync(Window window)
    {
        var dialog = new SaveFileDialog
        {
            DefaultExtension = "png",
            Filters = new System.Collections.Generic.List<FileDialogFilter>
            {
                new() { Name = "PNG Image", Extensions = { "png" } }
            },
            InitialFileName = $"label-{Barcode}.png"
        };

        var path = await dialog.ShowAsync(window);
        if (path != null)
        {
            try
            {
                var imageBytes = await _apiClient.GetBytesAsync($"api/barcode/document/{_documentId}/label");

                if (imageBytes != null)
                {
                    await File.WriteAllBytesAsync(path, imageBytes);
                    window.Close();
                }
            }
            catch (Exception)
            {
                // Show error - for now just don't close the window
            }
        }
    }

    [RelayCommand]
    private static void Cancel(Window window)
    {
        window.Close();
    }
}
