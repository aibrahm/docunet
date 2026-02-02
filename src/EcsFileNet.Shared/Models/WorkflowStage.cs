namespace EcsFileNet.Shared.Models;

/// <summary>
/// Defines the stages in the document workflow lifecycle.
/// Documents progress through these stages from creation to completion.
/// </summary>
public enum WorkflowStage
{
    /// <summary>
    /// Document is being prepared by the author.
    /// Not yet submitted for review.
    /// </summary>
    Draft = 0,

    /// <summary>
    /// Document has been submitted and is waiting for a reviewer to pick it up.
    /// </summary>
    PendingReview = 1,

    /// <summary>
    /// Document is actively being reviewed by an assigned reviewer.
    /// </summary>
    UnderReview = 2,

    /// <summary>
    /// Review is complete. Document is awaiting approval from an approver.
    /// </summary>
    PendingApproval = 3,

    /// <summary>
    /// Document has been approved. Ready for instructions to be issued.
    /// </summary>
    Approved = 4,

    /// <summary>
    /// Document is awaiting instruction issuance for execution.
    /// </summary>
    PendingInstructions = 5,

    /// <summary>
    /// Document instructions are being executed/actioned.
    /// </summary>
    InExecution = 6,

    /// <summary>
    /// Execution is complete. Document workflow is finished.
    /// </summary>
    Completed = 7,

    /// <summary>
    /// Document has been closed and archived.
    /// No further actions expected.
    /// </summary>
    Archived = 8,

    /// <summary>
    /// Document was rejected at some stage.
    /// May be sent back to draft or abandoned.
    /// </summary>
    Rejected = 9
}
