namespace EcsFileNet.Shared.Models;

/// <summary>
/// Lookup entity for source/destination organizations.
/// Used for standardizing sender/recipient names.
/// </summary>
public class SourceEntity
{
    public int Id { get; set; }

    /// <summary>
    /// Arabic name of the organization.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// English name (optional).
    /// </summary>
    public string? NameEn { get; set; }

    /// <summary>
    /// Short code/abbreviation (e.g., "MOF" for Ministry of Finance).
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// Whether this entity is active for selection.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Display order for sorting in dropdowns.
    /// </summary>
    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
