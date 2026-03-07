using System.ComponentModel.DataAnnotations;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for creating a new source entity.
/// </summary>
public record CreateSourceEntityRequest(
    [Required, MaxLength(200)] string Name
);
