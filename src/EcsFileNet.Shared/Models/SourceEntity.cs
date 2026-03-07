namespace EcsFileNet.Shared.Models;

/// <summary>
/// Lookup entity for source/destination organizations.
/// Used for standardizing sender/recipient names in dropdowns.
/// </summary>
public class SourceEntity
{
    public int Id { get; set; }

    /// <summary>
    /// Organization name (required).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Whether this entity is active for selection.
    /// </summary>
    public bool IsActive { get; set; } = true;
}
