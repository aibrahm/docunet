namespace EcsFileNet.Server.Services;

/// <summary>
/// Service for PDF manipulation operations (stamping, page operations).
/// </summary>
public interface IPdfService
{
    /// <summary>
    /// Stamps a barcode image onto page 1 of a PDF at the given position.
    /// Coordinates are percentages of page dimensions (0-1 range).
    /// </summary>
    /// <param name="pdfStream">The source PDF stream.</param>
    /// <param name="barcodeImage">The barcode image as PNG bytes.</param>
    /// <param name="xPercent">X position as percentage of page width (0-1).</param>
    /// <param name="yPercent">Y position as percentage of page height (0-1).</param>
    /// <param name="widthPercent">Width as percentage of page width (0-1).</param>
    /// <param name="heightPercent">Height as percentage of page height (0-1).</param>
    /// <returns>A new PDF stream with the barcode stamped on page 1.</returns>
    Task<Stream> StampBarcodeAsync(Stream pdfStream, byte[] barcodeImage, double xPercent, double yPercent, double widthPercent, double heightPercent);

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
}
