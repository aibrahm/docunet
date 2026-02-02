using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Client-side service for querying deadline alerts.
/// </summary>
public interface IDeadlineService
{
    /// <summary>
    /// Gets a summary of deadline alerts for the dashboard.
    /// </summary>
    Task<DeadlineSummaryDto> GetSummaryAsync();

    /// <summary>
    /// Gets documents that are past their expected completion date.
    /// </summary>
    Task<IEnumerable<DeadlineAlertDto>> GetOverdueAsync();

    /// <summary>
    /// Gets documents due within the specified number of days.
    /// </summary>
    /// <param name="withinDays">Number of days to look ahead (default: 3).</param>
    Task<IEnumerable<DeadlineAlertDto>> GetDueSoonAsync(int withinDays = 3);

    /// <summary>
    /// Gets documents with follow-up dates within the specified number of days.
    /// </summary>
    /// <param name="withinDays">Number of days to look ahead (default: 7).</param>
    Task<IEnumerable<DeadlineAlertDto>> GetFollowUpsAsync(int withinDays = 7);
}
