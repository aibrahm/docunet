using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// REST API controller for querying audit log entries.
/// Provides endpoints for viewing audit history by entity, user, or recent activity.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuditController : ControllerBase
{
    private readonly IAuditService _auditService;

    public AuditController(IAuditService auditService)
    {
        _auditService = auditService;
    }

    /// <summary>
    /// Gets audit log entries for a specific entity.
    /// </summary>
    /// <param name="entityType">The type of entity (e.g., "Document", "Attachment").</param>
    /// <param name="entityId">The ID of the entity.</param>
    /// <param name="limit">Maximum number of entries to return (default: 100).</param>
    /// <returns>List of audit log entries for the entity.</returns>
    [HttpGet("entity/{entityType}/{entityId:guid}")]
    [ProducesResponseType(typeof(List<AuditLogDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AuditLogDto>>> GetByEntity(
        string entityType,
        Guid entityId,
        [FromQuery] int limit = 100)
    {
        var logs = await _auditService.GetByEntityAsync(entityType, entityId, limit);
        return Ok(logs.Select(AuditLogDto.FromEntity).ToList());
    }

    /// <summary>
    /// Gets audit log entries for a specific user.
    /// </summary>
    /// <param name="username">The username to query.</param>
    /// <param name="from">Optional start date filter (ISO 8601).</param>
    /// <param name="to">Optional end date filter (ISO 8601).</param>
    /// <param name="limit">Maximum number of entries to return (default: 100).</param>
    /// <returns>List of audit log entries for the user.</returns>
    [HttpGet("user/{username}")]
    [ProducesResponseType(typeof(List<AuditLogDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AuditLogDto>>> GetByUser(
        string username,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] int limit = 100)
    {
        var logs = await _auditService.GetByUserAsync(username, from, to, limit);
        return Ok(logs.Select(AuditLogDto.FromEntity).ToList());
    }

    /// <summary>
    /// Gets the most recent audit log entries across all entities.
    /// </summary>
    /// <param name="limit">Maximum number of entries to return (default: 100).</param>
    /// <param name="action">Optional action type filter (e.g., "DocumentViewed", "WorkflowTransitioned").</param>
    /// <returns>List of recent audit log entries.</returns>
    [HttpGet("recent")]
    [ProducesResponseType(typeof(List<AuditLogDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AuditLogDto>>> GetRecent(
        [FromQuery] int limit = 100,
        [FromQuery] string? action = null)
    {
        AuditAction? auditAction = null;
        if (!string.IsNullOrEmpty(action) && Enum.TryParse<AuditAction>(action, true, out var parsedAction))
        {
            auditAction = parsedAction;
        }

        var logs = await _auditService.GetRecentAsync(limit, auditAction);
        return Ok(logs.Select(AuditLogDto.FromEntity).ToList());
    }
}
