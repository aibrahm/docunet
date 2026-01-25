using System;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Flattened document DTO for API responses.
/// </summary>
public record DocumentDto
{
    public Guid Id { get; init; }
    public string ReferenceNumber { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public string? Content { get; init; }
    public int CategoryId { get; init; }
    public string? CategoryName { get; init; }
    public string? Sender { get; init; }
    public DateTime ReceivedDate { get; init; }
    public DocumentStatus Status { get; init; }
    public OcrStatus OcrStatus { get; init; }
    public DateTime CreatedAt { get; init; }
    public string? CreatedBy { get; init; }
    public DateTime UpdatedAt { get; init; }
    public string? UpdatedBy { get; init; }
    public Guid? ParentDocumentId { get; init; }
    public int VersionCount { get; init; }
    public int AttachmentCount { get; init; }

    /// <summary>
    /// Maps a Document entity to a DocumentDto.
    /// </summary>
    public static DocumentDto FromEntity(Document document)
    {
        return new DocumentDto
        {
            Id = document.Id,
            ReferenceNumber = document.ReferenceNumber,
            Subject = document.Subject,
            Content = document.Content,
            CategoryId = document.CategoryId,
            CategoryName = document.Category?.Name,
            Sender = document.Sender,
            ReceivedDate = document.ReceivedDate,
            Status = document.Status,
            OcrStatus = document.OcrStatus,
            CreatedAt = document.CreatedAt,
            CreatedBy = document.CreatedBy,
            UpdatedAt = document.UpdatedAt,
            UpdatedBy = document.UpdatedBy,
            ParentDocumentId = document.ParentDocumentId,
            VersionCount = document.Versions?.Count ?? 0,
            AttachmentCount = document.Attachments?.Count ?? 0
        };
    }
}
