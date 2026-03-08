using System;
using System.ComponentModel.DataAnnotations;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for marking an approved outgoing document as sent.
/// </summary>
public record MarkAsSentRequest
{
    /// <summary>
    /// Date the document was sent. Defaults to now if not provided.
    /// </summary>
    public DateTime? SentDate { get; init; }

    /// <summary>
    /// How the document was delivered (e.g., courier, email, fax).
    /// </summary>
    [MaxLength(200)]
    public string? DeliveryMethod { get; init; }

    /// <summary>
    /// Additional notes about the delivery.
    /// </summary>
    [MaxLength(1000)]
    public string? Notes { get; init; }
}
