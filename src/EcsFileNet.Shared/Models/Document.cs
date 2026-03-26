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
    /// Auto-increment sequence number for barcode generation (global).
    /// </summary>
    public long SequenceNumber { get; set; }

    /// <summary>
    /// Unique reference number (e.g., "0012/و/2026" for incoming, "0008/ص/2026" for outgoing).
    /// </summary>
    public string ReferenceNumber { get; set; } = string.Empty;

    /// <summary>
    /// Unique barcode for physical document tracking (e.g., "ECS-2026-000152").
    /// </summary>
    public string Barcode { get; set; } = string.Empty;

    /// <summary>
    /// Document subject/title (required).
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Sender name (for incoming documents).
    /// </summary>
    public string? SenderName { get; set; }

    /// <summary>
    /// When the document was received (always today for new documents).
    /// </summary>
    public DateTime ReceivedDate { get; set; }

    /// <summary>
    /// Direction: Incoming, Outgoing, or Internal.
    /// </summary>
    public DocumentDirection Direction { get; set; }

    /// <summary>
    /// Current status in the workflow lifecycle.
    /// </summary>
    public DocumentStatus Status { get; set; }

    /// <summary>
    /// Foreign key to Category (required).
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Source organization FK (sender org for incoming documents).
    /// </summary>
    public int? SourceEntityId { get; set; }

    /// <summary>
    /// Urgency level for prioritization and deadline calculation.
    /// </summary>
    public UrgencyLevel Urgency { get; set; } = UrgencyLevel.Normal;

    /// <summary>
    /// Custom number of days for deadline when Urgency is Custom.
    /// </summary>
    public int? CustomDays { get; set; }

    /// <summary>
    /// Confidentiality classification.
    /// </summary>
    public ConfidentialityLevel Confidentiality { get; set; } = ConfidentialityLevel.Public;

    /// <summary>
    /// Calculated deadline based on urgency and ReceivedDate (calendar days).
    /// </summary>
    public DateTime? Deadline { get; set; }

    /// <summary>
    /// Department that prepared the document (outgoing only).
    /// </summary>
    public string? PreparedByDepartment { get; set; }

    /// <summary>
    /// Recipient person name (outgoing only).
    /// </summary>
    public string? RecipientPersonName { get; set; }

    /// <summary>
    /// Recipient organization FK (outgoing only, FK to SourceEntity).
    /// </summary>
    public int? RecipientOrgId { get; set; }

    /// <summary>
    /// FK to the document this is a reply to (single reply-to link).
    /// </summary>
    public Guid? ResponseToId { get; set; }

    /// <summary>
    /// FK to the primary topic (auto-assigned conversation thread).
    /// </summary>
    public int? PrimaryTopicId { get; set; }

    /// <summary>
    /// When the document was created in the system.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Who created the document (username).
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// When the document was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Who last updated the document (username).
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// What action was taken on the document (e.g., "Referred to Legal Dept", "Filed for reference").
    /// </summary>
    public string? ActionTaken { get; set; }

    /// <summary>
    /// Who recorded the action (username).
    /// </summary>
    public string? ActionTakenBy { get; set; }

    /// <summary>
    /// When the action was recorded.
    /// </summary>
    public DateTime? ActionTakenAt { get; set; }

    /// <summary>
    /// Who received the document (department/person name).
    /// </summary>
    public string? DeliveredTo { get; set; }

    /// <summary>
    /// When the document was delivered.
    /// </summary>
    public DateTime? DeliveredAt { get; set; }

    /// <summary>
    /// Soft delete flag.
    /// </summary>
    public bool IsDeleted { get; set; }

    // Navigation properties

    public Category Category { get; set; } = null!;

    /// <summary>
    /// Sender organization (incoming documents).
    /// </summary>
    public SourceEntity? SourceEntity { get; set; }

    /// <summary>
    /// Recipient organization (outgoing documents).
    /// </summary>
    public SourceEntity? RecipientOrg { get; set; }

    /// <summary>
    /// The document this is a reply to.
    /// </summary>
    public Document? ResponseTo { get; set; }

    /// <summary>
    /// Replies to this document (inverse of ResponseTo).
    /// </summary>
    public ICollection<Document> Responses { get; set; } = new List<Document>();

    /// <summary>
    /// Primary conversation topic.
    /// </summary>
    public Topic? PrimaryTopic { get; set; }

    /// <summary>
    /// Additional topic tags for this document.
    /// </summary>
    public ICollection<DocumentTopicTag> TopicTags { get; set; } = new List<DocumentTopicTag>();

    /// <summary>
    /// References from this document to other documents.
    /// </summary>
    public ICollection<DocumentReference> OutgoingReferences { get; set; } = new List<DocumentReference>();

    /// <summary>
    /// References from other documents to this document.
    /// </summary>
    public ICollection<DocumentReference> IncomingReferences { get; set; } = new List<DocumentReference>();

    /// <summary>
    /// Timeline of lifecycle events for this document.
    /// </summary>
    public ICollection<TimelineEntry> TimelineEntries { get; set; } = new List<TimelineEntry>();

    /// <summary>
    /// Notifications related to this document.
    /// </summary>
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    /// <summary>
    /// File version history for this document.
    /// </summary>
    public ICollection<DocumentVersion> Versions { get; set; } = new List<DocumentVersion>();
}
