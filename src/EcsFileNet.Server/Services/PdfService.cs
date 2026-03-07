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

    /// <inheritdoc />
    public Task<Stream> ReplacePageOneAsync(Stream originalPdf, Stream newPageContent)
    {
        return Task.Run(() =>
        {
            // Copy newPageContent into a MemoryStream so we can try parsing it as PDF
            var contentMs = new MemoryStream();
            newPageContent.CopyTo(contentMs);
            contentMs.Position = 0;

            PdfDocument newPageDoc;
            bool isImage = false;

            try
            {
                // Try to open as PDF
                newPageDoc = PdfReader.Open(contentMs, PdfDocumentOpenMode.Import);
                if (newPageDoc.PageCount == 0)
                    throw new InvalidOperationException("Replacement PDF has no pages.");
            }
            catch (Exception)
            {
                // Not a valid PDF — treat as image
                isImage = true;
                contentMs.Position = 0;

                // Create a temporary PDF with the image drawn to fill the page
                newPageDoc = new PdfDocument();
                var imgPage = newPageDoc.AddPage();

                // Get original page 1 dimensions to match size
                originalPdf.Position = 0;
                var tempOriginal = PdfReader.Open(originalPdf, PdfDocumentOpenMode.Import);
                imgPage.Width = tempOriginal.Pages[0].Width;
                imgPage.Height = tempOriginal.Pages[0].Height;
                originalPdf.Position = 0;

                using var gfx = XGraphics.FromPdfPage(imgPage);
                var xImage = XImage.FromStream(contentMs);
                gfx.DrawImage(xImage, 0, 0, imgPage.Width.Point, imgPage.Height.Point);

                // Save the temp doc to a stream and re-open for import
                var tempStream = new MemoryStream();
                newPageDoc.Save(tempStream, false);
                tempStream.Position = 0;
                newPageDoc = PdfReader.Open(tempStream, PdfDocumentOpenMode.Import);
            }

            // Open original for modification
            var document = PdfReader.Open(originalPdf, PdfDocumentOpenMode.Modify);

            // Get the replacement page (first page of the new content)
            var replacementPage = newPageDoc.Pages[0];

            // Remove original page 1 and insert the new one
            document.Pages.RemoveAt(0);
            document.Pages.Insert(0, replacementPage);

            _logger.LogInformation("Replaced page 1 of PDF ({PageCount} total pages, image source: {IsImage})",
                document.PageCount, isImage);

            var outputStream = new MemoryStream();
            document.Save(outputStream, false);
            outputStream.Position = 0;

            return (Stream)outputStream;
        });
    }

    /// <inheritdoc />
    public Task<Stream> ExtractPageOneAsync(Stream pdfStream)
    {
        return Task.Run(() =>
        {
            var source = PdfReader.Open(pdfStream, PdfDocumentOpenMode.Import);
            if (source.PageCount == 0)
                throw new InvalidOperationException("PDF has no pages to extract.");

            var extractedDoc = new PdfDocument();
            extractedDoc.AddPage(source.Pages[0]);

            _logger.LogInformation("Extracted page 1 from PDF ({SourcePages} total pages)", source.PageCount);

            var outputStream = new MemoryStream();
            extractedDoc.Save(outputStream, false);
            outputStream.Position = 0;

            return (Stream)outputStream;
        });
    }
}
