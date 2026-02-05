using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service for document archiving operations.
/// </summary>
public interface IArchiveService
{
    /// <summary>
    /// Archives a document, transitioning it to the Archived stage.
    /// </summary>
    Task<ArchivedDocumentDto> ArchiveAsync(Guid documentId, string? reason, int? retentionMonths, string username, string displayName);

    /// <summary>
    /// Unarchives a document, restoring it to the Completed stage.
    /// </summary>
    Task<DocumentDto> UnarchiveAsync(Guid documentId, string username, string displayName);

    /// <summary>
    /// Gets all archived documents with optional filtering.
    /// </summary>
    Task<IEnumerable<ArchivedDocumentDto>> GetArchivedDocumentsAsync(string? searchQuery = null, int? categoryId = null);

    /// <summary>
    /// Gets a single archived document by ID.
    /// </summary>
    Task<ArchivedDocumentDto?> GetArchivedDocumentAsync(Guid documentId);

    /// <summary>
    /// Gets documents nearing retention expiry.
    /// </summary>
    Task<IEnumerable<ArchivedDocumentDto>> GetDocumentsNearingRetentionExpiryAsync(int daysAhead = 30);

    /// <summary>
    /// Gets archive statistics.
    /// </summary>
    Task<ArchiveStatisticsDto> GetArchiveStatisticsAsync();
}
