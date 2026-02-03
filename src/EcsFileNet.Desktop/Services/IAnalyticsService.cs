using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Client-side analytics service interface.
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Get complete analytics overview for dashboard.
    /// </summary>
    Task<DashboardAnalyticsDto?> GetOverviewAsync();

    /// <summary>
    /// Get document counts by workflow stage.
    /// </summary>
    Task<IEnumerable<WorkflowStageCountDto>> GetByStageAsync();

    /// <summary>
    /// Get document counts by type (Incoming/Outgoing/Internal).
    /// </summary>
    Task<IEnumerable<DocumentTypeCountDto>> GetByTypeAsync();

    /// <summary>
    /// Get document counts by source entity.
    /// </summary>
    Task<IEnumerable<SourceEntityCountDto>> GetBySourceAsync(int top = 10);

    /// <summary>
    /// Get average processing times per workflow stage.
    /// </summary>
    Task<IEnumerable<ProcessingTimeDto>> GetProcessingTimesAsync();
}
