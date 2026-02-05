using Microsoft.EntityFrameworkCore;
using EcsFileNet.Server.Data;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service for document archiving operations.
/// </summary>
public class ArchiveService : IArchiveService
{
    private readonly EcsFileNetDbContext _context;
    private const int DefaultRetentionMonths = 60;

    public ArchiveService(EcsFileNetDbContext context)
    {
        _context = context;
    }

    public async Task<ArchivedDocumentDto> ArchiveAsync(
        Guid documentId,
        string? reason,
        int? retentionMonths,
        string username,
        string displayName)
    {
        var document = await _context.Documents
            .Include(d => d.Category)
            .Include(d => d.Versions)
            .Include(d => d.Attachments)
            .Include(d => d.Signatures)
            .FirstOrDefaultAsync(d => d.Id == documentId)
            ?? throw new KeyNotFoundException($"Document {documentId} not found");

        // Validate document is in Completed stage
        if (document.WorkflowStage != WorkflowStage.Completed)
        {
            throw new InvalidOperationException(
                $"Cannot archive document. Document must be in Completed stage, but is currently in {document.WorkflowStage}.");
        }

        var fromStage = document.WorkflowStage;

        // Update document with archive metadata
        document.WorkflowStage = WorkflowStage.Archived;
        document.ArchivedAt = DateTime.UtcNow;
        document.ArchivedBy = username;
        document.ArchivedByDisplayName = displayName;
        document.ArchiveReason = reason;
        document.RetentionPolicyMonths = retentionMonths ?? DefaultRetentionMonths;
        document.UpdatedAt = DateTime.UtcNow;
        document.UpdatedBy = username;

        // Deactivate any active workflow assignments
        var activeAssignments = await _context.WorkflowAssignments
            .Where(a => a.DocumentId == documentId && a.IsActive)
            .ToListAsync();
        foreach (var assignment in activeAssignments)
        {
            assignment.IsActive = false;
            assignment.CompletedAt = DateTime.UtcNow;
        }

        // Create workflow transition record
        var transition = new WorkflowTransition
        {
            Id = Guid.NewGuid(),
            DocumentId = documentId,
            FromStage = fromStage,
            ToStage = WorkflowStage.Archived,
            ActorUsername = username,
            ActorDisplayName = displayName,
            TransitionedAt = DateTime.UtcNow,
            Comment = reason ?? "Document archived"
        };
        _context.WorkflowTransitions.Add(transition);

        await _context.SaveChangesAsync();

        return ArchivedDocumentDto.FromEntity(document);
    }

    public async Task<DocumentDto> UnarchiveAsync(
        Guid documentId,
        string username,
        string displayName)
    {
        var document = await _context.Documents
            .Include(d => d.Category)
            .Include(d => d.SourceEntity)
            .Include(d => d.Versions)
            .Include(d => d.Attachments)
            .Include(d => d.WorkflowAssignments.Where(a => a.IsActive))
            .Include(d => d.WorkflowTransitions)
            .Include(d => d.WorkflowComments)
            .FirstOrDefaultAsync(d => d.Id == documentId)
            ?? throw new KeyNotFoundException($"Document {documentId} not found");

        // Validate document is in Archived stage
        if (document.WorkflowStage != WorkflowStage.Archived)
        {
            throw new InvalidOperationException(
                $"Cannot unarchive document. Document must be in Archived stage, but is currently in {document.WorkflowStage}.");
        }

        var fromStage = document.WorkflowStage;

        // Clear archive metadata and restore to Completed
        document.WorkflowStage = WorkflowStage.Completed;
        document.ArchivedAt = null;
        document.ArchivedBy = null;
        document.ArchivedByDisplayName = null;
        document.ArchiveReason = null;
        document.RetentionPolicyMonths = DefaultRetentionMonths; // Reset to default
        document.UpdatedAt = DateTime.UtcNow;
        document.UpdatedBy = username;

        // Create workflow transition record
        var transition = new WorkflowTransition
        {
            Id = Guid.NewGuid(),
            DocumentId = documentId,
            FromStage = fromStage,
            ToStage = WorkflowStage.Completed,
            ActorUsername = username,
            ActorDisplayName = displayName,
            TransitionedAt = DateTime.UtcNow,
            Comment = "Document unarchived and restored to Completed"
        };
        _context.WorkflowTransitions.Add(transition);

        await _context.SaveChangesAsync();

        return DocumentDto.FromEntity(document);
    }

    public async Task<IEnumerable<ArchivedDocumentDto>> GetArchivedDocumentsAsync(
        string? searchQuery = null,
        int? categoryId = null)
    {
        var query = _context.Documents
            .Include(d => d.Category)
            .Include(d => d.Versions)
            .Include(d => d.Attachments)
            .Include(d => d.Signatures)
            .Where(d => d.WorkflowStage == WorkflowStage.Archived)
            .AsQueryable();

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            var searchLower = searchQuery.ToLower();
            query = query.Where(d =>
                d.Subject.ToLower().Contains(searchLower) ||
                d.ReferenceNumber.ToLower().Contains(searchLower) ||
                (d.Barcode != null && d.Barcode.ToLower().Contains(searchLower)));
        }

        // Apply category filter
        if (categoryId.HasValue)
        {
            query = query.Where(d => d.CategoryId == categoryId.Value);
        }

        var documents = await query
            .OrderByDescending(d => d.ArchivedAt)
            .ToListAsync();

        return documents.Select(ArchivedDocumentDto.FromEntity);
    }

    public async Task<ArchivedDocumentDto?> GetArchivedDocumentAsync(Guid documentId)
    {
        var document = await _context.Documents
            .Include(d => d.Category)
            .Include(d => d.Versions)
            .Include(d => d.Attachments)
            .Include(d => d.Signatures)
            .FirstOrDefaultAsync(d => d.Id == documentId && d.WorkflowStage == WorkflowStage.Archived);

        return document == null ? null : ArchivedDocumentDto.FromEntity(document);
    }

    public async Task<IEnumerable<ArchivedDocumentDto>> GetDocumentsNearingRetentionExpiryAsync(int daysAhead = 30)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(daysAhead);

        // We need to calculate retention expiry in memory since it's a computed property
        // First fetch all archived documents, then filter in memory
        var archivedDocuments = await _context.Documents
            .Include(d => d.Category)
            .Include(d => d.Versions)
            .Include(d => d.Attachments)
            .Include(d => d.Signatures)
            .Where(d => d.WorkflowStage == WorkflowStage.Archived && d.ArchivedAt != null)
            .ToListAsync();

        // Filter in memory based on computed RetentionExpiryDate
        var documentsNearingExpiry = archivedDocuments
            .Where(d => d.RetentionExpiryDate <= cutoffDate)
            .OrderBy(d => d.RetentionExpiryDate)
            .Select(ArchivedDocumentDto.FromEntity);

        return documentsNearingExpiry;
    }

    public async Task<ArchiveStatisticsDto> GetArchiveStatisticsAsync()
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var startOfYear = new DateTime(now.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var thirtyDaysFromNow = now.AddDays(30);

        // Total archived
        var totalArchived = await _context.Documents
            .CountAsync(d => d.WorkflowStage == WorkflowStage.Archived);

        // Archived this month
        var archivedThisMonth = await _context.Documents
            .CountAsync(d => d.WorkflowStage == WorkflowStage.Archived &&
                           d.ArchivedAt != null &&
                           d.ArchivedAt >= startOfMonth);

        // Archived this year
        var archivedThisYear = await _context.Documents
            .CountAsync(d => d.WorkflowStage == WorkflowStage.Archived &&
                           d.ArchivedAt != null &&
                           d.ArchivedAt >= startOfYear);

        // Nearing retention expiry (within 30 days)
        // Must fetch and calculate in memory due to computed property
        var archivedWithDates = await _context.Documents
            .Where(d => d.WorkflowStage == WorkflowStage.Archived && d.ArchivedAt != null)
            .Select(d => new { d.ArchivedAt, d.RetentionPolicyMonths })
            .ToListAsync();

        var nearingExpiry = archivedWithDates
            .Count(d => d.ArchivedAt!.Value.AddMonths(d.RetentionPolicyMonths) <= thirtyDaysFromNow);

        return new ArchiveStatisticsDto(
            TotalArchived: totalArchived,
            ArchivedThisMonth: archivedThisMonth,
            ArchivedThisYear: archivedThisYear,
            NearingRetentionExpiry: nearingExpiry
        );
    }
}
