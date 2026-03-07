namespace EcsFileNet.Server.Services;

/// <summary>
/// Service for generating barcode images (Code 128) from barcode text.
/// </summary>
public interface IBarcodeService
{
    /// <summary>
    /// Generates a Code 128 barcode image as a PNG byte array.
    /// </summary>
    /// <param name="barcodeText">The text to encode (e.g., "ECS-2026-000152").</param>
    /// <param name="width">Image width in pixels (default 300).</param>
    /// <param name="height">Image height in pixels (default 100).</param>
    /// <returns>PNG image as byte array.</returns>
    byte[] GenerateBarcode(string barcodeText, int width = 300, int height = 100);
}
