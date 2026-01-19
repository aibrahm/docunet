using System;

namespace EcsFileNet.Desktop.Models;

/// <summary>
/// Represents a many-to-many link between two documents.
/// </summary>
public class DocumentLink
{
    /// <summary>
    /// Primary key.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The source document that links to the target.
    /// </summary>
    public Guid SourceDocumentId { get; set; }

    /// <summary>
    /// The target document being linked to.
    /// </summary>
    public Guid TargetDocumentId { get; set; }

    /// <summary>
    /// Type of relationship between the documents.
    /// </summary>
    public LinkType LinkType { get; set; }

    /// <summary>
    /// Similarity score for auto-suggested links (null for manual links).
    /// </summary>
    public double? SimilarityScore { get; set; }

    /// <summary>
    /// Whether this link was auto-suggested by the system.
    /// </summary>
    public bool IsAutoSuggested { get; set; }

    /// <summary>
    /// When the link was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Who created the link (username, null for auto-suggested).
    /// </summary>
    public string? CreatedBy { get; set; }

    // Navigation properties

    /// <summary>
    /// The source document.
    /// </summary>
    public Document SourceDocument { get; set; } = null!;

    /// <summary>
    /// The target document.
    /// </summary>
    public Document TargetDocument { get; set; } = null!;
}
