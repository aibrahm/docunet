namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for updating an existing category.
/// Only non-null fields will be updated.
/// </summary>
public record UpdateCategoryRequest
{
    /// <summary>
    /// New Arabic name (optional).
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// New English name (optional).
    /// </summary>
    public string? NameEn { get; init; }

    /// <summary>
    /// New active status (optional).
    /// </summary>
    public bool? IsActive { get; init; }
}
