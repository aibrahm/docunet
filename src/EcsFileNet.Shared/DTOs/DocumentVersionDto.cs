using System;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Document version DTO for API responses.
/// </summary>
public record DocumentVersionDto
{
    public Guid Id { get; init; }
    public Guid DocumentId { get; init; }
    public int VersionNumber { get; init; }
    public long FileSize { get; init; }
    public string MimeType { get; init; } = string.Empty;
    public string OriginalFileName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public string? CreatedBy { get; init; }

    /// <summary>
    /// Maps a DocumentVersion entity to a DocumentVersionDto.
    /// </summary>
    public static DocumentVersionDto FromEntity(DocumentVersion version)
    {
        return new DocumentVersionDto
        {
            Id = version.Id,
            DocumentId = version.DocumentId,
            VersionNumber = version.VersionNumber,
            FileSize = version.FileSize,
            MimeType = version.MimeType,
            OriginalFileName = version.OriginalFileName,
            CreatedAt = version.CreatedAt,
            CreatedBy = version.CreatedBy
        };
    }
}
