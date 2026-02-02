using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service for querying documents by deadline status.
/// </summary>
public interface IDeadlineService
{
    /// <summary>
    /// Gets a summary of deadline alerts for the dashboard.
    /// </summary>
    /// <param name="username">Optional username to filter assignments.</param>
    Task<DeadlineSummaryDto> GetSummaryAsync(string? username = null);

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
