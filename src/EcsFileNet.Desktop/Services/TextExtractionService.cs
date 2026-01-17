using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using UglyToad.PdfPig;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service for extracting searchable text from documents.
/// Uses native PDF extraction with OCR fallback for scanned documents.
/// </summary>
public class TextExtractionService : ITextExtractionService
{
    private readonly IOcrService _ocrService;
    private readonly ILogger<TextExtractionService> _logger;

    private static readonly string[] SupportedExtensions =
    {
        ".pdf", ".jpg", ".jpeg", ".png", ".tif", ".tiff", ".bmp"
    };

    private const int MinNativeTextLength = 50;

    public TextExtractionService(IOcrService ocrService, ILogger<TextExtractionService> logger)
    {
        _ocrService = ocrService;
        _logger = logger;
    }

    /// <inheritdoc />
    public bool IsSupported(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return false;

        var extension = Path.GetExtension(fileName)?.ToLowerInvariant();
        return Array.Exists(SupportedExtensions, ext => ext == extension);
    }

    /// <inheritdoc />
    public async Task<string> ExtractTextAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            _logger.LogWarning("ExtractTextAsync called with empty file path");
            return string.Empty;
        }

        if (!File.Exists(filePath))
        {
            _logger.LogWarning("File not found for text extraction: {FilePath}", filePath);
            return string.Empty;
        }

        var fileName = Path.GetFileName(filePath);
        if (!IsSupported(fileName))
        {
            _logger.LogDebug("File type not supported for extraction: {FileName}", fileName);
            return string.Empty;
        }

        var extension = Path.GetExtension(filePath)?.ToLowerInvariant();

        try
        {
            string extractedText;

            if (extension == ".pdf")
            {
                extractedText = await ExtractFromPdfAsync(filePath, cancellationToken);
            }
            else
            {
                // Image files - use OCR directly
                _logger.LogDebug("Using OCR for image file: {FileName}", fileName);
                extractedText = await _ocrService.ExtractTextFromImageAsync(filePath, cancellationToken);
            }

            var normalizedText = NormalizeWhitespace(extractedText);
            _logger.LogInformation(
                "Text extraction completed for {FileName}: {Length} characters",
                fileName,
                normalizedText.Length);

            return normalizedText;
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Text extraction cancelled for {FileName}", fileName);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Text extraction failed for {FileName}", fileName);
            return string.Empty;
        }
    }

    /// <summary>
    /// Extracts text from a PDF file, using native extraction first with OCR fallback.
    /// </summary>
    private async Task<string> ExtractFromPdfAsync(string pdfPath, CancellationToken cancellationToken)
    {
        var fileName = Path.GetFileName(pdfPath);

        // First try native PDF text extraction
        _logger.LogDebug("Attempting native PDF extraction for: {FileName}", fileName);
        var nativeText = await ExtractPdfTextNativeAsync(pdfPath, cancellationToken);

        if (nativeText.Length >= MinNativeTextLength)
        {
            _logger.LogDebug(
                "Native extraction successful for {FileName}: {Length} characters",
                fileName,
                nativeText.Length);
            return nativeText;
        }

        // Native extraction returned insufficient text, likely a scanned PDF
        _logger.LogDebug(
            "Native extraction returned only {Length} characters for {FileName}, falling back to OCR",
            nativeText.Length,
            fileName);

        var ocrText = await _ocrService.ExtractTextFromPdfAsync(pdfPath, cancellationToken);
        return ocrText;
    }

    /// <summary>
    /// Extracts text from a PDF using PdfPig (native text layer extraction).
    /// </summary>
    private async Task<string> ExtractPdfTextNativeAsync(string pdfPath, CancellationToken cancellationToken)
    {
        return await Task.Run(() =>
        {
            var text = new StringBuilder();
            using var document = PdfDocument.Open(pdfPath);
            foreach (var page in document.GetPages())
            {
                cancellationToken.ThrowIfCancellationRequested();
                text.AppendLine(page.Text);
            }
            return text.ToString();
        }, cancellationToken);
    }

    /// <summary>
    /// Normalizes whitespace in extracted text (trims and collapses multiple spaces).
    /// </summary>
    private static string NormalizeWhitespace(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        // Collapse multiple whitespace characters into single spaces
        var normalized = Regex.Replace(text.Trim(), @"\s+", " ");
        return normalized;
    }
}
