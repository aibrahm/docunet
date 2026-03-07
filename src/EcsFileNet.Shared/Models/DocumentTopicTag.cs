using System;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Join entity linking a Document to a Topic (many-to-many). Composite PK: (DocumentId, TopicId).
/// </summary>
public class DocumentTopicTag
{
    public Guid DocumentId { get; set; }

    public int TopicId { get; set; }

    // Navigation properties

    public Document Document { get; set; } = null!;

    public Topic Topic { get; set; } = null!;
}
