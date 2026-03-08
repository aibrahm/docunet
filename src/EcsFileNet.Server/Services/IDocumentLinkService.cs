using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service for managing document links: Response To (single reply) and References (many-to-many).
/// </summary>
public interface IDocumentLinkService
{
    /// <summary>
    /// Sets a document's ResponseTo link to another document.
    /// Auto-threads the document into the target's primary topic.
    /// </summary>
    Task SetResponseToAsync(Guid documentId, Guid targetDocumentId, string userId);

    /// <summary>
    /// Clears a document's ResponseTo link. Does not remove topic association.
    /// </summary>
    Task ClearResponseToAsync(Guid documentId, string userId);

    /// <summary>
    /// Adds a reference from source document to target document.
    /// </summary>
    Task<DocumentReferenceDto> AddReferenceAsync(Guid sourceDocumentId, Guid targetDocumentId, string userId);

    /// <summary>
    /// Removes a reference from source document to target document.
    /// </summary>
    Task RemoveReferenceAsync(Guid sourceDocumentId, Guid targetDocumentId, string userId);

    /// <summary>
    /// Gets outgoing references (this document references others).
    /// </summary>
    Task<List<DocumentReferenceDto>> GetReferencesAsync(Guid documentId);

    /// <summary>
    /// Gets incoming references (other documents reference this one).
    /// </summary>
    Task<List<DocumentReferenceDto>> GetReferencedByAsync(Guid documentId);

    /// <summary>
    /// Searches documents for linking by reference number, barcode, or subject.
    /// Excludes the specified document from results.
    /// </summary>
    Task<List<DocumentReferenceDto>> SearchDocumentsForLinkingAsync(string query, Guid excludeDocumentId, int maxResults = 10);
}
