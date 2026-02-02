using System;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Represents a comment in the document workflow.
/// Used for approval notes, rejection reasons, instructions, and general feedback.
/// </summary>
public class WorkflowComment
{
    /// <summary>
    /// Primary key (GUID for distributed-friendly IDs).
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to the document this comment belongs to.
    /// </summary>
    public Guid DocumentId { get; set; }

    /// <summary>
    /// The comment content/text.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Type of comment (general, approval, rejection, etc.).
    /// </summary>
    public WorkflowCommentType CommentType { get; set; }

    /// <summary>
    /// The workflow stage when this comment was added.
    /// </summary>
    public WorkflowStage AtStage { get; set; }

    /// <summary>
    /// Username of the comment author.
    /// </summary>
    public string AuthorUsername { get; set; } = string.Empty;

    /// <summary>
    /// Display name of the comment author.
    /// </summary>
    public string AuthorDisplayName { get; set; } = string.Empty;

    /// <summary>
    /// When the comment was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    // Navigation properties

    /// <summary>
    /// The document this comment belongs to.
    /// </summary>
    public Document Document { get; set; } = null!;
}

/// <summary>
/// Types of workflow comments.
/// </summary>
public enum WorkflowCommentType
{
    /// <summary>
    /// General comment or feedback.
    /// </summary>
    General = 0,

    /// <summary>
    /// Approval note accompanying an approval action.
    /// </summary>
    Approval = 1,

    /// <summary>
    /// Reason for rejecting the document.
    /// </summary>
    Rejection = 2,

    /// <summary>
    /// Instructions for document execution.
    /// </summary>
    Instruction = 3,

    /// <summary>
    /// Review feedback or suggestions.
    /// </summary>
    ReviewNote = 4,

    /// <summary>
    /// Note explaining why the document was routed to someone.
    /// </summary>
    RoutingNote = 5
}
