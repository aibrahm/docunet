namespace EcsFileNet.Shared.Models;

/// <summary>
/// Enumeration of auditable actions in the document management system.
/// Used to categorize audit log entries for compliance and forensics.
/// </summary>
public enum AuditAction
{
    // Document actions
    /// <summary>Document was viewed by a user.</summary>
    DocumentViewed = 1,
    /// <summary>New document was created.</summary>
    DocumentCreated = 2,
    /// <summary>Document metadata or content was updated.</summary>
    DocumentUpdated = 3,
    /// <summary>Document was deleted.</summary>
    DocumentDeleted = 4,

    // Attachment actions
    /// <summary>Attachment was viewed or downloaded.</summary>
    AttachmentViewed = 10,
    /// <summary>New attachment was uploaded.</summary>
    AttachmentUploaded = 11,
    /// <summary>Attachment was deleted.</summary>
    AttachmentDeleted = 12,

    // Workflow actions
    /// <summary>Document transitioned to a new workflow stage.</summary>
    WorkflowTransitioned = 20,
    /// <summary>Document was assigned to a user.</summary>
    WorkflowAssigned = 21,
    /// <summary>Comment was added to document workflow.</summary>
    WorkflowCommentAdded = 22,

    // Signature actions
    /// <summary>Signature was requested from a user.</summary>
    SignatureRequested = 30,
    /// <summary>Document was signed.</summary>
    SignatureSigned = 31,
    /// <summary>Signature request was rejected.</summary>
    SignatureRejected = 32,

    // Archive actions
    /// <summary>Document was archived.</summary>
    DocumentArchived = 40,
    /// <summary>Document was unarchived.</summary>
    DocumentUnarchived = 41,

    // Search and report actions
    /// <summary>Search was performed.</summary>
    SearchPerformed = 50,
    /// <summary>Report was generated.</summary>
    ReportGenerated = 51,

    // Authentication actions
    /// <summary>User logged in to the system.</summary>
    UserLoggedIn = 60,
    /// <summary>User logged out of the system.</summary>
    UserLoggedOut = 61
}
