using System;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Represents an annotation on a document page.
/// Used for highlights, notes, rectangles, underlines, and strikethroughs.
/// </summary>
public class DocumentAnnotation
{
    /// <summary>
    /// Primary key (GUID for distributed-friendly IDs).
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to the document this annotation belongs to.
    /// </summary>
    public Guid DocumentId { get; set; }

    /// <summary>
    /// 1-based page number where the annotation is located.
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// Type of annotation (Highlight, Note, Rectangle, etc.).
    /// </summary>
    public AnnotationType Type { get; set; }

    /// <summary>
    /// X coordinate in page units (72 DPI).
    /// </summary>
    public double X { get; set; }

    /// <summary>
    /// Y coordinate in page units (72 DPI).
    /// </summary>
    public double Y { get; set; }

    /// <summary>
    /// Width in page units (72 DPI).
    /// </summary>
    public double Width { get; set; }

    /// <summary>
    /// Height in page units (72 DPI).
    /// </summary>
    public double Height { get; set; }

    /// <summary>
    /// Text content (for notes/comments).
    /// </summary>
    public string? Text { get; set; }

    /// <summary>
    /// Color in hex format (e.g., "#FFFF00" for yellow).
    /// </summary>
    public string Color { get; set; } = "#FFFF00";

    /// <summary>
    /// Opacity level (0.0 to 1.0). Default 40% for highlights.
    /// </summary>
    public double Opacity { get; set; } = 0.4;

    /// <summary>
    /// Username of the creator.
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Display name of the creator.
    /// </summary>
    public string CreatedByDisplayName { get; set; } = string.Empty;

    /// <summary>
    /// When the annotation was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the annotation was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Username of the last updater.
    /// </summary>
    public string? UpdatedBy { get; set; }

    // Navigation properties

    /// <summary>
    /// The document this annotation belongs to.
    /// </summary>
    public Document Document { get; set; } = null!;
}
