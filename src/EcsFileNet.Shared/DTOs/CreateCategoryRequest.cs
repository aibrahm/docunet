namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for creating a new category via API.
/// </summary>
public record CreateCategoryRequest
{
    /// <summary>
    /// Arabic category name (required).
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// English category name (optional).
    /// </summary>
    public string? NameEn { get; init; }
}
