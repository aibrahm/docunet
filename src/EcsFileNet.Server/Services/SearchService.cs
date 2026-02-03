using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EcsFileNet.Server.Data;
using EcsFileNet.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service implementation for SQL Server Full-Text Search operations.
/// Uses FREETEXT for natural language queries with Arabic language support.
/// </summary>
public class SearchService : ISearchService
{
    private readonly EcsFileNetDbContext _dbContext;
    private readonly ILogger<SearchService> _logger;

    public SearchService(EcsFileNetDbContext dbContext, ILogger<SearchService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // Check if DocumentCatalog full-text catalog exists
            var catalogExists = await _dbContext.Database
                .SqlQueryRaw<int>(
                    "SELECT COUNT(*) AS Value FROM sys.fulltext_catalogs WHERE name = 'DocumentCatalog'")
                .FirstOrDefaultAsync(cancellationToken);

            return catalogExists > 0;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to check FTS availability, assuming not available");
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Document>> SearchAsync(
        string query,
        int? categoryId = null,
        DocumentStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        // If query is empty, return all documents with optional filters
        if (string.IsNullOrWhiteSpace(query))
        {
            return await GetFilteredDocumentsAsync(categoryId, status, cancellationToken);
        }

        try
        {
            // Check if FTS is available
            var ftsAvailable = await IsAvailableAsync(cancellationToken);

            if (ftsAvailable)
            {
                return await SearchWithFtsAsync(query, categoryId, status, cancellationToken);
            }
            else
            {
                _logger.LogWarning("Full-text search not available, falling back to LIKE query");
                return await SearchWithLikeAsync(query, categoryId, status, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Full-text search failed, falling back to LIKE query");
            return await SearchWithLikeAsync(query, categoryId, status, cancellationToken);
        }
    }

    /// <summary>
    /// Performs search using SQL Server Full-Text Search with FREETEXT.
    /// </summary>
    private async Task<IReadOnlyList<Document>> SearchWithFtsAsync(
        string query,
        int? categoryId,
        DocumentStatus? status,
        CancellationToken cancellationToken)
    {
        _logger.LogDebug("Performing FTS search for query: {Query}", query);

        // Build the base SQL with FREETEXT
        var sql = @"
SELECT d.*
FROM Documents d
WHERE FREETEXT((d.Content, d.Subject), {0})";

        // Add category filter if specified
        if (categoryId.HasValue)
        {
            sql += " AND d.CategoryId = {1}";
        }

        // Add status filter if specified
        if (status.HasValue)
        {
            sql += categoryId.HasValue ? " AND d.Status = {2}" : " AND d.Status = {1}";
        }

        sql += " ORDER BY d.ReceivedDate DESC";

        // Execute the raw SQL query with proper parameter handling
        IQueryable<Document> queryable;

        if (categoryId.HasValue && status.HasValue)
        {
            queryable = _dbContext.Documents
                .FromSqlRaw(sql, query, categoryId.Value, (int)status.Value);
        }
        else if (categoryId.HasValue)
        {
            queryable = _dbContext.Documents
                .FromSqlRaw(sql, query, categoryId.Value);
        }
        else if (status.HasValue)
        {
            queryable = _dbContext.Documents
                .FromSqlRaw(sql, query, (int)status.Value);
        }
        else
        {
            queryable = _dbContext.Documents
                .FromSqlRaw(sql, query);
        }

        // Include navigation properties and execute
        var results = await queryable
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.Versions)
            .Include(d => d.Attachments)
            .Include(d => d.SourceEntity)
            .ToListAsync(cancellationToken);

        _logger.LogDebug("FTS search returned {Count} results", results.Count);
        return results;
    }

    /// <summary>
    /// Fallback search using LIKE queries when FTS is not available.
    /// </summary>
    private async Task<IReadOnlyList<Document>> SearchWithLikeAsync(
        string query,
        int? categoryId,
        DocumentStatus? status,
        CancellationToken cancellationToken)
    {
        _logger.LogDebug("Performing LIKE search for query: {Query}", query);

        var queryable = _dbContext.Documents
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.Versions)
            .Include(d => d.Attachments)
            .Include(d => d.SourceEntity)
            .Where(d => d.Subject.Contains(query) ||
                       (d.Content != null && d.Content.Contains(query)));

        if (categoryId.HasValue)
        {
            queryable = queryable.Where(d => d.CategoryId == categoryId.Value);
        }

        if (status.HasValue)
        {
            queryable = queryable.Where(d => d.Status == status.Value);
        }

        var results = await queryable
            .OrderByDescending(d => d.ReceivedDate)
            .ToListAsync(cancellationToken);

        _logger.LogDebug("LIKE search returned {Count} results", results.Count);
        return results;
    }

    /// <inheritdoc />
    public async Task<Document?> FindByBarcodeAsync(string barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return null;

        return await _dbContext.Documents
            .Include(d => d.Category)
            .Include(d => d.Versions)
            .Include(d => d.Attachments)
            .Include(d => d.SourceEntity)
            .FirstOrDefaultAsync(d => d.Barcode == barcode);
    }

    /// <summary>
    /// Gets all documents with optional category and status filters (no search query).
    /// </summary>
    private async Task<IReadOnlyList<Document>> GetFilteredDocumentsAsync(
        int? categoryId,
        DocumentStatus? status,
        CancellationToken cancellationToken)
    {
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
            .OrderByDescending(d => d.ReceivedDate)
            .ToListAsync(cancellationToken);
    }
}
