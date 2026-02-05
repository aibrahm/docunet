using System;
using System.Collections.Generic;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Represents a document in the correspondence management system.
/// </summary>
public class Document
{
    /// <summary>
    /// Primary key (GUID for distributed-friendly IDs).
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Unique reference number (format: "XXXX/و" or "XXXX/ع").
    /// </summary>
    public string ReferenceNumber { get; set; } = string.Empty;

    /// <summary>
    /// Unique barcode for physical document tracking (Code 128 format).
    /// Auto-generated on registration, corresponds to internal document number.
    /// </summary>
    public string? Barcode { get; set; }

    /// <summary>
    /// Document subject/title.
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// OCR-extracted text content for full-text search.
    /// </summary>
    public string? Content { get; set; }

    /// <summary>
    /// Foreign key to Category.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Who sent the document (sender name/organization).
    /// </summary>
    public string? Sender { get; set; }

    /// <summary>
    /// When the document was received.
    /// </summary>
    public DateTime ReceivedDate { get; set; }

    /// <summary>
    /// Current status in the workflow lifecycle.
    /// </summary>
    [Obsolete("Use WorkflowStage instead for workflow tracking. Status kept for backward compatibility.")]
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;

    /// <summary>
    /// Current workflow stage. Use this for workflow tracking.
    /// </summary>
    public WorkflowStage WorkflowStage { get; set; } = WorkflowStage.Draft;

    /// <summary>
    /// Status of OCR/text extraction for this document.
    /// </summary>
    public OcrStatus OcrStatus { get; set; } = OcrStatus.Pending;

    /// <summary>
    /// When the document was created in the system.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Who created the document (username).
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// When the document was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Who last updated the document (username).
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// Parent document ID for reply chains (self-referencing FK).
    /// </summary>
    public Guid? ParentDocumentId { get; set; }

    // Navigation properties

    /// <summary>
    /// The category this document belongs to.
    /// </summary>
    public Category Category { get; set; } = null!;

    /// <summary>
    /// Parent document for reply chains.
    /// </summary>
    public Document? ParentDocument { get; set; }

    /// <summary>
    /// Child documents (replies) to this document.
    /// </summary>
    public ICollection<Document> ChildDocuments { get; set; } = new List<Document>();

    /// <summary>
    /// Version history for this document.
    /// </summary>
    public ICollection<DocumentVersion> Versions { get; set; } = new List<DocumentVersion>();

    /// <summary>
    /// File attachments for this document.
    /// </summary>
    public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();

    /// <summary>
    /// Links where this document is the source (outgoing links).
    /// </summary>
    public ICollection<DocumentLink> OutgoingLinks { get; set; } = new List<DocumentLink>();

    /// <summary>
    /// Links where this document is the target (incoming links).
    /// </summary>
    public ICollection<DocumentLink> IncomingLinks { get; set; } = new List<DocumentLink>();

    /// <summary>
    /// Extracted keywords for this document.
    /// </summary>
    public ICollection<DocumentKeyword> Keywords { get; set; } = new List<DocumentKeyword>();

    // === Extended Metadata (Phase 8) ===

    /// <summary>
    /// Type of document: Incoming, Outgoing, or Internal.
    /// </summary>
    public DocumentType DocumentType { get; set; } = DocumentType.Incoming;

    /// <summary>
    /// Sub-type classification.
    /// </summary>
    public DocumentSubType SubType { get; set; } = DocumentSubType.General;

    /// <summary>
    /// Source organization (FK to SourceEntity).
    /// </summary>
    public int? SourceEntityId { get; set; }

    /// <summary>
    /// Urgency level for prioritization.
    /// </summary>
    public UrgencyLevel Urgency { get; set; } = UrgencyLevel.Normal;

    /// <summary>
    /// Confidentiality classification.
    /// </summary>
    public ConfidentialityLevel Confidentiality { get; set; } = ConfidentialityLevel.Public;

    /// <summary>
    /// Name of the responsible person/contact.
    /// </summary>
    public string? ResponsiblePersonName { get; set; }

    /// <summary>
    /// Phone number of the responsible person.
    /// </summary>
    public string? ResponsiblePersonPhone { get; set; }

    /// <summary>
    /// Email of the responsible person.
    /// </summary>
    public string? ResponsiblePersonEmail { get; set; }

    /// <summary>
    /// Date the document was officially registered.
    /// </summary>
    public DateTime? RegistrationDate { get; set; }

    /// <summary>
    /// Expected completion/response deadline.
    /// </summary>
    public DateTime? ExpectedCompletionDate { get; set; }

    /// <summary>
    /// Actual completion date.
    /// </summary>
    public DateTime? ActualCompletionDate { get; set; }

    /// <summary>
    /// Follow-up reminder date.
    /// </summary>
    public DateTime? FollowUpDate { get; set; }

    /// <summary>
    /// Additional notes or instructions.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Source organization navigation property.
    /// </summary>
    public SourceEntity? SourceEntity { get; set; }

    // === Workflow Relationships (Phase 9) ===

    /// <summary>
    /// Workflow transition history for this document.
    /// </summary>
    public ICollection<WorkflowTransition> WorkflowTransitions { get; set; } = new List<WorkflowTransition>();

    /// <summary>
    /// Workflow assignments for this document.
    /// </summary>
    public ICollection<WorkflowAssignment> WorkflowAssignments { get; set; } = new List<WorkflowAssignment>();

    /// <summary>
    /// Workflow comments for this document.
    /// </summary>
    public ICollection<WorkflowComment> WorkflowComments { get; set; } = new List<WorkflowComment>();

    /// <summary>
    /// Annotations for this document (highlights, notes, rectangles, etc.).
    /// </summary>
    public ICollection<DocumentAnnotation> Annotations { get; set; } = new List<DocumentAnnotation>();

    // === Signatures (Phase 13) ===

    /// <summary>
    /// Electronic signatures for this document.
    /// </summary>
    public ICollection<DocumentSignature> Signatures { get; set; } = new List<DocumentSignature>();

    // === Archive Metadata (Phase 16) ===

    /// <summary>
    /// When the document was archived (null if not archived).
    /// </summary>
    public DateTime? ArchivedAt { get; set; }

    /// <summary>
    /// Username of who archived the document.
    /// </summary>
    public string? ArchivedBy { get; set; }

    /// <summary>
    /// Display name of who archived the document.
    /// </summary>
    public string? ArchivedByDisplayName { get; set; }

    /// <summary>
    /// Reason or notes for archiving.
    /// </summary>
    public string? ArchiveReason { get; set; }

    /// <summary>
    /// Retention period in months (how long to keep before eligible for deletion).
    /// Default is 60 months (5 years) per Egyptian government document retention standards.
    /// </summary>
    public int RetentionPolicyMonths { get; set; } = 60;

    /// <summary>
    /// Calculated date when document is eligible for deletion based on ArchivedAt + RetentionPolicyMonths.
    /// Null if not archived.
    /// </summary>
    public DateTime? RetentionExpiryDate => ArchivedAt?.AddMonths(RetentionPolicyMonths);
}
