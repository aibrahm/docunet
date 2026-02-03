using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Analytics service that fetches data from server API.
/// </summary>
public class ApiAnalyticsService : IAnalyticsService
{
    private readonly ApiClient _apiClient;

    public ApiAnalyticsService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <inheritdoc />
    public async Task<DashboardAnalyticsDto?> GetOverviewAsync()
    {
        try
        {
            return await _apiClient.GetAsync<DashboardAnalyticsDto>("api/analytics/overview");
        }
        catch
        {
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<WorkflowStageCountDto>> GetByStageAsync()
    {
        try
        {
            var result = await _apiClient.GetAsync<IEnumerable<WorkflowStageCountDto>>("api/analytics/by-stage");
            return result ?? Array.Empty<WorkflowStageCountDto>();
        }
        catch
        {
            return Array.Empty<WorkflowStageCountDto>();
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<DocumentTypeCountDto>> GetByTypeAsync()
    {
        try
        {
            var result = await _apiClient.GetAsync<IEnumerable<DocumentTypeCountDto>>("api/analytics/by-type");
            return result ?? Array.Empty<DocumentTypeCountDto>();
        }
        catch
        {
            return Array.Empty<DocumentTypeCountDto>();
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<SourceEntityCountDto>> GetBySourceAsync(int top = 10)
    {
        try
        {
            var result = await _apiClient.GetAsync<IEnumerable<SourceEntityCountDto>>($"api/analytics/by-source?top={top}");
            return result ?? Array.Empty<SourceEntityCountDto>();
        }
        catch
        {
            return Array.Empty<SourceEntityCountDto>();
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ProcessingTimeDto>> GetProcessingTimesAsync()
    {
        try
        {
            var result = await _apiClient.GetAsync<IEnumerable<ProcessingTimeDto>>("api/analytics/processing-times");
            return result ?? Array.Empty<ProcessingTimeDto>();
        }
        catch
        {
            return Array.Empty<ProcessingTimeDto>();
        }
    }
}
