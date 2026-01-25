using System;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Attachment DTO for API responses.
/// </summary>
public record AttachmentDto
{
    public Guid Id { get; init; }
    public Guid DocumentId { get; init; }
    public long FileSize { get; init; }
    public string MimeType { get; init; } = string.Empty;
    public string OriginalFileName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateTime CreatedAt { get; init; }
    public string? CreatedBy { get; init; }

    /// <summary>
    /// Maps an Attachment entity to an AttachmentDto.
    /// </summary>
    public static AttachmentDto FromEntity(Attachment attachment)
    {
        return new AttachmentDto
        {
            Id = attachment.Id,
            DocumentId = attachment.DocumentId,
            FileSize = attachment.FileSize,
            MimeType = attachment.MimeType,
            OriginalFileName = attachment.OriginalFileName,
            Description = attachment.Description,
            CreatedAt = attachment.CreatedAt,
            CreatedBy = attachment.CreatedBy
        };
    }
}
