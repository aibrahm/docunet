using System.Threading;
using System.Threading.Tasks;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service interface for extracting searchable text from documents.
/// Coordinates native PDF extraction with OCR fallback.
/// </summary>
public interface ITextExtractionService
{
    /// <summary>
    /// Extracts text from a document file.
    /// Uses native extraction for PDFs with text layers, OCR for scanned documents and images.
    /// </summary>
    /// <param name="filePath">Full path to the file.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Extracted text, or empty string if extraction fails.</returns>
    Task<string> ExtractTextAsync(string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if the file type is supported for text extraction.
    /// </summary>
    /// <param name="fileName">File name with extension.</param>
    /// <returns>True if the file type can be processed.</returns>
    bool IsSupported(string fileName);
}
