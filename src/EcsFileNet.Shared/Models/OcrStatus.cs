namespace EcsFileNet.Shared.Models;

/// <summary>
/// Status of OCR/text extraction for a document.
/// </summary>
public enum OcrStatus
{
    /// <summary>
    /// Text extraction has not started.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Text extraction is currently in progress.
    /// </summary>
    Processing = 1,

    /// <summary>
    /// Text extraction completed successfully.
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Text extraction failed.
    /// </summary>
    Failed = 3,

    /// <summary>
    /// File type is not supported for text extraction.
    /// </summary>
    NotApplicable = 4
}
