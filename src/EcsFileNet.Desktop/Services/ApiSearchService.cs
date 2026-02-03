using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Search service implementation that calls the server API.
/// Provides full-text search operations through HTTP.
/// </summary>
public class ApiSearchService : ISearchService
{
    private readonly ApiClient _apiClient;

    public ApiSearchService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Document>> SearchAsync(
        string query,
        int? categoryId = null,
        DocumentStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var queryString = $"?query={Uri.EscapeDataString(query)}";
        if (categoryId.HasValue) queryString += $"&categoryId={categoryId}";
        if (status.HasValue) queryString += $"&status={status}";

        var result = await _apiClient.GetAsync<SearchResponse>($"api/search{queryString}", cancellationToken);
        return result?.Documents.Select(MapToDocument).ToList() ?? new List<Document>();
    }

    /// <inheritdoc />
    public async Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _apiClient.GetAsync<SearchStatusResponse>("api/search/status", cancellationToken);
            return result?.IsAvailable ?? false;
        }
        catch
        {
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<Document?> FindByBarcodeAsync(string barcode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return null;

        try
        {
            var dto = await _apiClient.GetAsync<DocumentDto>(
                $"api/search/barcode/{Uri.EscapeDataString(barcode)}",
                cancellationToken);

            return dto == null ? null : MapToDocument(dto);
        }
        catch
        {
            return null;
        }
    }

    private static Document MapToDocument(DocumentDto dto) => new()
    {
        Id = dto.Id,
        ReferenceNumber = dto.ReferenceNumber,
        Barcode = dto.Barcode,
        Subject = dto.Subject,
        Content = dto.Content,
        CategoryId = dto.CategoryId,
        Sender = dto.Sender,
        ReceivedDate = dto.ReceivedDate,
        Status = dto.Status,
        OcrStatus = dto.OcrStatus,
        ParentDocumentId = dto.ParentDocumentId,
        CreatedAt = dto.CreatedAt,
        UpdatedAt = dto.UpdatedAt,
        CreatedBy = dto.CreatedBy,
        UpdatedBy = dto.UpdatedBy,
        Category = dto.CategoryName != null ? new Category { Id = dto.CategoryId, Name = dto.CategoryName } : null!
    };
}

/// <summary>
/// Response DTO for search status endpoint.
/// </summary>
internal record SearchStatusResponse
{
    public bool IsAvailable { get; init; }
}
