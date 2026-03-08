using EcsFileNet.Server.Data;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Manages document linking: Response To (single reply-to) and References (many-to-many).
/// When Response To is set, auto-threads the document into the target's primary topic.
/// </summary>
public class DocumentLinkService : IDocumentLinkService
{
    private readonly EcsFileNetDbContext _db;
    private readonly ITopicService _topicService;

    public DocumentLinkService(EcsFileNetDbContext db, ITopicService topicService)
    {
        _db = db;
        _topicService = topicService;
    }

    public async Task SetResponseToAsync(Guid documentId, Guid targetDocumentId, string userId)
    {
        if (documentId == targetDocumentId)
            throw new InvalidOperationException("A document cannot be a response to itself.");

        var document = await _db.Documents.FindAsync(documentId)
            ?? throw new KeyNotFoundException($"Document {documentId} not found.");

        var target = await _db.Documents.FindAsync(targetDocumentId)
            ?? throw new KeyNotFoundException($"Target document {targetDocumentId} not found.");

        // Clear previous ResponseTo if different
        document.ResponseToId = targetDocumentId;

        // Auto-thread: inherit target's primary topic
        if (target.PrimaryTopicId.HasValue)
        {
            document.PrimaryTopicId = target.PrimaryTopicId;
            await _topicService.TagDocumentAsync(documentId, target.PrimaryTopicId.Value);
        }

        // Timeline entry
        _db.TimelineEntries.Add(new TimelineEntry
        {
            DocumentId = documentId,
            EntryType = TimelineEntryType.LinkedDocument,
            Content = $"Set as response to: {target.ReferenceNumber} - {target.Subject}",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        });

        document.UpdatedAt = DateTime.UtcNow;
        document.UpdatedBy = userId;

        await _db.SaveChangesAsync();
    }

    public async Task ClearResponseToAsync(Guid documentId, string userId)
    {
        var document = await _db.Documents.FindAsync(documentId)
            ?? throw new KeyNotFoundException($"Document {documentId} not found.");

        if (document.ResponseToId == null)
            return; // Nothing to clear

        document.ResponseToId = null;

        // Timeline entry (do NOT remove topic association)
        _db.TimelineEntries.Add(new TimelineEntry
        {
            DocumentId = documentId,
            EntryType = TimelineEntryType.LinkedDocument,
            Content = "Removed response-to link",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        });

        document.UpdatedAt = DateTime.UtcNow;
        document.UpdatedBy = userId;

        await _db.SaveChangesAsync();
    }

    public async Task<DocumentReferenceDto> AddReferenceAsync(Guid sourceDocumentId, Guid targetDocumentId, string userId)
    {
        if (sourceDocumentId == targetDocumentId)
            throw new InvalidOperationException("A document cannot reference itself.");

        var source = await _db.Documents.FindAsync(sourceDocumentId)
            ?? throw new KeyNotFoundException($"Source document {sourceDocumentId} not found.");

        var target = await _db.Documents.FindAsync(targetDocumentId)
            ?? throw new KeyNotFoundException($"Target document {targetDocumentId} not found.");

        // Check for existing reference
        var exists = await _db.DocumentReferences.AnyAsync(r =>
            r.SourceDocumentId == sourceDocumentId && r.TargetDocumentId == targetDocumentId);

        if (exists)
            throw new InvalidOperationException("This reference already exists.");

        var reference = new DocumentReference
        {
            SourceDocumentId = sourceDocumentId,
            TargetDocumentId = targetDocumentId
        };

        _db.DocumentReferences.Add(reference);

        // Timeline entry on source
        _db.TimelineEntries.Add(new TimelineEntry
        {
            DocumentId = sourceDocumentId,
            EntryType = TimelineEntryType.LinkedDocument,
            Content = $"Added reference to: {target.ReferenceNumber} - {target.Subject}",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        });

        source.UpdatedAt = DateTime.UtcNow;
        source.UpdatedBy = userId;

        await _db.SaveChangesAsync();

        return DocumentReferenceDto.FromDocument(target, DateTime.UtcNow);
    }

    public async Task RemoveReferenceAsync(Guid sourceDocumentId, Guid targetDocumentId, string userId)
    {
        var reference = await _db.DocumentReferences.FirstOrDefaultAsync(r =>
            r.SourceDocumentId == sourceDocumentId && r.TargetDocumentId == targetDocumentId)
            ?? throw new KeyNotFoundException("Reference not found.");

        var target = await _db.Documents.FindAsync(targetDocumentId);

        _db.DocumentReferences.Remove(reference);

        // Timeline entry
        _db.TimelineEntries.Add(new TimelineEntry
        {
            DocumentId = sourceDocumentId,
            EntryType = TimelineEntryType.LinkedDocument,
            Content = $"Removed reference to: {target?.ReferenceNumber ?? targetDocumentId.ToString()}",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        });

        var source = await _db.Documents.FindAsync(sourceDocumentId);
        if (source != null)
        {
            source.UpdatedAt = DateTime.UtcNow;
            source.UpdatedBy = userId;
        }

        await _db.SaveChangesAsync();
    }

    public async Task<List<DocumentReferenceDto>> GetReferencesAsync(Guid documentId)
    {
        return await _db.DocumentReferences
            .Where(r => r.SourceDocumentId == documentId)
            .Include(r => r.TargetDocument)
            .OrderByDescending(r => r.Id)
            .Select(r => new DocumentReferenceDto
            {
                DocumentId = r.TargetDocument.Id,
                ReferenceNumber = r.TargetDocument.ReferenceNumber,
                Subject = r.TargetDocument.Subject,
                Direction = r.TargetDocument.Direction,
                Status = r.TargetDocument.Status
            })
            .ToListAsync();
    }

    public async Task<List<DocumentReferenceDto>> GetReferencedByAsync(Guid documentId)
    {
        return await _db.DocumentReferences
            .Where(r => r.TargetDocumentId == documentId)
            .Include(r => r.SourceDocument)
            .OrderByDescending(r => r.Id)
            .Select(r => new DocumentReferenceDto
            {
                DocumentId = r.SourceDocument.Id,
                ReferenceNumber = r.SourceDocument.ReferenceNumber,
                Subject = r.SourceDocument.Subject,
                Direction = r.SourceDocument.Direction,
                Status = r.SourceDocument.Status
            })
            .ToListAsync();
    }

    public async Task<List<DocumentReferenceDto>> SearchDocumentsForLinkingAsync(string query, Guid excludeDocumentId, int maxResults = 10)
    {
        if (string.IsNullOrWhiteSpace(query))
            return new List<DocumentReferenceDto>();

        var queryLower = query.ToLower();

        return await _db.Documents
            .Where(d => d.Id != excludeDocumentId)
            .Where(d =>
                d.ReferenceNumber.ToLower().Contains(queryLower) ||
                d.Barcode.ToLower().Contains(queryLower) ||
                d.Subject.ToLower().Contains(queryLower))
            .OrderByDescending(d => d.CreatedAt)
            .Take(maxResults)
            .Select(d => new DocumentReferenceDto
            {
                DocumentId = d.Id,
                ReferenceNumber = d.ReferenceNumber,
                Subject = d.Subject,
                Direction = d.Direction,
                Status = d.Status
            })
            .ToListAsync();
    }
}
