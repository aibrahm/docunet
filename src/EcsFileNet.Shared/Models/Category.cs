using System;
using System.Collections.Generic;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Represents a document category (e.g., ministries, Prime Minister, government entities, external mail).
/// </summary>
public class Category
{
    /// <summary>
    /// Primary key.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Arabic category name (required).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// English name for bilingual UI (optional).
    /// </summary>
    public string? NameEn { get; set; }

    /// <summary>
    /// Whether this category is active and available for new documents.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// When the category was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the category was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    // Navigation properties

    /// <summary>
    /// Documents in this category.
    /// </summary>
    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
