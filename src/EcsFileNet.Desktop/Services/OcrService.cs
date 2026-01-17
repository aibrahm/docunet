using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EcsFileNet.Desktop.Configuration;
using ImageMagick;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TesseractOCR;
using TesseractOCR.Enums;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// OCR service implementation using Tesseract and Magick.NET for image preprocessing.
/// </summary>
public class OcrService : IOcrService
{
    private readonly ILogger<OcrService> _logger;
    private readonly string _tessDataPath;
    private readonly string _languages;

    public OcrService(ILogger<OcrService> logger, IOptions<OcrSettings> options)
    {
        _logger = logger;
        var settings = options.Value;

        // Resolve tessdata path relative to application base directory
        _tessDataPath = Path.IsPathRooted(settings.TessDataPath)
            ? settings.TessDataPath
            : Path.Combine(AppContext.BaseDirectory, settings.TessDataPath);

        _languages = settings.Languages;

        _logger.LogInformation("OcrService initialized. TessDataPath: {TessDataPath}, Languages: {Languages}",
            _tessDataPath, _languages);
    }

    /// <inheritdoc />
    public bool IsConfigured()
    {
        var araPath = Path.Combine(_tessDataPath, "ara.traineddata");
        var engPath = Path.Combine(_tessDataPath, "eng.traineddata");

        var araExists = File.Exists(araPath);
        var engExists = File.Exists(engPath);

        if (!araExists || !engExists)
        {
            _logger.LogWarning("OCR not configured. ara.traineddata: {AraExists}, eng.traineddata: {EngExists}",
                araExists, engExists);
            return false;
        }

        return true;
    }

    /// <inheritdoc />
    public async Task<string> ExtractTextFromImageAsync(string imagePath, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured())
        {
            _logger.LogWarning("OCR not configured. Cannot extract text from image: {ImagePath}", imagePath);
            return string.Empty;
        }

        if (!File.Exists(imagePath))
        {
            _logger.LogWarning("Image file not found: {ImagePath}", imagePath);
            return string.Empty;
        }

        _logger.LogInformation("Starting OCR extraction for image: {ImagePath}", imagePath);

        string? preprocessedPath = null;

        try
        {
            // Preprocess image
            preprocessedPath = await PreprocessImageAsync(imagePath, cancellationToken);

            // Run OCR
            var text = await RunTesseractAsync(preprocessedPath, cancellationToken);

            _logger.LogInformation("OCR extraction completed. Image: {ImagePath}, Text length: {TextLength}",
                imagePath, text.Length);

            return text;
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("OCR extraction cancelled for image: {ImagePath}", imagePath);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during OCR extraction for image: {ImagePath}", imagePath);
            return string.Empty;
        }
        finally
        {
            // Clean up temp file
            if (preprocessedPath != null && File.Exists(preprocessedPath))
            {
                try
                {
                    File.Delete(preprocessedPath);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete temp file: {TempPath}", preprocessedPath);
                }
            }
        }
    }

    /// <inheritdoc />
    public async Task<string> ExtractTextFromPdfAsync(string pdfPath, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured())
        {
            _logger.LogWarning("OCR not configured. Cannot extract text from PDF: {PdfPath}", pdfPath);
            return string.Empty;
        }

        if (!File.Exists(pdfPath))
        {
            _logger.LogWarning("PDF file not found: {PdfPath}", pdfPath);
            return string.Empty;
        }

        _logger.LogInformation("Starting OCR extraction for PDF: {PdfPath}", pdfPath);

        var tempFiles = new List<string>();

        try
        {
            var textBuilder = new StringBuilder();

            // Read PDF pages as images using Magick.NET
            var settings = new MagickReadSettings
            {
                Density = new Density(300, 300) // 300 DPI for better OCR accuracy
            };

            using var images = new MagickImageCollection();
            await Task.Run(() => images.Read(pdfPath, settings), cancellationToken);

            _logger.LogInformation("PDF has {PageCount} pages", images.Count);

            for (int i = 0; i < images.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var pageImage = images[i];
                var pageNumber = i + 1;

                // Save page to temp file
                var tempPagePath = Path.Combine(Path.GetTempPath(), $"ocr_pdf_page_{Guid.NewGuid()}.png");
                tempFiles.Add(tempPagePath);

                await Task.Run(() => pageImage.Write(tempPagePath), cancellationToken);

                // Extract text from page
                var pageText = await ExtractTextFromImageAsync(tempPagePath, cancellationToken);

                if (!string.IsNullOrWhiteSpace(pageText))
                {
                    if (textBuilder.Length > 0)
                    {
                        textBuilder.AppendLine();
                        textBuilder.AppendLine($"--- Page {pageNumber} ---");
                        textBuilder.AppendLine();
                    }
                    textBuilder.Append(pageText);
                }

                _logger.LogDebug("Processed PDF page {PageNumber}/{TotalPages}", pageNumber, images.Count);
            }

            var fullText = textBuilder.ToString();

            _logger.LogInformation("OCR extraction completed for PDF: {PdfPath}, Text length: {TextLength}",
                pdfPath, fullText.Length);

            return fullText;
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("OCR extraction cancelled for PDF: {PdfPath}", pdfPath);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during OCR extraction for PDF: {PdfPath}", pdfPath);
            return string.Empty;
        }
        finally
        {
            // Clean up temp files
            foreach (var tempFile in tempFiles)
            {
                if (File.Exists(tempFile))
                {
                    try
                    {
                        File.Delete(tempFile);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to delete temp file: {TempPath}", tempFile);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Preprocesses an image for better OCR accuracy.
    /// </summary>
    private async Task<string> PreprocessImageAsync(string imagePath, CancellationToken cancellationToken)
    {
        var preprocessedPath = Path.Combine(Path.GetTempPath(), $"ocr_preprocessed_{Guid.NewGuid()}.png");

        await Task.Run(() =>
        {
            using var image = new MagickImage(imagePath);

            // Deskew (straighten rotated scans)
            image.Deskew(new Percentage(40));

            // Convert to grayscale
            image.Grayscale();

            // Adaptive threshold for varied lighting
            image.AdaptiveThreshold(15, 15, new Percentage(10));

            // Despeckle (remove noise)
            image.Despeckle();

            // Sharpen
            image.Sharpen(0, 1);

            // Save preprocessed image
            image.Write(preprocessedPath);
        }, cancellationToken);

        return preprocessedPath;
    }

    /// <summary>
    /// Runs Tesseract OCR on the specified image.
    /// </summary>
    private async Task<string> RunTesseractAsync(string imagePath, CancellationToken cancellationToken)
    {
        return await Task.Run(() =>
        {
            using var engine = new Engine(_tessDataPath, _languages, EngineMode.Default);
            using var image = TesseractOCR.Pix.Image.LoadFromFile(imagePath);
            using var page = engine.Process(image, PageSegMode.Auto);

            return page.Text ?? string.Empty;
        }, cancellationToken);
    }
}
