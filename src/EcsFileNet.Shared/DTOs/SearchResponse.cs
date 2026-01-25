using System.Collections.Generic;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Response DTO for search API endpoints.
/// Contains search results and metadata about the search.
/// </summary>
public record SearchResponse
{
    /// <summary>
    /// The list of matching documents.
    /// </summary>
    public required List<DocumentDto> Documents { get; init; }

    /// <summary>
    /// Total count of matching documents.
    /// </summary>
    public required int TotalCount { get; init; }

    /// <summary>
    /// Whether full-text search was used.
    /// If false, fallback LIKE search was used.
    /// </summary>
    public required bool UsedFullText { get; init; }
}
