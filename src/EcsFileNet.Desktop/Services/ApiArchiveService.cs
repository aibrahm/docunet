using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// API-based implementation of the archive service.
/// Communicates with the server via HTTP API endpoints.
/// </summary>
public class ApiArchiveService : IArchiveService
{
    private readonly ApiClient _apiClient;

    public ApiArchiveService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <inheritdoc />
    public async Task<ArchivedDocumentDto> ArchiveAsync(Guid documentId, string? reason, int? retentionMonths)
    {
        var request = new ArchiveDocumentRequest(reason, retentionMonths);
        var result = await _apiClient.PostAsync<ArchivedDocumentDto>($"api/archive/{documentId}", request);
        return result ?? throw new InvalidOperationException("Failed to archive document");
    }

    /// <inheritdoc />
    public async Task<Document> UnarchiveAsync(Guid documentId)
    {
        // DELETE /api/archive/{id} returns the unarchived document
        // Using a custom HTTP method since ApiClient.DeleteAsync doesn't return a response
        var result = await _apiClient.DeleteWithResponseAsync<Document>($"api/archive/{documentId}");
        return result ?? throw new InvalidOperationException("Failed to unarchive document");
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ArchivedDocumentDto>> GetArchivedDocumentsAsync(string? searchQuery = null, int? categoryId = null)
    {
        var queryParams = new List<string>();
        if (!string.IsNullOrWhiteSpace(searchQuery))
            queryParams.Add($"search={Uri.EscapeDataString(searchQuery)}");
        if (categoryId.HasValue)
            queryParams.Add($"categoryId={categoryId.Value}");

        var endpoint = "api/archive";
        if (queryParams.Count > 0)
            endpoint += "?" + string.Join("&", queryParams);

        var result = await _apiClient.GetAsync<IEnumerable<ArchivedDocumentDto>>(endpoint);
        return result ?? Array.Empty<ArchivedDocumentDto>();
    }

    /// <inheritdoc />
    public async Task<ArchivedDocumentDto?> GetArchivedDocumentAsync(Guid documentId)
    {
        return await _apiClient.GetAsync<ArchivedDocumentDto>($"api/archive/{documentId}");
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ArchivedDocumentDto>> GetDocumentsNearingRetentionExpiryAsync(int daysAhead = 30)
    {
        var result = await _apiClient.GetAsync<IEnumerable<ArchivedDocumentDto>>($"api/archive/expiring?days={daysAhead}");
        return result ?? Array.Empty<ArchivedDocumentDto>();
    }

    /// <inheritdoc />
    public async Task<ArchiveStatisticsDto> GetArchiveStatisticsAsync()
    {
        var result = await _apiClient.GetAsync<ArchiveStatisticsDto>("api/archive/statistics");
        return result ?? new ArchiveStatisticsDto(0, 0, 0, 0);
    }
}
