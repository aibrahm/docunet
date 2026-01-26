namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for creating a new source entity.
/// </summary>
public record CreateSourceEntityRequest(
    string Name,
    string? NameEn,
    string? Code,
    int DisplayOrder = 0
);
