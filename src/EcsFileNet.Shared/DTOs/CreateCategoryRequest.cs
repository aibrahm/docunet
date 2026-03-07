using System.ComponentModel.DataAnnotations;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for creating a new category via API.
/// </summary>
public record CreateCategoryRequest
{
    /// <summary>
    /// Category name (required).
    /// </summary>
    [Required, MaxLength(200)]
    public required string Name { get; init; }
}
