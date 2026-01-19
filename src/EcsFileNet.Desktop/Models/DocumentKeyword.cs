using System;

namespace EcsFileNet.Desktop.Models;

/// <summary>
/// Represents an extracted keyword for a document with its TF score.
/// </summary>
public class DocumentKeyword
{
    /// <summary>
    /// Primary key (identity).
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The document this keyword belongs to.
    /// </summary>
    public Guid DocumentId { get; set; }

    /// <summary>
    /// The normalized keyword text.
    /// </summary>
    public string Keyword { get; set; } = string.Empty;

    /// <summary>
    /// Term frequency score for this keyword.
    /// </summary>
    public double Score { get; set; }

    /// <summary>
    /// When the keyword was extracted.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    // Navigation properties

    /// <summary>
    /// The document this keyword belongs to.
    /// </summary>
    public Document Document { get; set; } = null!;
}
