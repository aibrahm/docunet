using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service interface for archive operations in the desktop client.
/// </summary>
public interface IArchiveService
{
    /// <summary>
    /// Archives a document with optional reason and retention policy.
    /// </summary>
    /// <param name="documentId">The document ID to archive.</param>
    /// <param name="reason">Optional reason for archiving.</param>
    /// <param name="retentionMonths">Optional retention period in months (default 60).</param>
    /// <returns>The archived document DTO.</returns>
    Task<ArchivedDocumentDto> ArchiveAsync(Guid documentId, string? reason, int? retentionMonths);

    /// <summary>
    /// Unarchives (restores) a document from the archive.
    /// </summary>
    /// <param name="documentId">The document ID to unarchive.</param>
    /// <returns>The restored document.</returns>
    Task<Document> UnarchiveAsync(Guid documentId);

    /// <summary>
    /// Gets all archived documents with optional search and category filter.
    /// </summary>
    /// <param name="searchQuery">Optional search query for subject, reference, or barcode.</param>
    /// <param name="categoryId">Optional category filter.</param>
    /// <returns>List of archived document DTOs.</returns>
    Task<IEnumerable<ArchivedDocumentDto>> GetArchivedDocumentsAsync(string? searchQuery = null, int? categoryId = null);

    /// <summary>
    /// Gets a single archived document by ID.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    /// <returns>The archived document DTO or null if not found.</returns>
    Task<ArchivedDocumentDto?> GetArchivedDocumentAsync(Guid documentId);

    /// <summary>
    /// Gets documents that are nearing their retention expiry date.
    /// </summary>
    /// <param name="daysAhead">Number of days to look ahead (default 30).</param>
    /// <returns>List of archived documents nearing expiry.</returns>
    Task<IEnumerable<ArchivedDocumentDto>> GetDocumentsNearingRetentionExpiryAsync(int daysAhead = 30);

    /// <summary>
    /// Gets archive statistics summary.
    /// </summary>
    /// <returns>Archive statistics DTO.</returns>
    Task<ArchiveStatisticsDto> GetArchiveStatisticsAsync();
}
