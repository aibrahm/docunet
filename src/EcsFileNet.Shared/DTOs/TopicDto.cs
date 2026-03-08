using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// DTO for topic API responses.
/// </summary>
public record TopicDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool AutoCreated { get; init; }
    public int DocumentCount { get; init; }
    public DateTime CreatedAt { get; init; }
    public string? CreatedBy { get; init; }

    /// <summary>
    /// Maps a Topic entity to a TopicDto.
    /// </summary>
    public static TopicDto FromEntity(Topic topic, int? documentCount = null)
    {
        return new TopicDto
        {
            Id = topic.Id,
            Name = topic.Name,
            Description = topic.Description,
            AutoCreated = topic.AutoCreated,
            DocumentCount = documentCount ?? topic.DocumentTags?.Count ?? 0,
            CreatedAt = topic.CreatedAt,
            CreatedBy = topic.CreatedBy
        };
    }
}
