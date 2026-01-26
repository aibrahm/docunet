using System;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for creating a new document via API.
/// </summary>
public record CreateDocumentRequest
{
    /// <summary>
    /// Document subject/title (required).
    /// </summary>
    public required string Subject { get; init; }

    /// <summary>
    /// Category ID (required).
    /// </summary>
    public required int CategoryId { get; init; }

    /// <summary>
    /// Sender name/organization (optional).
    /// </summary>
    public string? Sender { get; init; }

    /// <summary>
    /// When the document was received.
    /// </summary>
    public required DateTime ReceivedDate { get; init; }

    /// <summary>
    /// True for outgoing documents (و), false for incoming (ص).
    /// </summary>
    public bool IsOutgoing { get; init; }

    /// <summary>
    /// Parent document ID for replies (optional).
    /// </summary>
    public Guid? ParentDocumentId { get; init; }

    // Extended metadata fields (Phase 8) - all optional for backward compatibility

    /// <summary>
    /// Type of document: Incoming, Outgoing, or Internal.
    /// </summary>
    public DocumentType? DocumentType { get; init; }

    /// <summary>
    /// Sub-type classification.
    /// </summary>
    public DocumentSubType? SubType { get; init; }

    /// <summary>
    /// Source organization (FK to SourceEntity).
    /// </summary>
    public int? SourceEntityId { get; init; }

    /// <summary>
    /// Urgency level for prioritization.
    /// </summary>
    public UrgencyLevel? Urgency { get; init; }

    /// <summary>
    /// Confidentiality classification.
    /// </summary>
    public ConfidentialityLevel? Confidentiality { get; init; }

    /// <summary>
    /// Name of the responsible person/contact.
    /// </summary>
    public string? ResponsiblePersonName { get; init; }

    /// <summary>
    /// Phone number of the responsible person.
    /// </summary>
    public string? ResponsiblePersonPhone { get; init; }

    /// <summary>
    /// Email of the responsible person.
    /// </summary>
    public string? ResponsiblePersonEmail { get; init; }

    /// <summary>
    /// Date the document was officially registered.
    /// </summary>
    public DateTime? RegistrationDate { get; init; }

    /// <summary>
    /// Expected completion/response deadline.
    /// </summary>
    public DateTime? ExpectedCompletionDate { get; init; }

    /// <summary>
    /// Follow-up reminder date.
    /// </summary>
    public DateTime? FollowUpDate { get; init; }

    /// <summary>
    /// Additional notes or instructions.
    /// </summary>
    public string? Notes { get; init; }
}
