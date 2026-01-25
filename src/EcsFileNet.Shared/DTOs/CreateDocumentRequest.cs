using System;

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
}
