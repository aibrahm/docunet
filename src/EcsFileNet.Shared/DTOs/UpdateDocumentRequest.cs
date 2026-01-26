using System;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for updating an existing document.
/// Only non-null fields will be updated.
/// </summary>
public record UpdateDocumentRequest
{
    /// <summary>
    /// New subject (optional).
    /// </summary>
    public string? Subject { get; init; }

    /// <summary>
    /// New sender (optional).
    /// </summary>
    public string? Sender { get; init; }

    /// <summary>
    /// New category ID (optional).
    /// </summary>
    public int? CategoryId { get; init; }

    /// <summary>
    /// New status (optional).
    /// </summary>
    public DocumentStatus? Status { get; init; }

    // Extended metadata fields (Phase 8) - all optional for partial updates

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
    /// Actual completion date.
    /// </summary>
    public DateTime? ActualCompletionDate { get; init; }

    /// <summary>
    /// Follow-up reminder date.
    /// </summary>
    public DateTime? FollowUpDate { get; init; }

    /// <summary>
    /// Additional notes or instructions.
    /// </summary>
    public string? Notes { get; init; }
}
