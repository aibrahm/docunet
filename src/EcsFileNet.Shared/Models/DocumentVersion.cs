using System;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Represents a version of a document file, enabling version history and restore.
/// </summary>
public class DocumentVersion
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
    /// Sequential version number (1, 2, 3...).
    /// </summary>
    public int VersionNumber { get; set; }

    /// <summary>
    /// Path to the stored file on the shared network folder.
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// File size in bytes.
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// MIME type (e.g., "image/tiff", "application/pdf").
    /// </summary>
    public string MimeType { get; set; } = string.Empty;

    /// <summary>
    /// Original filename as uploaded by the user.
    /// </summary>
    public string OriginalFileName { get; set; } = string.Empty;

    /// <summary>
    /// When this version was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Who created this version (username).
    /// </summary>
    public string? CreatedBy { get; set; }

    // Navigation properties

    /// <summary>
    /// The parent document this version belongs to.
    /// </summary>
    public Document Document { get; set; } = null!;
}
