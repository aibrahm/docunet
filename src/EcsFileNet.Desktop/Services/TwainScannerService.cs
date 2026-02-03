using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

#if WINDOWS
using NTwain;
using NTwain.Data;
#endif

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// TWAIN-based scanner service for Windows platforms.
/// Uses NTwain library to interface with TWAIN-compatible scanners.
/// </summary>
public class TwainScannerService : IScannerService, IDisposable
{
    private readonly ILogger<TwainScannerService> _logger;
#if WINDOWS
    private TwainSession? _session;
    private bool _sessionInitialized;
#endif
    private bool _disposed;

    /// <summary>
    /// Creates a new instance of TwainScannerService.
    /// </summary>
    /// <param name="logger">Logger instance.</param>
    public TwainScannerService(ILogger<TwainScannerService> logger)
    {
        _logger = logger;
        InitializeSession();
    }

    /// <inheritdoc />
    public bool IsAvailable
    {
        get
        {
#if WINDOWS
            return OperatingSystem.IsWindows() && _sessionInitialized && _session?.State >= 3;
#else
            return false;
#endif
        }
    }

    private void InitializeSession()
    {
#if WINDOWS
        try
        {
            if (!OperatingSystem.IsWindows())
            {
                _logger.LogWarning("TWAIN is only available on Windows");
                return;
            }

            // Create identity for this application
            var appId = TWIdentity.CreateFromAssembly(DataGroups.Image, Assembly.GetExecutingAssembly());

            // Initialize TWAIN session
            _session = new TwainSession(appId);

            // Subscribe to events
            _session.TransferReady += OnTransferReady;
            _session.DataTransferred += OnDataTransferred;
            _session.TransferError += OnTransferError;
            _session.SourceDisabled += OnSourceDisabled;

            // Open the Data Source Manager (DSM)
            var result = _session.Open();
            if (result == ReturnCode.Success)
            {
                _sessionInitialized = true;
                _logger.LogInformation("TWAIN session initialized successfully");
            }
            else
            {
                _logger.LogWarning("Failed to initialize TWAIN session: {Result}", result);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing TWAIN session");
        }
#else
        _logger.LogInformation("TWAIN not available on this platform");
#endif
    }

#if WINDOWS
    private TaskCompletionSource<ScanResult>? _scanTcs;
    private List<ScannedPage> _scannedPages = new();
    private IProgress<ScanProgress>? _currentProgress;
    private int _currentPage;

    private void OnTransferReady(object? sender, TransferReadyEventArgs e)
    {
        _logger.LogDebug("Transfer ready, pending transfers: {Count}", e.PendingTransferCount);
    }

    private void OnDataTransferred(object? sender, DataTransferredEventArgs e)
    {
        try
        {
            _currentPage++;
            _currentProgress?.Report(new ScanProgress(_currentPage, null, $"Scanning page {_currentPage}..."));

            if (e.NativeData != IntPtr.Zero)
            {
                // Convert native DIB handle to image stream
                using var dibStream = e.GetNativeImageStream();
                if (dibStream != null)
                {
                    var memoryStream = new MemoryStream();
                    dibStream.CopyTo(memoryStream);
                    memoryStream.Position = 0;

                    var fileName = $"Scan_{DateTime.Now:yyyyMMdd_HHmmss}_{_currentPage:D3}.png";
                    _scannedPages.Add(new ScannedPage(memoryStream, fileName, "image/png"));

                    _logger.LogDebug("Page {Page} transferred, size: {Size} bytes", _currentPage, memoryStream.Length);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing transferred image");
        }
    }

    private void OnTransferError(object? sender, TransferErrorEventArgs e)
    {
        _logger.LogError("Transfer error: {Code}", e.ReturnCode);
        _scanTcs?.TrySetResult(new ScanResult
        {
            Success = false,
            Error = $"Scanner transfer error: {e.ReturnCode}"
        });
    }

    private void OnSourceDisabled(object? sender, EventArgs e)
    {
        _logger.LogDebug("Source disabled, scan complete");

        if (_scannedPages.Count > 0)
        {
            _scanTcs?.TrySetResult(new ScanResult
            {
                Success = true,
                Pages = _scannedPages.ToList()
            });
        }
        else
        {
            _scanTcs?.TrySetResult(new ScanResult
            {
                Success = false,
                Error = "No pages were scanned"
            });
        }
    }
#endif

    /// <inheritdoc />
    public Task<IReadOnlyList<ScannerInfo>> GetScannersAsync()
    {
#if WINDOWS
        if (!IsAvailable || _session == null)
        {
            return Task.FromResult<IReadOnlyList<ScannerInfo>>(Array.Empty<ScannerInfo>());
        }

        return Task.Run(() =>
        {
            try
            {
                var sources = _session.GetSources().ToList();
                var scanners = sources.Select(s => new ScannerInfo(
                    s.Name,
                    s.Name,
                    s.Manufacturer ?? "Unknown"
                )).ToList();

                _logger.LogInformation("Found {Count} TWAIN sources", scanners.Count);
                return (IReadOnlyList<ScannerInfo>)scanners;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enumerating scanners");
                return Array.Empty<ScannerInfo>();
            }
        });
#else
        return Task.FromResult<IReadOnlyList<ScannerInfo>>(Array.Empty<ScannerInfo>());
#endif
    }

    /// <inheritdoc />
    public async Task<ScanResult> ScanAsync(ScanSettings settings, IProgress<ScanProgress>? progress = null)
    {
#if WINDOWS
        if (!IsAvailable || _session == null)
        {
            return new ScanResult { Success = false, Error = "Scanner service not available" };
        }

        try
        {
            // Find and open the data source
            DataSource? source = null;

            if (!string.IsNullOrEmpty(settings.ScannerId))
            {
                source = _session.GetSources().FirstOrDefault(s => s.Name == settings.ScannerId);
            }
            else
            {
                source = _session.DefaultSource;
            }

            if (source == null)
            {
                return new ScanResult { Success = false, Error = "No scanner source found" };
            }

            var openResult = source.Open();
            if (openResult != ReturnCode.Success)
            {
                return new ScanResult { Success = false, Error = $"Failed to open scanner: {openResult}" };
            }

            try
            {
                // Configure scan settings
                ConfigureScanSettings(source, settings);

                // Reset scan state
                _scannedPages = new List<ScannedPage>();
                _currentPage = 0;
                _currentProgress = progress;
                _scanTcs = new TaskCompletionSource<ScanResult>();

                progress?.Report(new ScanProgress(0, null, "Starting scan..."));

                // Enable the source (starts scanning)
                var enableResult = source.Enable(SourceEnableMode.NoUI, false, IntPtr.Zero);
                if (enableResult != ReturnCode.Success)
                {
                    return new ScanResult { Success = false, Error = $"Failed to start scan: {enableResult}" };
                }

                // Wait for scan to complete
                using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(5));
                cts.Token.Register(() => _scanTcs.TrySetResult(new ScanResult
                {
                    Success = false,
                    Error = "Scan timed out"
                }));

                return await _scanTcs.Task;
            }
            finally
            {
                source.Close();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during scan operation");
            return new ScanResult { Success = false, Error = ex.Message };
        }
#else
        return await Task.FromResult(new ScanResult { Success = false, Error = "TWAIN not available on this platform" });
#endif
    }

#if WINDOWS
    private void ConfigureScanSettings(DataSource source, ScanSettings settings)
    {
        try
        {
            // Set DPI (resolution)
            var dpi = (int)settings.Quality;
            var xRes = source.Capabilities.ICapXResolution;
            var yRes = source.Capabilities.ICapYResolution;

            if (xRes.IsSupported)
            {
                xRes.SetValue(dpi);
            }
            if (yRes.IsSupported)
            {
                yRes.SetValue(dpi);
            }

            // Set ADF (document feeder) mode
            var feederEnabled = source.Capabilities.CapFeederEnabled;
            if (feederEnabled.IsSupported && settings.UseAdf)
            {
                feederEnabled.SetValue(true);
            }

            // Set duplex mode
            var duplexEnabled = source.Capabilities.CapDuplexEnabled;
            if (duplexEnabled.IsSupported && settings.Duplex)
            {
                duplexEnabled.SetValue(true);
            }

            _logger.LogDebug("Scanner configured: DPI={Dpi}, ADF={Adf}, Duplex={Duplex}",
                dpi, settings.UseAdf, settings.Duplex);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not configure all scanner settings, using defaults");
        }
    }
#endif

    /// <inheritdoc />
    public async Task<ScanResult> SelectAndScanAsync(ScanSettings settings, IProgress<ScanProgress>? progress = null)
    {
#if WINDOWS
        if (!IsAvailable || _session == null)
        {
            return new ScanResult { Success = false, Error = "Scanner service not available" };
        }

        try
        {
            // Show TWAIN source selection dialog
            var source = _session.ShowSourceSelector();
            if (source == null)
            {
                return new ScanResult { Success = false, Error = "No scanner selected" };
            }

            // Update settings with selected scanner ID and scan
            var updatedSettings = settings with { ScannerId = source.Name };
            return await ScanAsync(updatedSettings, progress);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in SelectAndScanAsync");
            return new ScanResult { Success = false, Error = ex.Message };
        }
#else
        return await Task.FromResult(new ScanResult { Success = false, Error = "TWAIN not available on this platform" });
#endif
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

#if WINDOWS
        if (_session != null)
        {
            try
            {
                _session.TransferReady -= OnTransferReady;
                _session.DataTransferred -= OnDataTransferred;
                _session.TransferError -= OnTransferError;
                _session.SourceDisabled -= OnSourceDisabled;
                _session.Close();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error closing TWAIN session");
            }
            _session = null;
        }
#endif
    }
}
