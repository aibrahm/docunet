using System.Collections.Generic;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Represents a document category (e.g., ministries, Prime Minister, government entities, external mail).
/// </summary>
public class Category
{
    public int Id { get; set; }

    /// <summary>
    /// Category name (required).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Whether this category is active and available for new documents.
    /// </summary>
    public bool IsActive { get; set; } = true;

    // Navigation properties

    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
