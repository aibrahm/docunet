using System.Threading;
using System.Threading.Tasks;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service interface for OCR text extraction from images.
/// </summary>
public interface IOcrService
{
    /// <summary>
    /// Extracts text from an image file using OCR.
    /// Supports Arabic and English text.
    /// </summary>
    /// <param name="imagePath">Full path to the image file.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Extracted text, or empty string if extraction fails.</returns>
    Task<string> ExtractTextFromImageAsync(string imagePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Extracts text from a PDF file using OCR (for scanned PDFs).
    /// Converts each page to an image and runs OCR.
    /// </summary>
    /// <param name="pdfPath">Full path to the PDF file.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Extracted text from all pages, or empty string if extraction fails.</returns>
    Task<string> ExtractTextFromPdfAsync(string pdfPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if OCR is properly configured (tessdata files present).
    /// </summary>
    /// <returns>True if OCR is ready to use.</returns>
    bool IsConfigured();
}
