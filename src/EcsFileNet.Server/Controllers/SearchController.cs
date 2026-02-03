using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// REST API controller for search operations.
/// Supports full-text search with fallback to basic LIKE queries.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SearchController : ControllerBase
{
    private readonly ISearchService _searchService;
    private readonly IDocumentService _documentService;

    public SearchController(ISearchService searchService, IDocumentService documentService)
    {
        _searchService = searchService;
        _documentService = documentService;
    }

    /// <summary>
    /// Searches documents by query text with optional filters.
    /// Uses full-text search if available, falls back to LIKE queries.
    /// </summary>
    /// <param name="query">Search query (natural language).</param>
    /// <param name="categoryId">Optional category filter.</param>
    /// <param name="status">Optional status filter.</param>
    /// <returns>Search results with metadata.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(SearchResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<SearchResponse>> Search(
        [FromQuery] string query,
        [FromQuery] int? categoryId = null,
        [FromQuery] DocumentStatus? status = null)
    {
        // Check if full-text search is available
        var isFullTextAvailable = await _searchService.IsAvailableAsync();

        IReadOnlyList<Document> results;
        if (isFullTextAvailable && !string.IsNullOrWhiteSpace(query))
        {
            results = await _searchService.SearchAsync(query, categoryId, status);
        }
        else
        {
            results = await _documentService.SearchAsync(query, categoryId, status);
        }

        return Ok(new SearchResponse
        {
            Documents = results.Select(DocumentDto.FromEntity).ToList(),
            TotalCount = results.Count,
            UsedFullText = isFullTextAvailable && !string.IsNullOrWhiteSpace(query)
        });
    }

    /// <summary>
    /// Gets the status of full-text search availability.
    /// </summary>
    /// <returns>True if full-text search is available.</returns>
    [HttpGet("status")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<ActionResult<bool>> GetSearchStatus()
    {
        var isAvailable = await _searchService.IsAvailableAsync();
        return Ok(isAvailable);
    }

    /// <summary>
    /// Find document by barcode (instant lookup).
    /// </summary>
    /// <param name="barcode">The barcode to search for.</param>
    /// <returns>Document if found, 404 if not found.</returns>
    [HttpGet("barcode/{barcode}")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentDto>> FindByBarcode(string barcode)
    {
        var document = await _searchService.FindByBarcodeAsync(barcode);

        if (document == null)
            return NotFound(new { message = $"No document found with barcode: {barcode}" });

        return Ok(DocumentDto.FromEntity(document));
    }
}
