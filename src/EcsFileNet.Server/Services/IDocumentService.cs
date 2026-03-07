using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service interface for document CRUD operations, reference number generation,
/// barcode generation, and deadline calculation.
/// </summary>
public interface IDocumentService
{
    /// <summary>
    /// Creates a new document with auto-generated reference number, barcode, and deadline.
    /// Optionally stores a file as the first version.
    /// </summary>
    Task<Document> CreateAsync(Document document, Stream? fileStream, string? fileName, string createdBy);

    /// <summary>
    /// Gets a document by its unique identifier with all navigation properties.
    /// </summary>
    Task<Document?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets a document by its barcode string.
    /// </summary>
    Task<Document?> GetByBarcodeAsync(string barcode);

    /// <summary>
    /// Gets a document by its reference number.
    /// </summary>
    Task<Document?> GetByReferenceNumberAsync(string refNumber);

    /// <summary>
    /// Gets a paginated list of documents, filtered by direction and confidentiality.
    /// </summary>
    Task<(List<Document> Items, int TotalCount)> GetListAsync(
        int page, int pageSize, DocumentDirection? direction = null);

    /// <summary>
    /// Adds a new file version to a document.
    /// </summary>
    Task<DocumentVersion> AddVersionAsync(Guid documentId, Stream fileStream, string fileName, string contentType, string createdBy);

    /// <summary>
    /// Updates a document's metadata.
    /// </summary>
    Task<Document> UpdateAsync(Document document, string updatedBy);

    /// <summary>
    /// Deletes a document and its associated files.
    /// </summary>
    Task DeleteAsync(Guid id);
}
