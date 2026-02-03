using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service interface for full-text search operations.
/// </summary>
public interface ISearchService
{
    /// <summary>
    /// Searches documents using SQL Server Full-Text Search.
    /// Searches both Content (OCR text) and Subject fields.
    /// </summary>
    /// <param name="query">Search query (natural language).</param>
    /// <param name="categoryId">Optional category filter.</param>
    /// <param name="status">Optional status filter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Matching documents ordered by relevance.</returns>
    Task<IReadOnlyList<Document>> SearchAsync(
        string query,
        int? categoryId = null,
        DocumentStatus? status = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if full-text search is available.
    /// </summary>
    /// <returns>True if FTS catalog exists and is populated.</returns>
    Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a document by its barcode (exact match).
    /// </summary>
    /// <param name="barcode">The barcode to search for.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The document if found, null otherwise.</returns>
    Task<Document?> FindByBarcodeAsync(string barcode, CancellationToken cancellationToken = default);
}
