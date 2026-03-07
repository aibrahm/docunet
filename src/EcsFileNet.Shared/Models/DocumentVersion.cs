using System;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Represents a version of a document file, enabling version history and restore.
/// </summary>
public class DocumentVersion
{
    public int Id { get; set; }

    /// <summary>
    /// Foreign key to the parent Document.
    /// </summary>
    public Guid DocumentId { get; set; }

    /// <summary>
    /// Sequential version number (1, 2, 3...).
    /// </summary>
    public int VersionNumber { get; set; }

    /// <summary>
    /// Path to the stored file on disk.
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// Original filename as uploaded by the user.
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// File size in bytes.
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// MIME type (e.g., "image/tiff", "application/pdf").
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// When this version was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Who created this version (username).
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    // Navigation properties

    public Document Document { get; set; } = null!;
}
