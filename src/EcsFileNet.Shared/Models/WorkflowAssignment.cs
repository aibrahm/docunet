using System;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Tracks who is responsible for a document at each workflow stage.
/// Supports current and historical assignment tracking.
/// </summary>
public class WorkflowAssignment
{
    /// <summary>
    /// Primary key (GUID for distributed-friendly IDs).
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to the assigned document.
    /// </summary>
    public Guid DocumentId { get; set; }

    /// <summary>
    /// Username of the person assigned to the document.
    /// </summary>
    public string AssignedToUsername { get; set; } = string.Empty;

    /// <summary>
    /// Display name of the person assigned.
    /// Stored for readability in UI and reports.
    /// </summary>
    public string AssignedToDisplayName { get; set; } = string.Empty;

    /// <summary>
    /// The workflow stage this assignment is for.
    /// </summary>
    public WorkflowStage Stage { get; set; }

    /// <summary>
    /// Optional notes about the assignment.
    /// E.g., special instructions for the assignee.
    /// </summary>
    public string? AssignmentNotes { get; set; }

    /// <summary>
    /// Username of the person who made the assignment.
    /// </summary>
    public string AssignedByUsername { get; set; } = string.Empty;

    /// <summary>
    /// Display name of the person who made the assignment.
    /// </summary>
    public string AssignedByDisplayName { get; set; } = string.Empty;

    /// <summary>
    /// When the assignment was made.
    /// </summary>
    public DateTime AssignedAt { get; set; }

    /// <summary>
    /// When the assignment was completed or superseded.
    /// Null means the assignment is still active.
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Whether this is the current active assignment.
    /// False when reassigned or stage changed.
    /// Multiple active assignments are allowed (e.g., review committees).
    /// </summary>
    public bool IsActive { get; set; } = true;

    // Navigation properties

    /// <summary>
    /// The document this assignment is for.
    /// </summary>
    public Document Document { get; set; } = null!;
}
