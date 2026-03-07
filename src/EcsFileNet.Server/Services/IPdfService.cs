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
}
