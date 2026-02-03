using System;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service interface for generating QR codes for documents.
/// </summary>
public interface IQrCodeService
{
    /// <summary>
    /// Generates a QR code image containing the specified content.
    /// </summary>
    /// <param name="content">The content to encode (URL or barcode)</param>
    /// <param name="size">QR code size in pixels (default: 150)</param>
    /// <returns>An Avalonia Bitmap containing the QR code</returns>
    Bitmap GenerateQrCode(string content, int size = 150);

    /// <summary>
    /// Generates a printable page with document info and QR code.
    /// </summary>
    /// <param name="documentId">The document ID</param>
    /// <param name="referenceNumber">The document reference number</param>
    /// <param name="barcode">The document barcode</param>
    /// <param name="subject">The document subject/title</param>
    /// <param name="baseUrl">Optional base URL for generating document links</param>
    /// <returns>An Avalonia Bitmap containing the printable QR page</returns>
    Bitmap GeneratePrintableQrPage(
        Guid documentId,
        string referenceNumber,
        string barcode,
        string subject,
        string? baseUrl = null);
}
