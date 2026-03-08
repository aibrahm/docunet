using System;
using System.Collections.Generic;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Represents a conversation topic/thread that groups related documents.
/// </summary>
public class Topic
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>
    /// True if this topic was system-generated (e.g., auto-created from document subject).
    /// </summary>
    public bool AutoCreated { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    // Navigation properties

    public ICollection<DocumentTopicTag> DocumentTags { get; set; } = new List<DocumentTopicTag>();

    public ICollection<TopicLink> LinkedTopics { get; set; } = new List<TopicLink>();
}
