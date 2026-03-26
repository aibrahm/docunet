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
    /// Gets a paginated list of documents, filtered by direction, status, category, urgency, and date range.
    /// </summary>
    Task<(List<Document> Items, int TotalCount)> GetListAsync(
        int page, int pageSize, DocumentDirection? direction = null, string? search = null,
        DocumentStatus? status = null, int? categoryId = null,
        UrgencyLevel? urgency = null, DateTime? dateFrom = null, DateTime? dateTo = null);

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

    // --- Workflow methods ---

    /// <summary>
    /// Approves a Draft outgoing document. Sets status to Approved with timeline entry.
    /// </summary>
    Task<Document> ApproveAsync(Guid documentId, string? comment, string userId);

    /// <summary>
    /// Rejects a Draft or Approved outgoing document. Sets status to Rejected with timeline entry.
    /// </summary>
    Task<Document> RejectAsync(Guid documentId, string comment, string userId);

    /// <summary>
    /// Resubmits a Rejected document back to Draft for another review cycle.
    /// </summary>
    Task<Document> ResubmitAsync(Guid documentId, string userId);

    /// <summary>
    /// Marks an Approved document as Sent with optional delivery details.
    /// </summary>
    Task<Document> MarkAsSentAsync(Guid documentId, DateTime? sentDate, string? deliveryMethod, string? notes, string userId);

    /// <summary>
    /// Gets documents pending admin review (Draft outgoing/internal, ordered oldest first).
    /// </summary>
    Task<(List<Document> Items, int TotalCount)> GetPendingReviewAsync(int page, int pageSize);

    /// <summary>
    /// Records an action taken on a Registered incoming document. Sets status to ActionRecorded.
    /// </summary>
    Task<Document> RecordActionAsync(Guid documentId, string actionTaken, string userId);

    /// <summary>
    /// Marks an ActionRecorded incoming document as Delivered to a person/department.
    /// </summary>
    Task<Document> MarkAsDeliveredAsync(Guid documentId, string deliveredTo, string userId);
}
