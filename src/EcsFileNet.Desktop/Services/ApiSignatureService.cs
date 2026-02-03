using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// API-based signature service that communicates with the server.
/// </summary>
public class ApiSignatureService : ISignatureService
{
    private readonly ApiClient _apiClient;

    public ApiSignatureService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentSignatureDto>> GetSignaturesAsync(Guid documentId)
    {
        var result = await _apiClient.GetAsync<List<DocumentSignatureDto>>($"api/signatures/document/{documentId}");
        return result ?? new List<DocumentSignatureDto>();
    }

    /// <inheritdoc />
    public async Task<DocumentSignatureDto?> GetSignatureAsync(Guid signatureId)
    {
        return await _apiClient.GetAsync<DocumentSignatureDto>($"api/signatures/{signatureId}");
    }

    /// <inheritdoc />
    public async Task<SignatureSummaryDto> GetSignatureSummaryAsync(Guid documentId)
    {
        var result = await _apiClient.GetAsync<SignatureSummaryDto>($"api/signatures/document/{documentId}/summary");
        return result ?? new SignatureSummaryDto(documentId, 0, 0, 0, 0, true, null);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentSignatureDto>> GetPendingSignaturesForCurrentUserAsync()
    {
        var result = await _apiClient.GetAsync<List<DocumentSignatureDto>>("api/signatures/pending");
        return result ?? new List<DocumentSignatureDto>();
    }

    /// <inheritdoc />
    public async Task<DocumentSignatureDto> CreateSignatureRequirementAsync(Guid documentId, CreateSignatureRequest request)
    {
        var result = await _apiClient.PostAsync<DocumentSignatureDto>($"api/signatures/document/{documentId}", request);
        return result ?? throw new InvalidOperationException("Failed to create signature requirement");
    }

    /// <inheritdoc />
    public async Task<DocumentSignatureDto> CaptureSignatureAsync(Guid signatureId, CaptureSignatureRequest request)
    {
        var result = await _apiClient.PostAsync<DocumentSignatureDto>($"api/signatures/{signatureId}/sign", request);
        return result ?? throw new InvalidOperationException("Failed to capture signature");
    }

    /// <inheritdoc />
    public async Task<DocumentSignatureDto> RejectSignatureAsync(Guid signatureId, RejectSignatureRequest request)
    {
        var result = await _apiClient.PostAsync<DocumentSignatureDto>($"api/signatures/{signatureId}/reject", request);
        return result ?? throw new InvalidOperationException("Failed to reject signature");
    }

    /// <inheritdoc />
    public async Task<DocumentSignatureDto> ReassignSignatureAsync(Guid signatureId, ReassignSignatureRequest request)
    {
        var result = await _apiClient.PutAsync<DocumentSignatureDto>($"api/signatures/{signatureId}/reassign", request);
        return result ?? throw new InvalidOperationException("Failed to reassign signature");
    }

    /// <inheritdoc />
    public async Task DeleteSignatureAsync(Guid signatureId)
    {
        await _apiClient.DeleteAsync($"api/signatures/{signatureId}");
    }
}
