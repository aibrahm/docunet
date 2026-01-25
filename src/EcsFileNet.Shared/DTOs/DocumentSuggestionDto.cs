using System;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Document suggestion DTO for related document suggestions.
/// </summary>
public record DocumentSuggestionDto
{
    public Guid DocumentId { get; init; }
    public string ReferenceNumber { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public double SimilarityScore { get; init; }
    public int? CategoryId { get; init; }
    public string? CategoryName { get; init; }
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Creates a DocumentSuggestionDto from a Document and similarity score.
    /// </summary>
    public static DocumentSuggestionDto FromDocument(Document document, double similarityScore)
    {
        return new DocumentSuggestionDto
        {
            DocumentId = document.Id,
            ReferenceNumber = document.ReferenceNumber,
            Subject = document.Subject,
            SimilarityScore = similarityScore,
            CategoryId = document.CategoryId,
            CategoryName = document.Category?.Name,
            CreatedAt = document.CreatedAt
        };
    }
}
