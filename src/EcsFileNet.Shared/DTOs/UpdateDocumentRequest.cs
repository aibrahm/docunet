using System;
using System.ComponentModel.DataAnnotations;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for updating an existing document.
/// Only non-null fields will be updated.
/// </summary>
public record UpdateDocumentRequest
{
    [MaxLength(500)]
    public string? Subject { get; init; }

    [Range(1, int.MaxValue)]
    public int? CategoryId { get; init; }

    public DocumentStatus? Status { get; init; }

    [MaxLength(300)]
    public string? SenderName { get; init; }

    public int? SourceEntityId { get; init; }

    public UrgencyLevel? Urgency { get; init; }

    public int? CustomDays { get; init; }

    public ConfidentialityLevel? Confidentiality { get; init; }

    [MaxLength(200)]
    public string? PreparedByDepartment { get; init; }

    [MaxLength(200)]
    public string? RecipientPersonName { get; init; }

    public int? RecipientOrgId { get; init; }
}
