using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Desktop.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Represents a document suggestion based on keyword similarity.
/// </summary>
/// <param name="DocumentId">The ID of the suggested document.</param>
/// <param name="ReferenceNumber">The reference number of the suggested document.</param>
/// <param name="Subject">The subject of the suggested document.</param>
/// <param name="Score">The Jaccard similarity score (0-1 range).</param>
public record DocumentSuggestion(Guid DocumentId, string ReferenceNumber, string Subject, double Score);

/// <summary>
/// Service for managing document links and generating similarity suggestions.
/// </summary>
public interface IDocumentLinkingService
{
    // Link management

    /// <summary>
    /// Creates a link between two documents.
    /// </summary>
    /// <param name="sourceId">The source document ID.</param>
    /// <param name="targetId">The target document ID.</param>
    /// <param name="linkType">The type of link.</param>
    /// <param name="createdBy">The user creating the link (optional).</param>
    /// <returns>The created DocumentLink.</returns>
    Task<DocumentLink> CreateLinkAsync(Guid sourceId, Guid targetId, LinkType linkType, string? createdBy = null);

    /// <summary>
    /// Deletes a document link.
    /// </summary>
    /// <param name="linkId">The ID of the link to delete.</param>
    Task DeleteLinkAsync(Guid linkId);

    /// <summary>
    /// Gets all links for a document (both outgoing and incoming).
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    /// <returns>List of document links.</returns>
    Task<IReadOnlyList<DocumentLink>> GetLinksForDocumentAsync(Guid documentId);

    // Keyword management

    /// <summary>
    /// Updates keywords for a document by extracting from content.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    /// <param name="content">The document content text.</param>
    Task UpdateKeywordsAsync(Guid documentId, string content);

    /// <summary>
    /// Gets keywords for a document.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    /// <returns>List of document keywords.</returns>
    Task<IReadOnlyList<DocumentKeyword>> GetKeywordsAsync(Guid documentId);

    // Suggestions

    /// <summary>
    /// Gets similar document suggestions based on keyword overlap.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    /// <param name="maxSuggestions">Maximum number of suggestions to return.</param>
    /// <returns>List of document suggestions sorted by similarity score.</returns>
    Task<IReadOnlyList<DocumentSuggestion>> GetSuggestionsAsync(Guid documentId, int maxSuggestions = 5);

    // Validation

    /// <summary>
    /// Checks if a link can be created between two documents.
    /// </summary>
    /// <param name="sourceId">The source document ID.</param>
    /// <param name="targetId">The target document ID.</param>
    /// <returns>True if the link can be created, false otherwise.</returns>
    Task<bool> CanLinkAsync(Guid sourceId, Guid targetId);
}
