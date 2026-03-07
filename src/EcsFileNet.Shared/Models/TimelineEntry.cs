using System;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Records a lifecycle event on a document's timeline.
/// </summary>
public class TimelineEntry
{
    public int Id { get; set; }

    public Guid DocumentId { get; set; }

    public TimelineEntryType EntryType { get; set; }

    /// <summary>
    /// Human-readable description (Arabic or English).
    /// </summary>
    public string? Content { get; set; }

    /// <summary>
    /// Previous value for status/metadata changes.
    /// </summary>
    public string? OldValue { get; set; }

    /// <summary>
    /// New value for status/metadata changes.
    /// </summary>
    public string? NewValue { get; set; }

    public DateTime CreatedAt { get; set; }

    public string CreatedBy { get; set; } = string.Empty;

    // Navigation properties

    public Document Document { get; set; } = null!;
}
