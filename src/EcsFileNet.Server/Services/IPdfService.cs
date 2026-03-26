namespace EcsFileNet.Server.Services;

/// <summary>
/// Service for PDF manipulation operations (stamping, page operations).
/// </summary>
public interface IPdfService
{
    /// <summary>
    /// Replaces page 1 of the original PDF with new content.
    /// The new content can be a single-page PDF or an image (JPEG/PNG — converted to a PDF page).
    /// </summary>
    /// <param name="originalPdf">The source PDF stream.</param>
    /// <param name="newPageContent">The replacement content (PDF or image).</param>
    /// <returns>A new PDF stream with page 1 replaced.</returns>
    Task<Stream> ReplacePageOneAsync(Stream originalPdf, Stream newPageContent);

    /// <summary>
    /// Extracts page 1 from a PDF as a separate single-page PDF.
    /// </summary>
    /// <param name="pdfStream">The source PDF stream.</param>
    /// <returns>A single-page PDF stream containing only page 1.</returns>
    Task<Stream> ExtractPageOneAsync(Stream pdfStream);

    /// <summary>
    /// Stamps a barcode label image onto page 1 at the given position (percentages of page size).
    /// </summary>
    Task<Stream> StampBarcodeAsync(Stream pdfStream, byte[] labelImage, double xPct, double yPct, double wPct, double hPct);
}
