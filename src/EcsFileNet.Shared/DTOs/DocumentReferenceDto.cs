using System;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// DTO for a document reference link (used for search results, outgoing/incoming references).
/// </summary>
public record DocumentReferenceDto
{
    public Guid DocumentId { get; init; }
    public string ReferenceNumber { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public DocumentDirection Direction { get; init; }
    public DocumentStatus Status { get; init; }
    public DateTime? LinkedAt { get; init; }

    /// <summary>
    /// Creates a DTO from a Document entity.
    /// </summary>
    public static DocumentReferenceDto FromDocument(Document document, DateTime? linkedAt = null)
    {
        return new DocumentReferenceDto
        {
            DocumentId = document.Id,
            ReferenceNumber = document.ReferenceNumber,
            Subject = document.Subject,
            Direction = document.Direction,
            Status = document.Status,
            LinkedAt = linkedAt
        };
    }
}
