namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// DTO for SourceEntity API responses.
/// </summary>
public record SourceEntityDto(
    int Id,
    string Name,
    bool IsActive
);
