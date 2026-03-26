using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service interface for document CRUD operations, version management, and attachments.
/// </summary>
public interface IDocumentService
{
    // Query operations

    /// <summary>
    /// Gets all documents ordered by creation date descending.
    /// </summary>
    Task<IReadOnlyList<Document>> GetAllAsync();

    /// <summary>
    /// Searches documents by query text, category, and/or status.
    /// </summary>
    /// <param name="query">Optional search text to match against Subject.</param>
    /// <param name="categoryId">Optional category filter.</param>
    /// <param name="status">Optional status filter.</param>
    Task<IReadOnlyList<Document>> SearchAsync(string? query, int? categoryId, DocumentStatus? status);

    /// <summary>
    /// Gets a document by ID with all navigation properties.
    /// </summary>
    /// <param name="id">The document ID.</param>
    Task<Document?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets child documents (replies) for a parent document.
    /// </summary>
    /// <param name="parentId">The parent document ID.</param>
    Task<IReadOnlyList<Document>> GetByParentIdAsync(Guid parentId);

    // Command operations

    /// <summary>
    /// Creates a new document with auto-generated reference number.
    /// </summary>
    /// <param name="request">The create request with document data.</param>
    Task<Document> CreateAsync(CreateDocumentRequest request);

    /// <summary>
    /// Updates an existing document.
    /// </summary>
    /// <param name="id">The document ID.</param>
    /// <param name="request">The update request with fields to update.</param>
    Task<Document> UpdateAsync(Guid id, UpdateDocumentRequest request);

    /// <summary>
    /// Deletes a document and all associated files.
    /// </summary>
    /// <param name="id">The document ID.</param>
    Task DeleteAsync(Guid id);

    // Version management

    /// <summary>
    /// Adds a new version to an existing document.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    /// <param name="content">The file content stream.</param>
    /// <param name="originalFileName">The original file name.</param>
    Task<DocumentVersion> AddVersionAsync(Guid documentId, Stream content, string originalFileName);

    /// <summary>
    /// Gets all versions for a document ordered by version number.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    Task<IReadOnlyList<DocumentVersion>> GetVersionsAsync(Guid documentId);

    // Attachment management

    /// <summary>
    /// Adds an attachment to a document.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    /// <param name="content">The file content stream.</param>
    /// <param name="originalFileName">The original file name.</param>
    /// <param name="description">Optional description.</param>
    Task<Attachment> AddAttachmentAsync(Guid documentId, Stream content, string originalFileName, string? description);

    /// <summary>
    /// Deletes an attachment and its file.
    /// </summary>
    /// <param name="attachmentId">The attachment ID.</param>
    Task DeleteAttachmentAsync(Guid attachmentId);

    // Reference number generation

    /// <summary>
    /// Generates a new reference number for the current year.
    /// </summary>
    /// <param name="isOutgoing">True for outgoing (و), false for incoming (ص).</param>
    Task<string> GenerateReferenceNumberAsync(bool isOutgoing);
}

/// <summary>
/// Request DTO for creating a new document.
/// </summary>
/// <param name="Subject">Document subject/title (required).</param>
/// <param name="CategoryId">Category ID (required).</param>
/// <param name="Sender">Sender name/organization (optional).</param>
/// <param name="ReceivedDate">When the document was received.</param>
/// <param name="IsOutgoing">True for outgoing documents (و), false for incoming (ص).</param>
/// <param name="ParentDocumentId">Parent document ID for replies (optional).</param>
/// <param name="InitialFileContent">Initial file content stream (optional).</param>
/// <param name="InitialFileName">Initial file name (required if InitialFileContent is provided).</param>
/// <param name="DocumentType">Document type classification.</param>
/// <param name="SubType">Document sub-type classification.</param>
/// <param name="SourceEntityId">Source organization ID.</param>
/// <param name="Urgency">Urgency level.</param>
/// <param name="Confidentiality">Confidentiality level.</param>
/// <param name="ResponsiblePersonName">Responsible person name.</param>
/// <param name="ResponsiblePersonPhone">Responsible person phone.</param>
/// <param name="ResponsiblePersonEmail">Responsible person email.</param>
/// <param name="RegistrationDate">Official registration date.</param>
/// <param name="ExpectedCompletionDate">Expected completion deadline.</param>
/// <param name="FollowUpDate">Follow-up reminder date.</param>
/// <param name="Notes">Additional notes.</param>
public record CreateDocumentRequest(
    string Subject,
    int CategoryId,
    string? Sender,
    DateTime ReceivedDate,
    bool IsOutgoing,
    Guid? ParentDocumentId = null,
    Stream? InitialFileContent = null,
    string? InitialFileName = null,
    // Extended metadata (Phase 8)
    DocumentType? DocumentType = null,
    DocumentSubType? SubType = null,
    int? SourceEntityId = null,
    UrgencyLevel? Urgency = null,
    ConfidentialityLevel? Confidentiality = null,
    string? ResponsiblePersonName = null,
    string? ResponsiblePersonPhone = null,
    string? ResponsiblePersonEmail = null,
    DateTime? RegistrationDate = null,
    DateTime? ExpectedCompletionDate = null,
    DateTime? FollowUpDate = null,
    string? Notes = null,
    bool EnableOcr = true,
    System.Collections.Generic.List<EcsFileNet.Shared.Models.OcrRegion>? OcrRegions = null
);

/// <summary>
/// Request DTO for updating an existing document.
/// Only non-null fields will be updated.
/// </summary>
/// <param name="Subject">New subject (optional).</param>
/// <param name="Sender">New sender (optional).</param>
/// <param name="CategoryId">New category ID (optional).</param>
/// <param name="Status">New status (optional).</param>
public record UpdateDocumentRequest(
    string? Subject = null,
    string? Sender = null,
    int? CategoryId = null,
    DocumentStatus? Status = null
);
