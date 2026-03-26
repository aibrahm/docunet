using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using EcsFileNet.Desktop.Models;
using ImageMagick;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using UglyToad.PdfPig;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service for rendering document pages to Avalonia bitmaps.
/// Supports PDF, TIFF, and common image formats.
/// </summary>
public class DocumentRenderService : IDocumentRenderService
{
    private readonly ILogger<DocumentRenderService> _logger;

    /// <summary>
    /// Semaphore to serialize PDFium calls - PDFium is NOT thread-safe.
    /// </summary>
    private static readonly SemaphoreSlim PdfRenderLock = new(1, 1);

    /// <summary>
    /// Supported MIME types for rendering.
    /// </summary>
    private static readonly List<string> SupportedTypes = new()
    {
        "application/pdf",
        "image/tiff",
        "image/tif",
        "image/png",
        "image/jpeg",
        "image/jpg",
        "image/gif",
        "image/bmp",
        "image/webp"
    };

    /// <inheritdoc />
    public IReadOnlyList<string> SupportedMimeTypes => SupportedTypes.AsReadOnly();

    public DocumentRenderService(ILogger<DocumentRenderService> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public bool CanRender(string mimeType)
    {
        if (string.IsNullOrEmpty(mimeType))
            return false;

        var normalized = mimeType.ToLowerInvariant().Trim();
        return SupportedTypes.Contains(normalized);
    }

    /// <inheritdoc />
    public async Task<int> GetPageCountAsync(string filePath)
    {
        if (string.IsNullOrEmpty(filePath))
            throw new ArgumentNullException(nameof(filePath));

        if (!File.Exists(filePath))
            throw new FileNotFoundException("Document file not found.", filePath);

        var mimeType = GetMimeTypeFromExtension(filePath);
        await using var stream = File.OpenRead(filePath);
        return await GetPageCountInternalAsync(stream, mimeType);
    }

    /// <inheritdoc />
    public async Task<int> GetPageCountAsync(Stream stream, string mimeType)
    {
        if (stream == null)
            throw new ArgumentNullException(nameof(stream));

        if (string.IsNullOrEmpty(mimeType))
            throw new ArgumentNullException(nameof(mimeType));

        // If the stream supports seeking, use it directly; otherwise copy
        if (stream.CanSeek)
        {
            stream.Position = 0;
            return await GetPageCountInternalAsync(stream, mimeType);
        }

        using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream);
        memoryStream.Position = 0;
        return await GetPageCountInternalAsync(memoryStream, mimeType);
    }

    private async Task<int> GetPageCountInternalAsync(Stream stream, string mimeType)
    {
        var normalized = mimeType.ToLowerInvariant().Trim();

        if (normalized == "application/pdf")
        {
            return await GetPdfPageCountAsync(stream);
        }

        if (normalized is "image/tiff" or "image/tif")
        {
            return await GetTiffPageCountAsync(stream);
        }

        // Single-page images
        if (IsSinglePageImage(normalized))
        {
            return 1;
        }

        throw new NotSupportedException($"MIME type '{mimeType}' is not supported for rendering.");
    }

    /// <inheritdoc />
    public async Task<PageRenderResult> RenderPageAsync(string filePath, int pageNumber, int dpi = 150)
    {
        if (string.IsNullOrEmpty(filePath))
            throw new ArgumentNullException(nameof(filePath));

        if (!File.Exists(filePath))
            throw new FileNotFoundException("Document file not found.", filePath);

        if (pageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be 1 or greater.");

        var mimeType = GetMimeTypeFromExtension(filePath);
        await using var stream = File.OpenRead(filePath);
        return await RenderPageInternalAsync(stream, mimeType, pageNumber, dpi);
    }

    /// <inheritdoc />
    public async Task<PageRenderResult> RenderPageAsync(Stream stream, string mimeType, int pageNumber, int dpi = 150)
    {
        if (stream == null)
            throw new ArgumentNullException(nameof(stream));

        if (string.IsNullOrEmpty(mimeType))
            throw new ArgumentNullException(nameof(mimeType));

        if (pageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be 1 or greater.");

        // If the stream supports seeking, use it directly; otherwise copy
        if (stream.CanSeek)
        {
            stream.Position = 0;
            return await RenderPageInternalAsync(stream, mimeType, pageNumber, dpi);
        }

        using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream);
        memoryStream.Position = 0;
        return await RenderPageInternalAsync(memoryStream, mimeType, pageNumber, dpi);
    }

    private async Task<PageRenderResult> RenderPageInternalAsync(Stream stream, string mimeType, int pageNumber, int dpi)
    {
        var normalized = mimeType.ToLowerInvariant().Trim();

        _logger.LogDebug("Rendering page {PageNumber} for MIME type {MimeType} at {Dpi} DPI",
            pageNumber, normalized, dpi);

        if (normalized == "application/pdf")
        {
            return await RenderPdfPageAsync(stream, pageNumber, dpi);
        }

        if (normalized is "image/tiff" or "image/tif")
        {
            return await RenderTiffPageAsync(stream, pageNumber, dpi);
        }

        if (IsSinglePageImage(normalized))
        {
            if (pageNumber != 1)
                throw new ArgumentOutOfRangeException(nameof(pageNumber),
                    $"Single-page images only have page 1, requested page {pageNumber}.");

            return await RenderSingleImageAsync(stream, dpi);
        }

        throw new NotSupportedException($"MIME type '{mimeType}' is not supported for rendering.");
    }

    private async Task<int> GetPdfPageCountAsync(Stream stream)
    {
        return await Task.Run(() =>
        {
            using var pdf = PdfDocument.Open(stream);
            return pdf.NumberOfPages;
        });
    }

    private async Task<int> GetTiffPageCountAsync(Stream stream)
    {
        return await Task.Run(() =>
        {
            using var image = Image.Load<Rgba32>(stream);
            return image.Frames.Count;
        });
    }

    private async Task<PageRenderResult> RenderPdfPageAsync(Stream stream, int pageNumber, int dpi)
    {
        await PdfRenderLock.WaitAsync();
        try
        {
            return await Task.Run(() =>
            {
                var pageIndex = pageNumber - 1;
                var settings = new MagickReadSettings
                {
                    Density = new Density(dpi),
                    FrameIndex = (uint)pageIndex,
                    FrameCount = 1
                };

                using var image = new MagickImage();
                image.Read(stream, settings);

                // Get original dimensions at 72 DPI
                var originalWidth = (int)(image.Width * 72.0 / dpi);
                var originalHeight = (int)(image.Height * 72.0 / dpi);

                // Convert to PNG for Avalonia bitmap
                image.Format = MagickFormat.Png;
                using var ms = new MemoryStream();
                image.Write(ms);
                ms.Position = 0;

                var avaloniaBitmap = new Avalonia.Media.Imaging.Bitmap(ms);

                return new PageRenderResult
                {
                    PageNumber = pageNumber,
                    Bitmap = avaloniaBitmap,
                    OriginalWidth = originalWidth,
                    OriginalHeight = originalHeight,
                    RenderedWidth = (int)image.Width,
                    RenderedHeight = (int)image.Height
                };
            });
        }
        finally
        {
            PdfRenderLock.Release();
        }
    }

    private async Task<PageRenderResult> RenderTiffPageAsync(Stream stream, int pageNumber, int dpi)
    {
        return await Task.Run(() =>
        {
            using var image = Image.Load<Rgba32>(stream);

            if (pageNumber > image.Frames.Count)
                throw new ArgumentOutOfRangeException(nameof(pageNumber),
                    $"Page {pageNumber} does not exist. TIFF has {image.Frames.Count} pages.");

            // Clone the requested frame
            using var frame = image.Frames.CloneFrame(pageNumber - 1);

            // Calculate scaling for DPI (assuming source is 72 DPI)
            var scale = dpi / 72.0;
            var originalWidth = frame.Width;
            var originalHeight = frame.Height;

            // For TIFF, we use the frame as-is (already at native resolution)
            // The RenderedWidth/Height will reflect the actual bitmap dimensions
            var avaloniaBitmap = ImageSharpToAvaloniaBitmap(frame);

            return new PageRenderResult
            {
                PageNumber = pageNumber,
                Bitmap = avaloniaBitmap,
                OriginalWidth = originalWidth,
                OriginalHeight = originalHeight,
                RenderedWidth = originalWidth,
                RenderedHeight = originalHeight
            };
        });
    }

    private async Task<PageRenderResult> RenderSingleImageAsync(Stream stream, int dpi)
    {
        return await Task.Run(() =>
        {
            using var image = Image.Load<Rgba32>(stream);

            var originalWidth = image.Width;
            var originalHeight = image.Height;

            var avaloniaBitmap = ImageSharpToAvaloniaBitmap(image);

            return new PageRenderResult
            {
                PageNumber = 1,
                Bitmap = avaloniaBitmap,
                OriginalWidth = originalWidth,
                OriginalHeight = originalHeight,
                RenderedWidth = originalWidth,
                RenderedHeight = originalHeight
            };
        });
    }

    /// <summary>
    /// Converts ImageSharp image to Avalonia bitmap using PNG encoding.
    /// </summary>
    private static Avalonia.Media.Imaging.Bitmap ImageSharpToAvaloniaBitmap(Image image)
    {
        using var ms = new MemoryStream();
        image.SaveAsPng(ms);
        ms.Position = 0;
        return new Avalonia.Media.Imaging.Bitmap(ms);
    }

    private static bool IsSinglePageImage(string mimeType)
    {
        return mimeType is "image/png" or "image/jpeg" or "image/jpg"
            or "image/gif" or "image/bmp" or "image/webp";
    }

    private static string GetMimeTypeFromExtension(string filePath)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        return extension switch
        {
            ".pdf" => "application/pdf",
            ".tiff" or ".tif" => "image/tiff",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            ".bmp" => "image/bmp",
            ".webp" => "image/webp",
            _ => throw new NotSupportedException($"File extension '{extension}' is not supported for rendering.")
        };
    }
}
