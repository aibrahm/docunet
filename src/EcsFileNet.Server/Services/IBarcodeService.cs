namespace EcsFileNet.Server.Services;

public interface IBarcodeService
{
    /// <summary>
    /// Generates a complete barcode label image (PNG) with header, Code 128 barcode, identifier text, reference number, date, and footer.
    /// </summary>
    byte[] GenerateLabel(string barcodeText, string referenceNumber, string date);
}
