using System;
using System.Collections.Generic;
using System.Linq;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Flattened document DTO for API responses.
/// </summary>
public record DocumentDto
{
    public Guid Id { get; init; }
    public long SequenceNumber { get; init; }
    public string ReferenceNumber { get; init; } = string.Empty;
    public string Barcode { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public string? SenderName { get; init; }
    public DateTime ReceivedDate { get; init; }
    public DocumentDirection Direction { get; init; }
    public DocumentStatus Status { get; init; }
    public int CategoryId { get; init; }
    public string? CategoryName { get; init; }
    public int? SourceEntityId { get; init; }
    public string? SourceEntityName { get; init; }
    public UrgencyLevel Urgency { get; init; }
    public int? CustomDays { get; init; }
    public ConfidentialityLevel Confidentiality { get; init; }
    public DateTime? Deadline { get; init; }
    public string? PreparedByDepartment { get; init; }
    public string? RecipientPersonName { get; init; }
    public int? RecipientOrgId { get; init; }
    public string? RecipientOrgName { get; init; }
    public Guid? ResponseToId { get; init; }
    public int? PrimaryTopicId { get; init; }
    public DateTime CreatedAt { get; init; }
    public string CreatedBy { get; init; } = string.Empty;
    public DateTime? UpdatedAt { get; init; }
    public string? UpdatedBy { get; init; }
    public int VersionCount { get; init; }
    public List<DocumentVersionDto> Versions { get; init; } = new();

    /// <summary>
    /// Maps a Document entity to a DocumentDto.
    /// </summary>
    public static DocumentDto FromEntity(Document document)
    {
        return new DocumentDto
        {
            Id = document.Id,
            SequenceNumber = document.SequenceNumber,
            ReferenceNumber = document.ReferenceNumber,
            Barcode = document.Barcode,
            Subject = document.Subject,
            SenderName = document.SenderName,
            ReceivedDate = document.ReceivedDate,
            Direction = document.Direction,
            Status = document.Status,
            CategoryId = document.CategoryId,
            CategoryName = document.Category?.Name,
            SourceEntityId = document.SourceEntityId,
            SourceEntityName = document.SourceEntity?.Name,
            Urgency = document.Urgency,
            CustomDays = document.CustomDays,
            Confidentiality = document.Confidentiality,
            Deadline = document.Deadline,
            PreparedByDepartment = document.PreparedByDepartment,
            RecipientPersonName = document.RecipientPersonName,
            RecipientOrgId = document.RecipientOrgId,
            RecipientOrgName = document.RecipientOrg?.Name,
            ResponseToId = document.ResponseToId,
            PrimaryTopicId = document.PrimaryTopicId,
            CreatedAt = document.CreatedAt,
            CreatedBy = document.CreatedBy,
            UpdatedAt = document.UpdatedAt,
            UpdatedBy = document.UpdatedBy,
            VersionCount = document.Versions?.Count ?? 0,
            Versions = document.Versions?.Select(DocumentVersionDto.FromEntity).ToList() ?? new()
        };
    }
}
