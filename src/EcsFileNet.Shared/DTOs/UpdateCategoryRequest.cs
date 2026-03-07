using System.ComponentModel.DataAnnotations;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for updating an existing category.
/// Only non-null fields will be updated.
/// </summary>
public record UpdateCategoryRequest
{
    [MaxLength(200)]
    public string? Name { get; init; }

    public bool? IsActive { get; init; }
}
