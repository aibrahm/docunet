using System.ComponentModel.DataAnnotations;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for updating a topic.
/// </summary>
public record UpdateTopicRequest
{
    [Required, MaxLength(500)]
    public required string Name { get; init; }

    [MaxLength(2000)]
    public string? Description { get; init; }
}
