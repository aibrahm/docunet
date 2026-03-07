namespace EcsFileNet.Shared.Models;

/// <summary>
/// Links two related topics together. Composite PK: (TopicId, LinkedTopicId).
/// </summary>
public class TopicLink
{
    public int TopicId { get; set; }

    public int LinkedTopicId { get; set; }

    // Navigation properties

    public Topic Topic { get; set; } = null!;

    public Topic LinkedTopic { get; set; } = null!;
}
