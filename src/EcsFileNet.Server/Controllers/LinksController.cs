using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// REST API controller for document linking operations.
/// Provides link management, suggestions, and keyword retrieval.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LinksController : ControllerBase
{
    private readonly IDocumentLinkingService _linkingService;

    public LinksController(IDocumentLinkingService linkingService)
    {
        _linkingService = linkingService;
    }

    /// <summary>
    /// Gets all links for a document (both outgoing and incoming).
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    /// <returns>List of document links.</returns>
    [HttpGet("document/{documentId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<DocumentLinkDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DocumentLinkDto>>> GetLinksForDocument(Guid documentId)
    {
        var links = await _linkingService.GetLinksForDocumentAsync(documentId);
        return Ok(links.Select(DocumentLinkDto.FromEntity));
    }

    /// <summary>
    /// Creates a link between two documents.
    /// </summary>
    /// <param name="request">The create request with source, target, and link type.</param>
    /// <returns>The created link.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(DocumentLinkDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DocumentLinkDto>> CreateLink([FromBody] CreateLinkRequest request)
    {
        try
        {
            var link = await _linkingService.CreateLinkAsync(
                request.SourceId,
                request.TargetId,
                request.LinkType,
                null); // TODO: Get createdBy from JWT claims

            return CreatedAtAction(
                nameof(GetLinksForDocument),
                new { documentId = request.SourceId },
                DocumentLinkDto.FromEntity(link));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a document link.
    /// </summary>
    /// <param name="linkId">The link ID.</param>
    /// <returns>No content if successful.</returns>
    [HttpDelete("{linkId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteLink(Guid linkId)
    {
        await _linkingService.DeleteLinkAsync(linkId);
        return NoContent();
    }

    /// <summary>
    /// Gets similar document suggestions based on keyword overlap.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    /// <param name="maxSuggestions">Maximum number of suggestions to return. Default is 5.</param>
    /// <returns>List of document suggestions sorted by similarity score.</returns>
    [HttpGet("suggestions/{documentId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<DocumentSuggestionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DocumentSuggestionDto>>> GetSuggestions(
        Guid documentId,
        [FromQuery] int maxSuggestions = 5)
    {
        var suggestions = await _linkingService.GetSuggestionsAsync(documentId, maxSuggestions);
        return Ok(suggestions.Select(s => new DocumentSuggestionDto
        {
            DocumentId = s.DocumentId,
            ReferenceNumber = s.ReferenceNumber,
            Subject = s.Subject,
            SimilarityScore = s.Score
        }));
    }

    /// <summary>
    /// Gets extracted keywords for a document.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    /// <returns>List of keywords sorted by score.</returns>
    [HttpGet("keywords/{documentId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<string>>> GetKeywords(Guid documentId)
    {
        var keywords = await _linkingService.GetKeywordsAsync(documentId);
        return Ok(keywords.Select(k => k.Keyword));
    }

    /// <summary>
    /// Checks if a link can be created between two documents.
    /// </summary>
    /// <param name="sourceId">The source document ID.</param>
    /// <param name="targetId">The target document ID.</param>
    /// <returns>True if the link can be created.</returns>
    [HttpGet("can-link")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<ActionResult<bool>> CanLink(
        [FromQuery] Guid sourceId,
        [FromQuery] Guid targetId)
    {
        var canLink = await _linkingService.CanLinkAsync(sourceId, targetId);
        return Ok(canLink);
    }
}
