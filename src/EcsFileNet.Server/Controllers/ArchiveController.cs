using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;
using System.Security.Claims;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// REST API controller for document archive operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ArchiveController : ControllerBase
{
    private readonly IArchiveService _archiveService;
    private readonly IDocumentService _documentService;
    private readonly IAuditService _auditService;

    public ArchiveController(
        IArchiveService archiveService,
        IDocumentService documentService,
        IAuditService auditService)
    {
        _archiveService = archiveService;
        _documentService = documentService;
        _auditService = auditService;
    }

    /// <summary>
    /// Archives a document.
    /// </summary>
    /// <param name="id">Document ID to archive</param>
    /// <param name="request">Archive request with reason and retention policy</param>
    /// <returns>The archived document details</returns>
    [HttpPost("{id:guid}")]
    [ProducesResponseType(typeof(ArchivedDocumentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ArchivedDocumentDto>> Archive(
        Guid id,
        [FromBody] ArchiveDocumentRequest request)
    {
        var (username, displayName) = GetCurrentUser();

        try
        {
            // Get document subject before archiving for audit
            var document = await _documentService.GetByIdAsync(id);
            var subject = document?.Subject ?? "Unknown";

            var result = await _archiveService.ArchiveAsync(
                id,
                request.Reason,
                request.RetentionPolicyMonths,
                username,
                displayName);

            // Fire-and-forget audit log
            var (_, _, ip, userAgent) = GetUserContext();
            _ = _auditService.LogAsync(
                AuditAction.DocumentArchived,
                "Document",
                id,
                subject,
                username,
                displayName,
                ip,
                userAgent,
                new { Reason = request.Reason, RetentionPolicyMonths = request.RetentionPolicyMonths });

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Unarchives (restores) a document back to Completed stage.
    /// </summary>
    /// <param name="id">Document ID to unarchive</param>
    /// <returns>The restored document details</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentDto>> Unarchive(Guid id)
    {
        var (username, displayName) = GetCurrentUser();

        try
        {
            // Get document subject before unarchiving for audit
            var document = await _documentService.GetByIdAsync(id);
            var subject = document?.Subject ?? "Unknown";

            var result = await _archiveService.UnarchiveAsync(id, username, displayName);

            // Fire-and-forget audit log
            var (_, _, ip, userAgent) = GetUserContext();
            _ = _auditService.LogAsync(
                AuditAction.DocumentUnarchived,
                "Document",
                id,
                subject,
                username,
                displayName,
                ip,
                userAgent);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Lists all archived documents with optional filtering.
    /// </summary>
    /// <param name="search">Search query for subject, reference number, or barcode</param>
    /// <param name="categoryId">Filter by category ID</param>
    /// <returns>List of archived documents</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ArchivedDocumentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ArchivedDocumentDto>>> GetAll(
        [FromQuery] string? search = null,
        [FromQuery] int? categoryId = null)
    {
        var documents = await _archiveService.GetArchivedDocumentsAsync(search, categoryId);
        return Ok(documents);
    }

    /// <summary>
    /// Gets a single archived document by ID.
    /// </summary>
    /// <param name="id">Document ID</param>
    /// <returns>The archived document details</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ArchivedDocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ArchivedDocumentDto>> GetById(Guid id)
    {
        var document = await _archiveService.GetArchivedDocumentAsync(id);

        if (document == null)
            return NotFound($"Archived document {id} not found");

        return Ok(document);
    }

    /// <summary>
    /// Gets documents nearing retention expiry.
    /// </summary>
    /// <param name="days">Number of days ahead to check (default: 30)</param>
    /// <returns>List of documents nearing retention expiry</returns>
    [HttpGet("expiring")]
    [ProducesResponseType(typeof(IEnumerable<ArchivedDocumentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ArchivedDocumentDto>>> GetExpiring(
        [FromQuery] int days = 30)
    {
        if (days < 1)
            return BadRequest("Days must be at least 1");

        var documents = await _archiveService.GetDocumentsNearingRetentionExpiryAsync(days);
        return Ok(documents);
    }

    /// <summary>
    /// Gets archive statistics.
    /// </summary>
    /// <returns>Archive statistics summary</returns>
    [HttpGet("statistics")]
    [ProducesResponseType(typeof(ArchiveStatisticsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ArchiveStatisticsDto>> GetStatistics()
    {
        var statistics = await _archiveService.GetArchiveStatisticsAsync();
        return Ok(statistics);
    }

    private (string Username, string DisplayName) GetCurrentUser()
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value
            ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? "unknown";
        var displayName = User.FindFirst("display_name")?.Value
            ?? User.FindFirst(ClaimTypes.GivenName)?.Value
            ?? username;
        return (username, displayName);
    }

    private (string Username, string? DisplayName, string? Ip, string? UserAgent) GetUserContext()
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value
            ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? "unknown";
        var displayName = User.FindFirst("display_name")?.Value
            ?? User.FindFirst(ClaimTypes.GivenName)?.Value;
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.ToString();
        return (username, displayName, ip, userAgent);
    }
}
