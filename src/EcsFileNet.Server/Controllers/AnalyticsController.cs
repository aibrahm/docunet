using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// API controller for dashboard analytics and statistics.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;

    public AnalyticsController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    /// <summary>
    /// Gets a complete analytics overview for the dashboard.
    /// </summary>
    /// <returns>Combined analytics data including counts and distributions.</returns>
    [HttpGet("overview")]
    public async Task<ActionResult<DashboardAnalyticsDto>> GetOverview()
    {
        var result = await _analyticsService.GetOverviewAsync();
        return Ok(result);
    }

    /// <summary>
    /// Gets document counts grouped by workflow stage.
    /// </summary>
    /// <returns>List of stage counts.</returns>
    [HttpGet("by-stage")]
    public async Task<ActionResult<IEnumerable<WorkflowStageCountDto>>> GetByStage()
    {
        var result = await _analyticsService.GetByStageAsync();
        return Ok(result);
    }

    /// <summary>
    /// Gets document counts grouped by document type.
    /// </summary>
    /// <returns>List of type counts.</returns>
    [HttpGet("by-type")]
    public async Task<ActionResult<IEnumerable<DocumentTypeCountDto>>> GetByType()
    {
        var result = await _analyticsService.GetByTypeAsync();
        return Ok(result);
    }

    /// <summary>
    /// Gets document counts grouped by source entity.
    /// </summary>
    /// <param name="top">Number of top sources to return (default: 10).</param>
    /// <returns>List of source counts.</returns>
    [HttpGet("by-source")]
    public async Task<ActionResult<IEnumerable<SourceEntityCountDto>>> GetBySource([FromQuery] int top = 10)
    {
        var result = await _analyticsService.GetBySourceAsync(top);
        return Ok(result);
    }

    /// <summary>
    /// Gets average processing times per workflow stage.
    /// </summary>
    /// <returns>List of processing time metrics.</returns>
    [HttpGet("processing-times")]
    public async Task<ActionResult<IEnumerable<ProcessingTimeDto>>> GetProcessingTimes()
    {
        var result = await _analyticsService.GetProcessingTimesAsync();
        return Ok(result);
    }
}
