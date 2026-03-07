using PdfSharpCore = PdfSharp;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Drawing;

namespace EcsFileNet.Server.Services;

/// <summary>
/// PDF manipulation service using PDFSharp.
/// </summary>
public class PdfService : IPdfService
{
    private readonly ILogger<PdfService> _logger;

    public PdfService(ILogger<PdfService> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public Task<Stream> StampBarcodeAsync(Stream pdfStream, byte[] barcodeImage, double xPercent, double yPercent, double widthPercent, double heightPercent)
    {
        // PDFSharp operations are synchronous, wrap in Task.Run to avoid blocking
        return Task.Run(() =>
        {
            // Open the PDF document from the input stream
            var document = PdfReader.Open(pdfStream, PdfDocumentOpenMode.Modify);
            var page = document.Pages[0];

            // Convert percentage coordinates to PDF points
            double pageWidth = page.Width.Point;
            double pageHeight = page.Height.Point;

            double x = pageWidth * xPercent;
            double y = pageHeight * yPercent;
            double width = pageWidth * widthPercent;
            double height = pageHeight * heightPercent;

            // Draw the barcode image onto page 1
            using var gfx = XGraphics.FromPdfPage(page);
            using var barcodeStream = new MemoryStream(barcodeImage);
            var xImage = XImage.FromStream(barcodeStream);

            gfx.DrawImage(xImage, x, y, width, height);

            _logger.LogInformation(
                "Stamped barcode on page 1 at ({X:F1}, {Y:F1}) size ({W:F1} x {H:F1}) points",
                x, y, width, height);

            // Save to a new memory stream
            var outputStream = new MemoryStream();
            document.Save(outputStream, false);
            outputStream.Position = 0;

            return (Stream)outputStream;
        });
    }
}
