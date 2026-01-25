using System;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Search result DTO for API responses.
/// </summary>
public record SearchResultDto
{
    public Guid DocumentId { get; init; }
    public string ReferenceNumber { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public string? ContentPreview { get; init; }
    public int CategoryId { get; init; }
    public string? CategoryName { get; init; }
    public string? Sender { get; init; }
    public DateTime ReceivedDate { get; init; }
    public DocumentStatus Status { get; init; }
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Maps a SearchResult to a SearchResultDto.
    /// </summary>
    public static SearchResultDto FromSearchResult(SearchResult result)
    {
        return new SearchResultDto
        {
            DocumentId = result.Document.Id,
            ReferenceNumber = result.Document.ReferenceNumber,
            Subject = result.Document.Subject,
            ContentPreview = result.ContentPreview,
            CategoryId = result.Document.CategoryId,
            CategoryName = result.Document.Category?.Name,
            Sender = result.Document.Sender,
            ReceivedDate = result.Document.ReceivedDate,
            Status = result.Document.Status,
            CreatedAt = result.Document.CreatedAt
        };
    }
}
