using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service for dashboard analytics and aggregated statistics.
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Gets a complete analytics overview for the dashboard.
    /// </summary>
    Task<DashboardAnalyticsDto> GetOverviewAsync();

    /// <summary>
    /// Gets document counts grouped by workflow stage.
    /// </summary>
    Task<IEnumerable<WorkflowStageCountDto>> GetByStageAsync();

    /// <summary>
    /// Gets document counts grouped by document type.
    /// </summary>
    Task<IEnumerable<DocumentTypeCountDto>> GetByTypeAsync();

    /// <summary>
    /// Gets document counts grouped by source entity.
    /// </summary>
    /// <param name="top">Number of top sources to return (default: 10).</param>
    Task<IEnumerable<SourceEntityCountDto>> GetBySourceAsync(int top = 10);

    /// <summary>
    /// Gets average processing times per workflow stage.
    /// </summary>
    Task<IEnumerable<ProcessingTimeDto>> GetProcessingTimesAsync();
}
