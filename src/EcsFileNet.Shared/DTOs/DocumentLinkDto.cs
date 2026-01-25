using System;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Document link DTO for API responses.
/// </summary>
public record DocumentLinkDto
{
    public Guid Id { get; init; }
    public Guid SourceDocumentId { get; init; }
    public string? SourceDocumentSubject { get; init; }
    public Guid TargetDocumentId { get; init; }
    public string? TargetDocumentSubject { get; init; }
    public LinkType LinkType { get; init; }
    public double? SimilarityScore { get; init; }
    public bool IsAutoSuggested { get; init; }
    public DateTime CreatedAt { get; init; }
    public string? CreatedBy { get; init; }

    /// <summary>
    /// Maps a DocumentLink entity to a DocumentLinkDto.
    /// </summary>
    public static DocumentLinkDto FromEntity(DocumentLink link)
    {
        return new DocumentLinkDto
        {
            Id = link.Id,
            SourceDocumentId = link.SourceDocumentId,
            SourceDocumentSubject = link.SourceDocument?.Subject,
            TargetDocumentId = link.TargetDocumentId,
            TargetDocumentSubject = link.TargetDocument?.Subject,
            LinkType = link.LinkType,
            SimilarityScore = link.SimilarityScore,
            IsAutoSuggested = link.IsAutoSuggested,
            CreatedAt = link.CreatedAt,
            CreatedBy = link.CreatedBy
        };
    }
}
