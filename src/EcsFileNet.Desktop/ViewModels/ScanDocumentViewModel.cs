using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Desktop.Services;

namespace EcsFileNet.Desktop.ViewModels;

/// <summary>
/// ViewModel for the Scan Document dialog, handling scanner selection, settings, and scan operations.
/// </summary>
public partial class ScanDocumentViewModel : ViewModelBase
{
    private readonly IScannerService _scannerService;

    public ScanDocumentViewModel()
    {
        _scannerService = ServiceLocator.GetService<IScannerService>();
        _selectedQuality = QualityOptions[1]; // Default to Medium
    }

    // Scanner list
    [ObservableProperty]
    private ObservableCollection<ScannerInfo> _scanners = new();

    [ObservableProperty]
    private ScannerInfo? _selectedScanner;

    // Quality presets
    public IReadOnlyList<ScanQualityOption> QualityOptions { get; } = new[]
    {
        new ScanQualityOption(ScanQuality.Low, "Low (100 DPI)", "Fast scanning, smaller files"),
        new ScanQualityOption(ScanQuality.Medium, "Medium (200 DPI)", "Balanced quality and size"),
        new ScanQualityOption(ScanQuality.High, "High (300 DPI)", "High quality for detailed documents"),
        new ScanQualityOption(ScanQuality.Archive, "Archive (400 DPI)", "Maximum quality for preservation")
    };

    [ObservableProperty]
    private ScanQualityOption _selectedQuality;

    // ADF options
    [ObservableProperty]
    private bool _useAdf;

    [ObservableProperty]
    private bool _duplex;

    [ObservableProperty]
    private int _maxPages = 1;

    // Progress
    [ObservableProperty]
    private bool _isScanning;

    [ObservableProperty]
    private string _statusMessage = "Select a scanner to begin";

    [ObservableProperty]
    private int _currentPage;

    [ObservableProperty]
    private int? _totalPages;

    // Result
    [ObservableProperty]
    private ScanResult? _result;

    /// <summary>
    /// Whether the dialog was confirmed with scanned pages.
    /// </summary>
    public bool DialogResult { get; private set; }

    /// <summary>
    /// Action to close the dialog (set by view).
    /// </summary>
    public Action? CloseDialog { get; set; }

    /// <summary>
    /// Whether there is a successful result with pages.
    /// </summary>
    public bool HasResult => Result?.Success == true && Result.Pages.Count > 0;

    [RelayCommand]
    private async Task LoadScannersAsync()
    {
        try
        {
            StatusMessage = "Detecting scanners...";
            var scannerList = await _scannerService.GetScannersAsync();
            Scanners = new ObservableCollection<ScannerInfo>(scannerList);

            if (Scanners.Count > 0)
            {
                SelectedScanner = Scanners[0];
                StatusMessage = $"Found {Scanners.Count} scanner(s)";
            }
            else
            {
                StatusMessage = "No scanners found. Use file import instead.";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
    }

    private bool CanScan() => !IsScanning && SelectedScanner != null;

    [RelayCommand(CanExecute = nameof(CanScan))]
    private async Task ScanAsync()
    {
        if (IsScanning) return;

        IsScanning = true;
        Result = null;
        CurrentPage = 0;
        TotalPages = null;

        try
        {
            var settings = new ScanSettings
            {
                ScannerId = SelectedScanner?.Id,
                Quality = SelectedQuality?.Quality ?? ScanQuality.Medium,
                UseAdf = UseAdf,
                Duplex = Duplex,
                MaxPages = MaxPages
            };

            var progress = new Progress<ScanProgress>(p =>
            {
                CurrentPage = p.CurrentPage;
                TotalPages = p.TotalPages;
                StatusMessage = p.Status;
            });

            Result = await _scannerService.ScanAsync(settings, progress);

            if (Result.Success)
            {
                StatusMessage = $"Scanned {Result.Pages.Count} page(s) successfully";
            }
            else
            {
                StatusMessage = $"Scan failed: {Result.Error}";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsScanning = false;
            OnPropertyChanged(nameof(HasResult));
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        DialogResult = false;
        CloseDialog?.Invoke();
    }

    [RelayCommand]
    private void Accept()
    {
        if (HasResult)
        {
            DialogResult = true;
            CloseDialog?.Invoke();
        }
    }

    partial void OnSelectedScannerChanged(ScannerInfo? value)
    {
        ScanCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsScanningChanged(bool value)
    {
        ScanCommand.NotifyCanExecuteChanged();
    }
}

/// <summary>
/// Represents a scan quality option with display name and description.
/// </summary>
/// <param name="Quality">The scan quality enum value.</param>
/// <param name="Name">Display name for the option.</param>
/// <param name="Description">Description of the quality setting.</param>
public record ScanQualityOption(ScanQuality Quality, string Name, string Description);
