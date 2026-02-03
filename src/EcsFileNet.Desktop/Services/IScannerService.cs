using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service interface for scanner operations including TWAIN scanners and file import fallback.
/// </summary>
public interface IScannerService
{
    /// <summary>
    /// Indicates whether scanner functionality is available on the current platform.
    /// </summary>
    bool IsAvailable { get; }

    /// <summary>
    /// Gets all available scanners on the system.
    /// </summary>
    Task<IReadOnlyList<ScannerInfo>> GetScannersAsync();

    /// <summary>
    /// Scans using the specified or default scanner.
    /// </summary>
    /// <param name="settings">Scan settings including quality and page options.</param>
    /// <param name="progress">Optional progress reporter.</param>
    Task<ScanResult> ScanAsync(ScanSettings settings, IProgress<ScanProgress>? progress = null);

    /// <summary>
    /// Shows scanner selection dialog and then scans.
    /// </summary>
    /// <param name="settings">Scan settings including quality and page options.</param>
    /// <param name="progress">Optional progress reporter.</param>
    Task<ScanResult> SelectAndScanAsync(ScanSettings settings, IProgress<ScanProgress>? progress = null);
}

/// <summary>
/// Information about a scanner device.
/// </summary>
/// <param name="Id">Unique identifier for the scanner.</param>
/// <param name="Name">Display name of the scanner.</param>
/// <param name="Manufacturer">Scanner manufacturer name.</param>
public record ScannerInfo(string Id, string Name, string Manufacturer);

/// <summary>
/// Settings for a scan operation.
/// </summary>
public record ScanSettings
{
    /// <summary>
    /// Optional scanner ID to use. If null, the default scanner is used.
    /// </summary>
    public string? ScannerId { get; init; }

    /// <summary>
    /// Scan quality (DPI resolution).
    /// </summary>
    public ScanQuality Quality { get; init; } = ScanQuality.Medium;

    /// <summary>
    /// Whether to use the automatic document feeder (ADF).
    /// </summary>
    public bool UseAdf { get; init; } = false;

    /// <summary>
    /// Whether to scan both sides (duplex mode).
    /// </summary>
    public bool Duplex { get; init; } = false;

    /// <summary>
    /// Maximum number of pages to scan. 0 means unlimited.
    /// </summary>
    public int MaxPages { get; init; } = 1;
}

/// <summary>
/// Scan quality presets mapped to DPI values.
/// </summary>
public enum ScanQuality
{
    /// <summary>100 DPI - fast, smaller files.</summary>
    Low = 100,

    /// <summary>200 DPI - balanced (default).</summary>
    Medium = 200,

    /// <summary>300 DPI - high quality.</summary>
    High = 300,

    /// <summary>400 DPI - archival quality.</summary>
    Archive = 400
}

/// <summary>
/// Progress information during a scan operation.
/// </summary>
/// <param name="CurrentPage">The current page being scanned (1-based).</param>
/// <param name="TotalPages">Total pages expected, or null if unknown.</param>
/// <param name="Status">Human-readable status message.</param>
public record ScanProgress(int CurrentPage, int? TotalPages, string Status);

/// <summary>
/// Result of a scan operation.
/// </summary>
public record ScanResult
{
    /// <summary>
    /// Whether the scan completed successfully.
    /// </summary>
    public bool Success { get; init; }

    /// <summary>
    /// Error message if the scan failed.
    /// </summary>
    public string? Error { get; init; }

    /// <summary>
    /// List of scanned pages.
    /// </summary>
    public IReadOnlyList<ScannedPage> Pages { get; init; } = Array.Empty<ScannedPage>();
}

/// <summary>
/// A single scanned page with its image data.
/// </summary>
/// <param name="ImageStream">Stream containing the scanned image data.</param>
/// <param name="SuggestedFileName">Suggested file name for saving.</param>
/// <param name="MimeType">MIME type of the image (e.g., image/png, image/jpeg).</param>
public record ScannedPage(Stream ImageStream, string SuggestedFileName, string MimeType);
