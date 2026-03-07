using System;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Represents a notification sent to a user about a document event.
/// </summary>
public class Notification
{
    public int Id { get; set; }

    public Guid DocumentId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public NotificationType Type { get; set; }

    public DateTime? DueDate { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation properties

    public Document Document { get; set; } = null!;
}
