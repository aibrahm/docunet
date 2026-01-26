using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Document linking service implementation that calls the server API.
/// Provides document link management and suggestions through HTTP.
/// </summary>
public class ApiDocumentLinkingService : IDocumentLinkingService
{
    private readonly ApiClient _apiClient;

    public ApiDocumentLinkingService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <inheritdoc />
    public async Task<DocumentLink> CreateLinkAsync(Guid sourceId, Guid targetId, LinkType linkType, string? createdBy = null)
    {
        var request = new CreateLinkRequest
        {
            SourceId = sourceId,
            TargetId = targetId,
            LinkType = linkType
        };
        var dto = await _apiClient.PostAsync<DocumentLinkDto>("api/links", request);
        return MapToDocumentLink(dto!);
    }

    /// <inheritdoc />
    public async Task DeleteLinkAsync(Guid linkId)
    {
        await _apiClient.DeleteAsync($"api/links/{linkId}");
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentLink>> GetLinksForDocumentAsync(Guid documentId)
    {
        var dtos = await _apiClient.GetAsync<List<DocumentLinkDto>>($"api/links/document/{documentId}");
        return dtos?.Select(MapToDocumentLink).ToList() ?? new List<DocumentLink>();
    }

    /// <inheritdoc />
    public Task UpdateKeywordsAsync(Guid documentId, string content)
    {
        // Keywords are updated server-side during document creation/update
        // This method is a no-op for the API client
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentKeyword>> GetKeywordsAsync(Guid documentId)
    {
        var keywords = await _apiClient.GetAsync<List<string>>($"api/links/keywords/{documentId}");
        return keywords?.Select((k, i) => new DocumentKeyword
        {
            Id = i + 1, // Use index as a pseudo-ID
            DocumentId = documentId,
            Keyword = k,
            Score = 1.0 - (i * 0.1) // Approximate weight based on order
        }).ToList() ?? new List<DocumentKeyword>();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentSuggestion>> GetSuggestionsAsync(Guid documentId, int maxSuggestions = 5)
    {
        var dtos = await _apiClient.GetAsync<List<DocumentSuggestionDto>>(
            $"api/links/suggestions/{documentId}?maxSuggestions={maxSuggestions}");
        return dtos?.Select(d => new DocumentSuggestion(
            d.DocumentId,
            d.ReferenceNumber,
            d.Subject,
            d.SimilarityScore)).ToList()
            ?? new List<DocumentSuggestion>();
    }

    /// <inheritdoc />
    public async Task<bool> CanLinkAsync(Guid sourceId, Guid targetId)
    {
        try
        {
            var result = await _apiClient.GetAsync<CanLinkResponse>(
                $"api/links/can-link?sourceId={sourceId}&targetId={targetId}");
            return result?.CanLink ?? false;
        }
        catch
        {
            return false;
        }
    }

    private static DocumentLink MapToDocumentLink(DocumentLinkDto dto) => new()
    {
        Id = dto.Id,
        SourceDocumentId = dto.SourceDocumentId,
        TargetDocumentId = dto.TargetDocumentId,
        LinkType = dto.LinkType,
        SimilarityScore = dto.SimilarityScore,
        IsAutoSuggested = dto.IsAutoSuggested,
        CreatedAt = dto.CreatedAt,
        CreatedBy = dto.CreatedBy,
        SourceDocument = dto.SourceDocumentSubject != null
            ? new Document { Id = dto.SourceDocumentId, Subject = dto.SourceDocumentSubject }
            : null!,
        TargetDocument = dto.TargetDocumentSubject != null
            ? new Document { Id = dto.TargetDocumentId, Subject = dto.TargetDocumentSubject }
            : null!
    };
}

/// <summary>
/// Response DTO for can-link check endpoint.
/// </summary>
internal record CanLinkResponse
{
    public bool CanLink { get; init; }
}
