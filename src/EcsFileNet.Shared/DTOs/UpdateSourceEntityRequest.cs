using System.ComponentModel.DataAnnotations;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for updating an existing source entity.
/// All fields are optional for partial updates.
/// </summary>
public record UpdateSourceEntityRequest(
    [MaxLength(200)] string? Name,
    bool? IsActive
);
