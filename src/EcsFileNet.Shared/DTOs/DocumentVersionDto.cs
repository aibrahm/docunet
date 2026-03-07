using System;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Document version DTO for API responses.
/// </summary>
public record DocumentVersionDto
{
    public int Id { get; init; }
    public Guid DocumentId { get; init; }
    public int VersionNumber { get; init; }
    public string FileName { get; init; } = string.Empty;
    public long FileSize { get; init; }
    public string ContentType { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public string CreatedBy { get; init; } = string.Empty;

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
            FileName = version.FileName,
            FileSize = version.FileSize,
            ContentType = version.ContentType,
            CreatedAt = version.CreatedAt,
            CreatedBy = version.CreatedBy
        };
    }
}
