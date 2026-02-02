using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;
using System.Security.Claims;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// API controller for deadline tracking and alerts.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DeadlineController : ControllerBase
{
    private readonly IDeadlineService _deadlineService;

    public DeadlineController(IDeadlineService deadlineService)
    {
        _deadlineService = deadlineService;
    }

    /// <summary>
    /// Gets a summary of deadline alerts for the dashboard.
    /// </summary>
    /// <returns>Summary with counts and top alerts.</returns>
    [HttpGet("summary")]
    public async Task<ActionResult<DeadlineSummaryDto>> GetSummary()
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value
            ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var summary = await _deadlineService.GetSummaryAsync(username);
        return Ok(summary);
    }

    /// <summary>
    /// Gets documents that are past their expected completion date.
    /// </summary>
    /// <returns>List of overdue document alerts.</returns>
    [HttpGet("overdue")]
    public async Task<ActionResult<IEnumerable<DeadlineAlertDto>>> GetOverdue()
    {
        var alerts = await _deadlineService.GetOverdueAsync();
        return Ok(alerts);
    }

    /// <summary>
    /// Gets documents due within the specified number of days.
    /// </summary>
    /// <param name="days">Number of days to look ahead (default: 3).</param>
    /// <returns>List of due-soon document alerts.</returns>
    [HttpGet("due-soon")]
    public async Task<ActionResult<IEnumerable<DeadlineAlertDto>>> GetDueSoon([FromQuery] int days = 3)
    {
        var alerts = await _deadlineService.GetDueSoonAsync(days);
        return Ok(alerts);
    }

    /// <summary>
    /// Gets documents with follow-up dates within the specified number of days.
    /// </summary>
    /// <param name="days">Number of days to look ahead (default: 7).</param>
    /// <returns>List of follow-up document alerts.</returns>
    [HttpGet("follow-ups")]
    public async Task<ActionResult<IEnumerable<DeadlineAlertDto>>> GetFollowUps([FromQuery] int days = 7)
    {
        var alerts = await _deadlineService.GetFollowUpsAsync(days);
        return Ok(alerts);
    }
}
