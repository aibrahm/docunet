using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.ViewModels;

/// <summary>
/// Message to navigate back from the OCR view to the previous view.
/// </summary>
public record NavigateBackMessage;

public partial class OcrViewModel : ViewModelBase
{
    [ObservableProperty]
    private Document? _document;

    [ObservableProperty]
    private string _extractedText = string.Empty;

    [ObservableProperty]
    private string _ocrStatus = string.Empty;

    [ObservableProperty]
    private bool _hasText;

    [ObservableProperty]
    private string _referenceNumber = string.Empty;

    [ObservableProperty]
    private string _subject = string.Empty;

    public OcrViewModel()
    {
    }

    public OcrViewModel(Document document)
    {
        LoadDocument(document);
    }

    public void LoadDocument(Document document)
    {
        Document = document;
        ReferenceNumber = document.ReferenceNumber ?? "N/A";
        Subject = document.Subject ?? "Untitled";
        ExtractedText = document.Content ?? string.Empty;
        OcrStatus = document.OcrStatus.ToString();
        HasText = !string.IsNullOrWhiteSpace(ExtractedText);
    }

    [RelayCommand]
    private async Task CopyToClipboard()
    {
        if (string.IsNullOrWhiteSpace(ExtractedText))
            return;

        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var clipboard = desktop.MainWindow?.Clipboard;
            if (clipboard != null)
            {
                await clipboard.SetTextAsync(ExtractedText);
            }
        }
    }

    [RelayCommand]
    private void GoBack()
    {
        WeakReferenceMessenger.Default.Send(new NavigateBackMessage());
    }
}
