using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Deadline service implementation that calls the server API.
/// </summary>
public class ApiDeadlineService : IDeadlineService
{
    private readonly ApiClient _apiClient;

    public ApiDeadlineService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <inheritdoc />
    public async Task<DeadlineSummaryDto> GetSummaryAsync()
    {
        return await _apiClient.GetAsync<DeadlineSummaryDto>("api/deadline/summary")
            ?? new DeadlineSummaryDto(0, 0, 0, 0, Array.Empty<DeadlineAlertDto>());
    }

    /// <inheritdoc />
    public async Task<IEnumerable<DeadlineAlertDto>> GetOverdueAsync()
    {
        return await _apiClient.GetAsync<IEnumerable<DeadlineAlertDto>>("api/deadline/overdue")
            ?? Array.Empty<DeadlineAlertDto>();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<DeadlineAlertDto>> GetDueSoonAsync(int withinDays = 3)
    {
        return await _apiClient.GetAsync<IEnumerable<DeadlineAlertDto>>($"api/deadline/due-soon?days={withinDays}")
            ?? Array.Empty<DeadlineAlertDto>();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<DeadlineAlertDto>> GetFollowUpsAsync(int withinDays = 7)
    {
        return await _apiClient.GetAsync<IEnumerable<DeadlineAlertDto>>($"api/deadline/follow-ups?days={withinDays}")
            ?? Array.Empty<DeadlineAlertDto>();
    }
}
