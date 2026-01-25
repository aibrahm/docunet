using System;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Represents a file attachment associated with a document.
/// </summary>
public class Attachment
{
    /// <summary>
    /// Primary key (GUID).
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to the parent Document.
    /// </summary>
    public Guid DocumentId { get; set; }

    /// <summary>
    /// Path to the stored file on the shared network folder.
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// File size in bytes.
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// MIME type (e.g., "image/png", "application/pdf").
    /// </summary>
    public string MimeType { get; set; } = string.Empty;

    /// <summary>
    /// Original filename as uploaded by the user.
    /// </summary>
    public string OriginalFileName { get; set; } = string.Empty;

    /// <summary>
    /// Optional description of the attachment.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// When the attachment was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Who uploaded the attachment (username).
    /// </summary>
    public string? CreatedBy { get; set; }

    // Navigation properties

    /// <summary>
    /// The parent document this attachment belongs to.
    /// </summary>
    public Document Document { get; set; } = null!;
}
