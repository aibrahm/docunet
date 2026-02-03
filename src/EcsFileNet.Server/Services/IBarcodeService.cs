namespace EcsFileNet.Server.Services;

/// <summary>
/// Service for barcode generation and reading using ZXing.Net.
/// </summary>
public interface IBarcodeService
{
    /// <summary>
    /// Generates a Code 128 barcode image for the given content.
    /// </summary>
    /// <param name="content">The barcode content (e.g., "ECS-2026-000001").</param>
    /// <param name="width">Image width in pixels (default 300).</param>
    /// <param name="height">Image height in pixels (default 100).</param>
    /// <param name="includeText">Whether to include human-readable text below barcode.</param>
    /// <returns>PNG image bytes.</returns>
    byte[] GenerateBarcode(string content, int width = 300, int height = 100, bool includeText = true);

    /// <summary>
    /// Generates a barcode label suitable for printing (larger, with margins).
    /// </summary>
    /// <param name="content">The barcode content.</param>
    /// <param name="documentSubject">Optional document subject to print on label.</param>
    /// <returns>PNG image bytes for label.</returns>
    byte[] GenerateBarcodeLabel(string content, string? documentSubject = null);

    /// <summary>
    /// Attempts to read a barcode from an image.
    /// </summary>
    /// <param name="imageData">Image bytes (PNG, JPEG, etc.).</param>
    /// <returns>Decoded barcode content, or null if not found.</returns>
    string? ReadBarcode(byte[] imageData);
}
