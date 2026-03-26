using EcsFileNet.Server.Data;
using EcsFileNet.Shared.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Document service with CRUD operations, automatic reference number generation,
/// barcode generation, and deadline calculation.
/// </summary>
public class DocumentService : IDocumentService
{
    private readonly EcsFileNetDbContext _db;
    private readonly IFileStorageService _fileStorage;
    private readonly IConfidentialityService _confidentiality;
    private readonly IHttpContextAccessor _httpContext;
    private readonly ITopicService _topicService;

    public DocumentService(
        EcsFileNetDbContext db,
        IFileStorageService fileStorage,
        IConfidentialityService confidentiality,
        IHttpContextAccessor httpContext,
        ITopicService topicService)
    {
        _db = db;
        _fileStorage = fileStorage;
        _confidentiality = confidentiality;
        _httpContext = httpContext;
        _topicService = topicService;
    }

    /// <inheritdoc />
    public async Task<Document> CreateAsync(Document document, Stream? fileStream, string? fileName, string createdBy)
    {
        // Use a transaction to prevent race conditions on sequence numbers
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            // 1. Set Id
            document.Id = Guid.NewGuid();

            // 2. Set ReceivedDate to now (always today)
            document.ReceivedDate = DateTime.UtcNow;

            // 3. Set Status based on Direction
            document.Status = document.Direction switch
            {
                DocumentDirection.Incoming => DocumentStatus.Registered,
                DocumentDirection.Outgoing => DocumentStatus.Draft,
                DocumentDirection.Internal => DocumentStatus.Registered,
                _ => DocumentStatus.Registered
            };

            // 4. Generate SequenceNumber (global auto-increment)
            var maxSequence = await _db.Documents.MaxAsync(d => (long?)d.SequenceNumber) ?? 0;
            document.SequenceNumber = maxSequence + 1;

            // 5. Generate Barcode from SequenceNumber (compact: ECS.YYYYMMDD.NNNN)
            var now = DateTime.UtcNow;
            var year = now.Year;
            document.Barcode = $"ECS.{now:yyyyMMdd}.{document.SequenceNumber:D4}";

            // 6. Generate ReferenceNumber (direction-specific yearly counter)
            document.ReferenceNumber = await GenerateReferenceNumberAsync(document.Direction, year);

            // 7. Calculate Deadline from Urgency
            document.Deadline = CalculateDeadline(document);

            // 8. Set audit fields
            document.CreatedAt = DateTime.UtcNow;
            document.CreatedBy = createdBy;

            // 9. Save document to DB
            _db.Documents.Add(document);
            await _db.SaveChangesAsync();

            // 10. If fileStream provided: save file and create DocumentVersion record
            if (fileStream != null && !string.IsNullOrEmpty(fileName))
            {
                var filePath = await _fileStorage.SaveDocumentVersionAsync(
                    document.Id, 1, fileStream, fileName);

                var version = new DocumentVersion
                {
                    DocumentId = document.Id,
                    VersionNumber = 1,
                    FilePath = filePath,
                    FileName = fileName,
                    FileSize = fileStream.Length,
                    ContentType = GetContentType(fileName),
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = createdBy
                };

                _db.DocumentVersions.Add(version);
                await _db.SaveChangesAsync();
            }

            // 11. Create TimelineEntry
            var timelineEntry = new TimelineEntry
            {
                DocumentId = document.Id,
                EntryType = TimelineEntryType.Created,
                Content = "Document registered",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy
            };

            _db.TimelineEntries.Add(timelineEntry);
            await _db.SaveChangesAsync();

            // 12. Auto-create topic from document subject
            if (!string.IsNullOrWhiteSpace(document.Subject))
            {
                var topic = await _topicService.GetOrCreateFromSubjectAsync(document.Subject, createdBy);
                document.PrimaryTopicId = topic.Id;
                await _db.SaveChangesAsync();

                await _topicService.TagDocumentAsync(document.Id, topic.Id);
            }

            await transaction.CommitAsync();

            // 12. Return saved document with navigation properties loaded
            return (await GetByIdAsync(document.Id))!;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<Document?> GetByIdAsync(Guid id)
    {
        var user = _httpContext.HttpContext?.User;

        var query = _db.Documents
            .Include(d => d.Category)
            .Include(d => d.SourceEntity)
            .Include(d => d.RecipientOrg)
            .Include(d => d.PrimaryTopic)
            .Include(d => d.ResponseTo)
            .Include(d => d.Responses)
            .Include(d => d.Versions)
            .Include(d => d.TimelineEntries.OrderByDescending(t => t.CreatedAt))
            .AsQueryable();

        if (user != null)
        {
            query = _confidentiality.FilterByConfidentiality(query, user);
        }

        return await query.FirstOrDefaultAsync(d => d.Id == id);
    }

    /// <inheritdoc />
    public async Task<Document?> GetByBarcodeAsync(string barcode)
    {
        var user = _httpContext.HttpContext?.User;

        var query = _db.Documents
            .Include(d => d.Category)
            .Include(d => d.SourceEntity)
            .AsQueryable();

        if (user != null)
        {
            query = _confidentiality.FilterByConfidentiality(query, user);
        }

        return await query.FirstOrDefaultAsync(d => d.Barcode == barcode);
    }

    /// <inheritdoc />
    public async Task<Document?> GetByReferenceNumberAsync(string refNumber)
    {
        var user = _httpContext.HttpContext?.User;

        var query = _db.Documents
            .Include(d => d.Category)
            .Include(d => d.SourceEntity)
            .AsQueryable();

        if (user != null)
        {
            query = _confidentiality.FilterByConfidentiality(query, user);
        }

        return await query.FirstOrDefaultAsync(d => d.ReferenceNumber == refNumber);
    }

    /// <inheritdoc />
    public async Task<(List<Document> Items, int TotalCount)> GetListAsync(
        int page, int pageSize, DocumentDirection? direction = null, string? search = null,
        DocumentStatus? status = null, int? categoryId = null,
        UrgencyLevel? urgency = null, DateTime? dateFrom = null, DateTime? dateTo = null)
    {
        var user = _httpContext.HttpContext?.User;

        var query = _db.Documents
            .Include(d => d.Category)
            .Include(d => d.SourceEntity)
            .Include(d => d.RecipientOrg)
            .AsQueryable();

        // Apply confidentiality filter
        if (user != null)
        {
            query = _confidentiality.FilterByConfidentiality(query, user);
        }

        // Apply direction filter
        if (direction.HasValue)
        {
            query = query.Where(d => d.Direction == direction.Value);
        }

        // Apply search filter (case-insensitive)
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(d =>
                d.ReferenceNumber.ToLower().Contains(term) ||
                d.Subject.ToLower().Contains(term) ||
                d.Barcode.ToLower().Contains(term) ||
                (d.SourceEntity != null && d.SourceEntity.Name.ToLower().Contains(term)) ||
                (d.RecipientOrg != null && d.RecipientOrg.Name.ToLower().Contains(term)));
        }

        // Apply status filter
        if (status.HasValue)
        {
            query = query.Where(d => d.Status == status.Value);
        }

        // Apply category filter
        if (categoryId.HasValue)
        {
            query = query.Where(d => d.CategoryId == categoryId.Value);
        }

        // Apply urgency filter
        if (urgency.HasValue)
        {
            query = query.Where(d => d.Urgency == urgency.Value);
        }

        // Apply date range filter
        if (dateFrom.HasValue)
        {
            query = query.Where(d => d.ReceivedDate >= dateFrom.Value);
        }
        if (dateTo.HasValue)
        {
            var endOfDay = dateTo.Value.Date.AddDays(1);
            query = query.Where(d => d.ReceivedDate < endOfDay);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    /// <inheritdoc />
    public async Task<DocumentVersion> AddVersionAsync(Guid documentId, Stream fileStream, string fileName, string contentType, string createdBy)
    {
        var document = await _db.Documents
            .Include(d => d.Versions)
            .FirstOrDefaultAsync(d => d.Id == documentId)
            ?? throw new KeyNotFoundException($"Document with ID {documentId} not found.");

        // Calculate next version number
        var nextVersion = document.Versions.Any()
            ? document.Versions.Max(v => v.VersionNumber) + 1
            : 1;

        // Save file via storage service
        var filePath = await _fileStorage.SaveDocumentVersionAsync(documentId, nextVersion, fileStream, fileName);

        // Create version record
        var version = new DocumentVersion
        {
            DocumentId = documentId,
            VersionNumber = nextVersion,
            FilePath = filePath,
            FileName = fileName,
            FileSize = fileStream.Length,
            ContentType = contentType,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        _db.DocumentVersions.Add(version);
        await _db.SaveChangesAsync();

        return version;
    }

    /// <inheritdoc />
    public async Task<Document> UpdateAsync(Document document, string updatedBy)
    {
        document.UpdatedAt = DateTime.UtcNow;
        document.UpdatedBy = updatedBy;

        _db.Documents.Update(document);
        await _db.SaveChangesAsync();

        return (await GetByIdAsync(document.Id))!;
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id)
    {
        var document = await _db.Documents
            .Include(d => d.Versions)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (document == null)
            throw new KeyNotFoundException($"Document with ID {id} not found.");

        // Delete associated files
        foreach (var version in document.Versions)
        {
            await _fileStorage.DeleteFileAsync(version.FilePath);
        }

        _db.Documents.Remove(document);
        await _db.SaveChangesAsync();
    }

    // --- Workflow methods ---

    /// <inheritdoc />
    public async Task<Document> ApproveAsync(Guid documentId, string? comment, string userId)
    {
        var document = await _db.Documents.FindAsync(documentId)
            ?? throw new KeyNotFoundException($"Document with ID {documentId} not found.");

        if (document.Direction == DocumentDirection.Incoming)
            throw new InvalidOperationException("Incoming documents do not go through the approval workflow.");

        if (document.Status != DocumentStatus.Draft)
            throw new InvalidOperationException($"Only Draft documents can be approved. Current status: {document.Status}.");

        var oldStatus = document.Status.ToString();
        document.Status = DocumentStatus.Approved;
        document.UpdatedAt = DateTime.UtcNow;
        document.UpdatedBy = userId;

        // Status change timeline entry
        _db.TimelineEntries.Add(new TimelineEntry
        {
            DocumentId = documentId,
            EntryType = TimelineEntryType.StatusChanged,
            Content = string.IsNullOrWhiteSpace(comment) ? "Document approved" : $"Document approved: {comment}",
            OldValue = oldStatus,
            NewValue = "Approved",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        });

        // If comment provided, also create AdminAction entry
        if (!string.IsNullOrWhiteSpace(comment))
        {
            _db.TimelineEntries.Add(new TimelineEntry
            {
                DocumentId = documentId,
                EntryType = TimelineEntryType.AdminAction,
                Content = comment,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            });
        }

        await _db.SaveChangesAsync();
        return (await GetByIdAsync(documentId))!;
    }

    /// <inheritdoc />
    public async Task<Document> RejectAsync(Guid documentId, string comment, string userId)
    {
        var document = await _db.Documents.FindAsync(documentId)
            ?? throw new KeyNotFoundException($"Document with ID {documentId} not found.");

        if (document.Direction == DocumentDirection.Incoming)
            throw new InvalidOperationException("Incoming documents do not go through the rejection workflow.");

        if (document.Status != DocumentStatus.Draft && document.Status != DocumentStatus.Approved)
            throw new InvalidOperationException($"Only Draft or Approved documents can be rejected. Current status: {document.Status}.");

        var oldStatus = document.Status.ToString();
        document.Status = DocumentStatus.Rejected;
        document.UpdatedAt = DateTime.UtcNow;
        document.UpdatedBy = userId;

        _db.TimelineEntries.Add(new TimelineEntry
        {
            DocumentId = documentId,
            EntryType = TimelineEntryType.StatusChanged,
            Content = $"Document rejected: {comment}",
            OldValue = oldStatus,
            NewValue = "Rejected",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        });

        await _db.SaveChangesAsync();
        return (await GetByIdAsync(documentId))!;
    }

    /// <inheritdoc />
    public async Task<Document> ResubmitAsync(Guid documentId, string userId)
    {
        var document = await _db.Documents.FindAsync(documentId)
            ?? throw new KeyNotFoundException($"Document with ID {documentId} not found.");

        if (document.Status != DocumentStatus.Rejected)
            throw new InvalidOperationException($"Only Rejected documents can be resubmitted. Current status: {document.Status}.");

        document.Status = DocumentStatus.Draft;
        document.UpdatedAt = DateTime.UtcNow;
        document.UpdatedBy = userId;

        _db.TimelineEntries.Add(new TimelineEntry
        {
            DocumentId = documentId,
            EntryType = TimelineEntryType.StatusChanged,
            Content = "Document resubmitted for review",
            OldValue = "Rejected",
            NewValue = "Draft",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        });

        await _db.SaveChangesAsync();
        return (await GetByIdAsync(documentId))!;
    }

    /// <inheritdoc />
    public async Task<Document> MarkAsSentAsync(Guid documentId, DateTime? sentDate, string? deliveryMethod, string? notes, string userId)
    {
        var document = await _db.Documents.FindAsync(documentId)
            ?? throw new KeyNotFoundException($"Document with ID {documentId} not found.");

        if (document.Status != DocumentStatus.Approved)
            throw new InvalidOperationException($"Only Approved documents can be marked as sent. Current status: {document.Status}.");

        document.Status = DocumentStatus.Sent;
        document.UpdatedAt = DateTime.UtcNow;
        document.UpdatedBy = userId;

        // Build descriptive content
        var actualSentDate = sentDate ?? DateTime.UtcNow;
        var details = new List<string> { $"Document sent on {actualSentDate:yyyy-MM-dd}" };
        if (!string.IsNullOrWhiteSpace(deliveryMethod))
            details.Add($"via {deliveryMethod}");
        if (!string.IsNullOrWhiteSpace(notes))
            details.Add(notes);

        _db.TimelineEntries.Add(new TimelineEntry
        {
            DocumentId = documentId,
            EntryType = TimelineEntryType.StatusChanged,
            Content = string.Join(". ", details),
            OldValue = "Approved",
            NewValue = "Sent",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        });

        await _db.SaveChangesAsync();
        return (await GetByIdAsync(documentId))!;
    }

    /// <inheritdoc />
    public async Task<(List<Document> Items, int TotalCount)> GetPendingReviewAsync(int page, int pageSize)
    {
        var user = _httpContext.HttpContext?.User;

        var query = _db.Documents
            .Include(d => d.Category)
            .Include(d => d.SourceEntity)
            .Where(d => d.Status == DocumentStatus.Draft && d.Direction != DocumentDirection.Incoming)
            .AsQueryable();

        if (user != null)
        {
            query = _confidentiality.FilterByConfidentiality(query, user);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(d => d.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    /// <inheritdoc />
    public async Task<Document> RecordActionAsync(Guid documentId, string actionTaken, string userId)
    {
        var document = await _db.Documents.FindAsync(documentId)
            ?? throw new KeyNotFoundException($"Document with ID {documentId} not found.");

        if (document.Direction != DocumentDirection.Incoming)
            throw new InvalidOperationException("Only incoming documents support the Record Action workflow.");

        if (document.Status != DocumentStatus.Registered)
            throw new InvalidOperationException($"Only Registered documents can have an action recorded. Current status: {document.Status}.");

        document.Status = DocumentStatus.ActionRecorded;
        document.ActionTaken = actionTaken;
        document.ActionTakenBy = userId;
        document.ActionTakenAt = DateTime.UtcNow;
        document.UpdatedAt = DateTime.UtcNow;
        document.UpdatedBy = userId;

        _db.TimelineEntries.Add(new TimelineEntry
        {
            DocumentId = documentId,
            EntryType = TimelineEntryType.ActionRecorded,
            Content = $"Action recorded: {actionTaken}",
            OldValue = "Registered",
            NewValue = "ActionRecorded",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        });

        await _db.SaveChangesAsync();
        return (await GetByIdAsync(documentId))!;
    }

    /// <inheritdoc />
    public async Task<Document> MarkAsDeliveredAsync(Guid documentId, string deliveredTo, string userId)
    {
        var document = await _db.Documents.FindAsync(documentId)
            ?? throw new KeyNotFoundException($"Document with ID {documentId} not found.");

        if (document.Direction != DocumentDirection.Incoming)
            throw new InvalidOperationException("Only incoming documents support the delivery workflow.");

        if (document.Status != DocumentStatus.ActionRecorded)
            throw new InvalidOperationException($"Only ActionRecorded documents can be marked as delivered. Current status: {document.Status}.");

        document.Status = DocumentStatus.Delivered;
        document.DeliveredTo = deliveredTo;
        document.DeliveredAt = DateTime.UtcNow;
        document.UpdatedAt = DateTime.UtcNow;
        document.UpdatedBy = userId;

        _db.TimelineEntries.Add(new TimelineEntry
        {
            DocumentId = documentId,
            EntryType = TimelineEntryType.DocumentDelivered,
            Content = $"Document delivered to: {deliveredTo}",
            OldValue = "ActionRecorded",
            NewValue = "Delivered",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        });

        await _db.SaveChangesAsync();
        return (await GetByIdAsync(documentId))!;
    }

    /// <summary>
    /// Generates the next reference number for the given direction and year.
    /// Format: ####/و/YYYY (incoming), ####/ص/YYYY (outgoing), ####/د/YYYY (internal)
    /// </summary>
    private async Task<string> GenerateReferenceNumberAsync(DocumentDirection direction, int year)
    {
        // Direction suffix using Arabic characters
        var suffix = direction switch
        {
            DocumentDirection.Incoming => "و",   // وارد (incoming)
            DocumentDirection.Outgoing => "ص",   // صادر (outgoing)
            DocumentDirection.Internal => "د",   // داخلي (internal)
            _ => "و"
        };

        // Query max sequence for current year + direction
        // Reference numbers look like "0012/و/2026" — extract the sequence part
        var yearStr = year.ToString();
        var pattern = $"/{suffix}/{yearStr}";

        var maxRefNum = await _db.Documents
            .Where(d => d.Direction == direction && d.ReferenceNumber.EndsWith(pattern))
            .MaxAsync(d => (long?)d.SequenceNumber);

        // For ref number counting, we need a direction-specific counter
        // We count documents with matching direction + year pattern
        var countForDirection = await _db.Documents
            .Where(d => d.Direction == direction && d.ReferenceNumber.EndsWith(pattern))
            .CountAsync();

        var nextSequence = countForDirection + 1;

        return $"{nextSequence:D4}/{suffix}/{yearStr}";
    }

    /// <summary>
    /// Calculates the deadline based on urgency level and received date.
    /// </summary>
    private static DateTime? CalculateDeadline(Document document)
    {
        return document.Urgency switch
        {
            UrgencyLevel.Normal => document.ReceivedDate.AddDays(7),
            UrgencyLevel.Urgent => document.ReceivedDate.AddDays(5),
            UrgencyLevel.VeryUrgent => document.ReceivedDate.AddHours(48),
            UrgencyLevel.Custom => document.CustomDays.HasValue
                ? document.ReceivedDate.AddDays(document.CustomDays.Value)
                : document.ReceivedDate.AddDays(7),
            _ => document.ReceivedDate.AddDays(7)
        };
    }

    /// <summary>
    /// Gets MIME content type from file extension.
    /// </summary>
    private static string GetContentType(string fileName)
    {
        var extension = Path.GetExtension(fileName)?.ToLowerInvariant();
        return extension switch
        {
            ".pdf" => "application/pdf",
            ".tif" or ".tiff" => "image/tiff",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            _ => "application/octet-stream"
        };
    }
}
