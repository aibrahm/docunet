using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using Microsoft.Extensions.Logging;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Fallback scanner service that uses file picker for document import.
/// Used on non-Windows platforms or when TWAIN is not available.
/// </summary>
public class FallbackScannerService : IScannerService
{
    private readonly ILogger<FallbackScannerService> _logger;

    /// <summary>
    /// Creates a new instance of FallbackScannerService.
    /// </summary>
    /// <param name="logger">Logger instance.</param>
    public FallbackScannerService(ILogger<FallbackScannerService> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    /// <remarks>Always returns true as file picker is always available.</remarks>
    public bool IsAvailable => true;

    /// <inheritdoc />
    public Task<IReadOnlyList<ScannerInfo>> GetScannersAsync()
    {
        // Return a single "virtual" scanner representing file import
        var scanners = new List<ScannerInfo>
        {
            new ScannerInfo("file-import", "Import from File", "System")
        };

        return Task.FromResult<IReadOnlyList<ScannerInfo>>(scanners);
    }

    /// <inheritdoc />
    public async Task<ScanResult> ScanAsync(ScanSettings settings, IProgress<ScanProgress>? progress = null)
    {
        // For file-based import, Scan and SelectAndScan are identical
        return await SelectAndScanAsync(settings, progress);
    }

    /// <inheritdoc />
    public async Task<ScanResult> SelectAndScanAsync(ScanSettings settings, IProgress<ScanProgress>? progress = null)
    {
        try
        {
            _logger.LogInformation("Opening file picker for document import");

            // Get the top-level window for the file picker
            var topLevel = GetTopLevel();
            if (topLevel == null)
            {
                _logger.LogWarning("No window available for file dialog");
                return new ScanResult
                {
                    Success = false,
                    Error = "No window available for file dialog"
                };
            }

            // Configure file picker options
            var fileTypes = new List<FilePickerFileType>
            {
                new FilePickerFileType("Documents")
                {
                    Patterns = new[] { "*.pdf", "*.tif", "*.tiff", "*.png", "*.jpg", "*.jpeg" },
                    MimeTypes = new[] { "application/pdf", "image/tiff", "image/png", "image/jpeg" }
                },
                new FilePickerFileType("PDF Documents") { Patterns = new[] { "*.pdf" } },
                new FilePickerFileType("Images") { Patterns = new[] { "*.png", "*.jpg", "*.jpeg", "*.tif", "*.tiff" } },
                new FilePickerFileType("All Files") { Patterns = new[] { "*" } }
            };

            var options = new FilePickerOpenOptions
            {
                Title = "Select Document Files",
                AllowMultiple = settings.MaxPages != 1,
                FileTypeFilter = fileTypes
            };

            // Open the file picker
            var files = await topLevel.StorageProvider.OpenFilePickerAsync(options);

            if (files.Count == 0)
            {
                _logger.LogInformation("No files selected by user");
                return new ScanResult
                {
                    Success = false,
                    Error = "No files selected"
                };
            }

            _logger.LogInformation("User selected {Count} file(s)", files.Count);

            // Process selected files
            var pages = new List<ScannedPage>();
            int pageNum = 0;

            foreach (var file in files)
            {
                // Check page limit
                if (settings.MaxPages > 0 && pageNum >= settings.MaxPages)
                {
                    _logger.LogDebug("Reached max pages limit: {MaxPages}", settings.MaxPages);
                    break;
                }

                pageNum++;
                progress?.Report(new ScanProgress(pageNum, files.Count, $"Loading {file.Name}..."));

                try
                {
                    // Read file content into memory stream
                    await using var fileStream = await file.OpenReadAsync();
                    var memoryStream = new MemoryStream();
                    await fileStream.CopyToAsync(memoryStream);
                    memoryStream.Position = 0;

                    // Determine MIME type from file extension
                    var mimeType = GetMimeType(file.Name);

                    pages.Add(new ScannedPage(memoryStream, file.Name, mimeType));
                    _logger.LogDebug("Loaded file: {FileName}, size: {Size} bytes", file.Name, memoryStream.Length);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error reading file: {FileName}", file.Name);
                    // Continue with other files
                }
            }

            if (pages.Count == 0)
            {
                return new ScanResult
                {
                    Success = false,
                    Error = "Failed to load any files"
                };
            }

            _logger.LogInformation("Successfully loaded {Count} file(s)", pages.Count);
            return new ScanResult
            {
                Success = true,
                Pages = pages
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "File import failed");
            return new ScanResult
            {
                Success = false,
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// Gets the top-level window for displaying dialogs.
    /// </summary>
    private static TopLevel? GetTopLevel()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            return TopLevel.GetTopLevel(desktop.MainWindow);
        }

        return null;
    }

    /// <summary>
    /// Determines the MIME type based on file extension.
    /// </summary>
    private static string GetMimeType(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return extension switch
        {
            ".pdf" => "application/pdf",
            ".tif" or ".tiff" => "image/tiff",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".bmp" => "image/bmp",
            ".gif" => "image/gif",
            _ => "application/octet-stream"
        };
    }
}
