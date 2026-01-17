namespace EcsFileNet.Desktop.Configuration;

/// <summary>
/// Configuration settings for the OCR service.
/// </summary>
public class OcrSettings
{
    /// <summary>
    /// Path to the tessdata folder containing Tesseract language files.
    /// Can be absolute or relative to the application base directory.
    /// </summary>
    public string TessDataPath { get; set; } = "tessdata";

    /// <summary>
    /// Languages to use for OCR, separated by '+'.
    /// Example: "ara+eng" for Arabic and English.
    /// </summary>
    public string Languages { get; set; } = "ara+eng";
}
