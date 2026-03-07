using System;
using System.ComponentModel.DataAnnotations;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for creating a new document via API.
/// </summary>
public record CreateDocumentRequest
{
    [Required, MaxLength(500)]
    public required string Subject { get; init; }

    [Range(1, int.MaxValue)]
    public required int CategoryId { get; init; }

    [Required]
    public required DateTime ReceivedDate { get; init; }

    public required DocumentDirection Direction { get; init; }

    /// <summary>
    /// Sender name (for incoming documents).
    /// </summary>
    [MaxLength(300)]
    public string? SenderName { get; init; }

    /// <summary>
    /// Source organization FK (sender org for incoming).
    /// </summary>
    public int? SourceEntityId { get; init; }

    public UrgencyLevel Urgency { get; init; } = UrgencyLevel.Normal;

    /// <summary>
    /// Custom number of days when Urgency is Custom.
    /// </summary>
    public int? CustomDays { get; init; }

    public ConfidentialityLevel Confidentiality { get; init; } = ConfidentialityLevel.Public;

    /// <summary>
    /// Department that prepared the document (outgoing only).
    /// </summary>
    [MaxLength(200)]
    public string? PreparedByDepartment { get; init; }

    /// <summary>
    /// Recipient person name (outgoing only).
    /// </summary>
    [MaxLength(200)]
    public string? RecipientPersonName { get; init; }

    /// <summary>
    /// Recipient organization FK (outgoing only).
    /// </summary>
    public int? RecipientOrgId { get; init; }

    /// <summary>
    /// FK to document this is a reply to.
    /// </summary>
    public Guid? ResponseToId { get; init; }
}
