using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EcsFileNet.Server.Data;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service implementation for document CRUD operations, version management, and attachments.
/// </summary>
public class DocumentService : IDocumentService
{
    private readonly EcsFileNetDbContext _dbContext;
    private readonly IFileStorageService _fileStorage;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ISearchService _searchService;
    private readonly ILogger<DocumentService> _logger;

    public DocumentService(
        EcsFileNetDbContext dbContext,
        IFileStorageService fileStorage,
        IServiceScopeFactory scopeFactory,
        ISearchService searchService,
        ILogger<DocumentService> logger)
    {
        _dbContext = dbContext;
        _fileStorage = fileStorage;
        _scopeFactory = scopeFactory;
        _searchService = searchService;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Document>> GetAllAsync()
    {
        return await _dbContext.Documents
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.Versions)
            .Include(d => d.Attachments)
            .Include(d => d.SourceEntity)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Document>> SearchAsync(string? query, int? categoryId, DocumentStatus? status)
    {
        // Use full-text search service for queries
        if (!string.IsNullOrWhiteSpace(query))
        {
            return await _searchService.SearchAsync(query, categoryId, status);
        }

        // No query provided - return all documents with optional filters
        var queryable = _dbContext.Documents
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.Versions)
            .Include(d => d.Attachments)
            .Include(d => d.SourceEntity)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            queryable = queryable.Where(d => d.CategoryId == categoryId.Value);
        }

        if (status.HasValue)
        {
            queryable = queryable.Where(d => d.Status == status.Value);
        }

        return await queryable
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Document?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Documents
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.Versions.OrderBy(v => v.VersionNumber))
            .Include(d => d.Attachments)
            .Include(d => d.SourceEntity)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Document>> GetByParentIdAsync(Guid parentId)
    {
        return await _dbContext.Documents
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.SourceEntity)
            .Where(d => d.ParentDocumentId == parentId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Document> CreateAsync(CreateDocumentRequest request)
    {
        var now = DateTime.UtcNow;
        var currentUser = "system"; // TODO: Get from JWT claims

        // Generate reference number
        var referenceNumber = await GenerateReferenceNumberAsync(request.IsOutgoing);

        // Generate barcode (format: ECS-YYYY-NNNNNN where NNNNNN is zero-padded sequence)
        var barcode = await GenerateBarcodeAsync();

        var document = new Document
        {
            Id = Guid.NewGuid(),
            ReferenceNumber = referenceNumber,
            Barcode = barcode,
            Subject = request.Subject,
            CategoryId = request.CategoryId,
            Sender = request.Sender,
            ReceivedDate = request.ReceivedDate,
            ParentDocumentId = request.ParentDocumentId,
            Status = DocumentStatus.Draft,
            CreatedAt = now,
            CreatedBy = currentUser,
            UpdatedAt = now,
            UpdatedBy = currentUser,
            // Extended metadata fields (Phase 8)
            DocumentType = request.DocumentType ?? DocumentType.Incoming,
            SubType = request.SubType ?? DocumentSubType.General,
            SourceEntityId = request.SourceEntityId,
            Urgency = request.Urgency ?? UrgencyLevel.Normal,
            Confidentiality = request.Confidentiality ?? ConfidentialityLevel.Public,
            ResponsiblePersonName = request.ResponsiblePersonName,
            ResponsiblePersonPhone = request.ResponsiblePersonPhone,
            ResponsiblePersonEmail = request.ResponsiblePersonEmail,
            RegistrationDate = request.RegistrationDate,
            ExpectedCompletionDate = request.ExpectedCompletionDate,
            FollowUpDate = request.FollowUpDate,
            Notes = request.Notes
        };

        _dbContext.Documents.Add(document);
        await _dbContext.SaveChangesAsync();

        // Return with includes
        return (await GetByIdAsync(document.Id))!;
    }

    /// <inheritdoc />
    public async Task<Document> UpdateAsync(Guid id, UpdateDocumentRequest request)
    {
        var document = await _dbContext.Documents.FindAsync(id);
        if (document == null)
        {
            throw new InvalidOperationException($"Document with ID {id} not found.");
        }

        var now = DateTime.UtcNow;
        var currentUser = "system"; // TODO: Get from JWT claims

        // Update only non-null fields
        if (request.Subject != null)
        {
            document.Subject = request.Subject;
        }

        if (request.Sender != null)
        {
            document.Sender = request.Sender;
        }

        if (request.CategoryId.HasValue)
        {
            document.CategoryId = request.CategoryId.Value;
        }

        if (request.Status.HasValue)
        {
            document.Status = request.Status.Value;
        }

        // Extended metadata fields (Phase 8)
        if (request.DocumentType.HasValue)
        {
            document.DocumentType = request.DocumentType.Value;
        }

        if (request.SubType.HasValue)
        {
            document.SubType = request.SubType.Value;
        }

        if (request.SourceEntityId.HasValue)
        {
            document.SourceEntityId = request.SourceEntityId.Value;
        }

        if (request.Urgency.HasValue)
        {
            document.Urgency = request.Urgency.Value;
        }

        if (request.Confidentiality.HasValue)
        {
            document.Confidentiality = request.Confidentiality.Value;
        }

        if (request.ResponsiblePersonName != null)
        {
            document.ResponsiblePersonName = request.ResponsiblePersonName;
        }

        if (request.ResponsiblePersonPhone != null)
        {
            document.ResponsiblePersonPhone = request.ResponsiblePersonPhone;
        }

        if (request.ResponsiblePersonEmail != null)
        {
            document.ResponsiblePersonEmail = request.ResponsiblePersonEmail;
        }

        if (request.RegistrationDate.HasValue)
        {
            document.RegistrationDate = request.RegistrationDate.Value;
        }

        if (request.ExpectedCompletionDate.HasValue)
        {
            document.ExpectedCompletionDate = request.ExpectedCompletionDate.Value;
        }

        if (request.ActualCompletionDate.HasValue)
        {
            document.ActualCompletionDate = request.ActualCompletionDate.Value;
        }

        if (request.FollowUpDate.HasValue)
        {
            document.FollowUpDate = request.FollowUpDate.Value;
        }

        if (request.Notes != null)
        {
            document.Notes = request.Notes;
        }

        document.UpdatedAt = now;
        document.UpdatedBy = currentUser;

        await _dbContext.SaveChangesAsync();

        return (await GetByIdAsync(id))!;
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id)
    {
        var document = await _dbContext.Documents
            .Include(d => d.Versions)
            .Include(d => d.Attachments)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (document == null)
        {
            throw new InvalidOperationException($"Document with ID {id} not found.");
        }

        // Delete version files first
        foreach (var version in document.Versions)
        {
            await _fileStorage.DeleteFileAsync(version.FilePath);
        }

        // Delete attachment files
        foreach (var attachment in document.Attachments)
        {
            await _fileStorage.DeleteFileAsync(attachment.FilePath);
        }

        // Delete DB record (cascades to versions and attachments)
        _dbContext.Documents.Remove(document);
        await _dbContext.SaveChangesAsync();
    }

    /// <inheritdoc />
    public async Task<DocumentVersion> AddVersionAsync(Guid documentId, Stream content, string originalFileName)
    {
        var now = DateTime.UtcNow;
        var currentUser = "system"; // TODO: Get from JWT claims

        return await AddVersionInternalAsync(documentId, content, originalFileName, currentUser, now);
    }

    private async Task<DocumentVersion> AddVersionInternalAsync(
        Guid documentId,
        Stream content,
        string originalFileName,
        string currentUser,
        DateTime now)
    {
        // Verify document exists
        var documentExists = await _dbContext.Documents.AnyAsync(d => d.Id == documentId);
        if (!documentExists)
        {
            throw new InvalidOperationException($"Document with ID {documentId} not found.");
        }

        // Get next version number
        var maxVersion = await _dbContext.DocumentVersions
            .Where(v => v.DocumentId == documentId)
            .MaxAsync(v => (int?)v.VersionNumber) ?? 0;

        var nextVersion = maxVersion + 1;

        // Get file size before saving
        var fileSize = content.Length;

        // Save file to storage
        var filePath = await _fileStorage.SaveDocumentVersionAsync(documentId, nextVersion, content, originalFileName);

        var version = new DocumentVersion
        {
            Id = Guid.NewGuid(),
            DocumentId = documentId,
            VersionNumber = nextVersion,
            FilePath = filePath,
            FileSize = fileSize,
            MimeType = GetMimeType(originalFileName),
            OriginalFileName = originalFileName,
            CreatedAt = now,
            CreatedBy = currentUser
        };

        _dbContext.DocumentVersions.Add(version);
        await _dbContext.SaveChangesAsync();

        // Trigger background text extraction (fire-and-forget)
        TriggerBackgroundTextExtraction(documentId);

        return version;
    }

    /// <summary>
    /// Triggers background text extraction for a document.
    /// Uses fire-and-forget pattern to avoid blocking the request.
    /// </summary>
    private void TriggerBackgroundTextExtraction(Guid documentId)
    {
        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var textExtractor = scope.ServiceProvider.GetService<ITextExtractionService>();
                var linkingService = scope.ServiceProvider.GetService<IDocumentLinkingService>();
                var dbContext = scope.ServiceProvider.GetRequiredService<EcsFileNetDbContext>();

                if (textExtractor == null)
                {
                    _logger.LogWarning("Text extraction service not available for document {DocumentId}", documentId);
                    return;
                }

                var doc = await dbContext.Documents
                    .Include(d => d.Versions)
                    .FirstOrDefaultAsync(d => d.Id == documentId);

                if (doc == null || doc.Versions.Count == 0) return;

                var latestVersion = doc.Versions.OrderByDescending(v => v.VersionNumber).First();
                var fullPath = _fileStorage.GetFullPath(latestVersion.FilePath);

                var extractedText = await textExtractor.ExtractTextAsync(fullPath);

                if (!string.IsNullOrWhiteSpace(extractedText))
                {
                    doc.Content = extractedText;
                    doc.OcrStatus = OcrStatus.Completed;

                    // Update keywords for linking
                    if (linkingService != null)
                    {
                        await linkingService.UpdateKeywordsAsync(documentId, extractedText);
                    }
                }
                else
                {
                    doc.OcrStatus = OcrStatus.NotApplicable;
                }

                await dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Background text extraction failed for document {DocumentId}", documentId);
            }
        });
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentVersion>> GetVersionsAsync(Guid documentId)
    {
        return await _dbContext.DocumentVersions
            .AsNoTracking()
            .Where(v => v.DocumentId == documentId)
            .OrderBy(v => v.VersionNumber)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Attachment>> GetAttachmentsAsync(Guid documentId)
    {
        return await _dbContext.Attachments
            .AsNoTracking()
            .Where(a => a.DocumentId == documentId)
            .OrderBy(a => a.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Attachment> AddAttachmentAsync(Guid documentId, Stream content, string originalFileName, string? description)
    {
        // Verify document exists
        var documentExists = await _dbContext.Documents.AnyAsync(d => d.Id == documentId);
        if (!documentExists)
        {
            throw new InvalidOperationException($"Document with ID {documentId} not found.");
        }

        var now = DateTime.UtcNow;
        var currentUser = "system"; // TODO: Get from JWT claims
        var attachmentId = Guid.NewGuid();

        // Get file size before saving
        var fileSize = content.Length;

        // Save file to storage
        var filePath = await _fileStorage.SaveAttachmentAsync(documentId, attachmentId, content, originalFileName);

        var attachment = new Attachment
        {
            Id = attachmentId,
            DocumentId = documentId,
            FilePath = filePath,
            FileSize = fileSize,
            MimeType = GetMimeType(originalFileName),
            OriginalFileName = originalFileName,
            Description = description,
            CreatedAt = now,
            CreatedBy = currentUser
        };

        _dbContext.Attachments.Add(attachment);
        await _dbContext.SaveChangesAsync();

        return attachment;
    }

    /// <inheritdoc />
    public async Task DeleteAttachmentAsync(Guid attachmentId)
    {
        var attachment = await _dbContext.Attachments.FindAsync(attachmentId);
        if (attachment == null)
        {
            throw new InvalidOperationException($"Attachment with ID {attachmentId} not found.");
        }

        // Delete file first
        await _fileStorage.DeleteFileAsync(attachment.FilePath);

        // Delete DB record
        _dbContext.Attachments.Remove(attachment);
        await _dbContext.SaveChangesAsync();
    }

    /// <inheritdoc />
    public async Task<string> GenerateReferenceNumberAsync(bool isOutgoing)
    {
        var suffix = isOutgoing ? "و" : "ص";

        // Get the max reference number with this suffix
        var prefix = $"/{suffix}";

        var maxNumber = await _dbContext.Documents
            .Where(d => d.ReferenceNumber.EndsWith(prefix))
            .Select(d => d.ReferenceNumber)
            .ToListAsync();

        // Parse and find max number
        var maxSeq = 0;
        foreach (var refNum in maxNumber)
        {
            var parts = refNum.Split('/');
            if (parts.Length >= 1 && int.TryParse(parts[0], out var seq))
            {
                if (seq > maxSeq)
                {
                    maxSeq = seq;
                }
            }
        }

        var newSeq = maxSeq + 1;
        return $"{newSeq}/{suffix}";
    }

    /// <summary>
    /// Generates a unique barcode for a new document.
    /// Format: ECS-YYYY-NNNNNN (e.g., ECS-2026-000001)
    /// </summary>
    private async Task<string> GenerateBarcodeAsync()
    {
        var year = DateTime.UtcNow.Year;
        var prefix = $"ECS-{year}-";

        // Get highest barcode number for current year
        var lastBarcode = await _dbContext.Documents
            .Where(d => d.Barcode != null && d.Barcode.StartsWith(prefix))
            .OrderByDescending(d => d.Barcode)
            .Select(d => d.Barcode)
            .FirstOrDefaultAsync();

        int nextNumber = 1;
        if (lastBarcode != null)
        {
            var numberPart = lastBarcode.Substring(prefix.Length);
            if (int.TryParse(numberPart, out var lastNumber))
            {
                nextNumber = lastNumber + 1;
            }
        }

        return $"{prefix}{nextNumber:D6}";
    }

    /// <summary>
    /// Gets MIME type based on file extension.
    /// </summary>
    private static string GetMimeType(string fileName)
    {
        var extension = Path.GetExtension(fileName)?.ToLowerInvariant();

        return extension switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".ppt" => "application/vnd.ms-powerpoint",
            ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            ".tif" or ".tiff" => "image/tiff",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".bmp" => "image/bmp",
            ".txt" => "text/plain",
            ".rtf" => "application/rtf",
            ".html" or ".htm" => "text/html",
            ".xml" => "application/xml",
            ".zip" => "application/zip",
            ".rar" => "application/x-rar-compressed",
            _ => "application/octet-stream"
        };
    }
}
