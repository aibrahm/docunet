using System;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Records a stage transition in the document workflow.
/// Provides an audit trail of all workflow state changes.
/// </summary>
public class WorkflowTransition
{
    /// <summary>
    /// Primary key (GUID for distributed-friendly IDs).
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to the document that transitioned.
    /// </summary>
    public Guid DocumentId { get; set; }

    /// <summary>
    /// The stage the document was in before this transition.
    /// </summary>
    public WorkflowStage FromStage { get; set; }

    /// <summary>
    /// The stage the document moved to after this transition.
    /// </summary>
    public WorkflowStage ToStage { get; set; }

    /// <summary>
    /// Username of the person who triggered the transition.
    /// </summary>
    public string ActorUsername { get; set; } = string.Empty;

    /// <summary>
    /// Display name of the person who triggered the transition.
    /// Stored for audit trail readability.
    /// </summary>
    public string ActorDisplayName { get; set; } = string.Empty;

    /// <summary>
    /// When the transition occurred.
    /// </summary>
    public DateTime TransitionedAt { get; set; }

    /// <summary>
    /// Optional comment explaining the transition.
    /// Used for rejection reasons, instructions, or notes.
    /// </summary>
    public string? Comment { get; set; }

    // Navigation properties

    /// <summary>
    /// The document that transitioned.
    /// </summary>
    public Document Document { get; set; } = null!;
}
