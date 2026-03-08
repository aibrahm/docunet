using System.ComponentModel.DataAnnotations;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for creating a new topic.
/// </summary>
public record CreateTopicRequest
{
    [Required, MaxLength(500)]
    public required string Name { get; init; }

    [MaxLength(2000)]
    public string? Description { get; init; }
}
