namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for updating an existing source entity.
/// All fields are optional for partial updates.
/// </summary>
public record UpdateSourceEntityRequest(
    string? Name,
    string? NameEn,
    string? Code,
    bool? IsActive,
    int? DisplayOrder
);
