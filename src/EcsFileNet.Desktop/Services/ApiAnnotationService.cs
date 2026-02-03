using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// API client implementation for document annotation operations.
/// Calls the server API endpoints.
/// </summary>
public class ApiAnnotationService : IAnnotationService
{
    private readonly ApiClient _apiClient;

    public ApiAnnotationService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentAnnotationDto>> GetAnnotationsAsync(Guid documentId)
    {
        var result = await _apiClient.GetAsync<List<DocumentAnnotationDto>>(
            $"api/annotations/document/{documentId}");
        return result ?? new List<DocumentAnnotationDto>();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentAnnotationDto>> GetAnnotationsForPageAsync(Guid documentId, int pageNumber)
    {
        var result = await _apiClient.GetAsync<List<DocumentAnnotationDto>>(
            $"api/annotations/document/{documentId}/page/{pageNumber}");
        return result ?? new List<DocumentAnnotationDto>();
    }

    /// <inheritdoc />
    public async Task<DocumentAnnotationDto> CreateAnnotationAsync(Guid documentId, CreateAnnotationRequest request)
    {
        var result = await _apiClient.PostAsync<DocumentAnnotationDto>(
            $"api/annotations/document/{documentId}", request);
        return result!;
    }

    /// <inheritdoc />
    public async Task<DocumentAnnotationDto> UpdateAnnotationAsync(Guid annotationId, UpdateAnnotationRequest request)
    {
        var result = await _apiClient.PutAsync<DocumentAnnotationDto>(
            $"api/annotations/{annotationId}", request);
        return result!;
    }

    /// <inheritdoc />
    public async Task DeleteAnnotationAsync(Guid annotationId)
    {
        await _apiClient.DeleteAsync($"api/annotations/{annotationId}");
    }
}
