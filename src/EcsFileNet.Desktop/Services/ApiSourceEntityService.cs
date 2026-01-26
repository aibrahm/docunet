using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Source entity service implementation that calls the server API.
/// </summary>
public class ApiSourceEntityService : ISourceEntityService
{
    private readonly ApiClient _apiClient;

    public ApiSourceEntityService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SourceEntity>> GetAllAsync()
    {
        var dtos = await _apiClient.GetAsync<List<SourceEntityDto>>("api/sourceentities?activeOnly=false");
        return dtos?.Select(MapToEntity).ToList() ?? new List<SourceEntity>();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SourceEntity>> GetActiveAsync()
    {
        var dtos = await _apiClient.GetAsync<List<SourceEntityDto>>("api/sourceentities?activeOnly=true");
        return dtos?.Select(MapToEntity).ToList() ?? new List<SourceEntity>();
    }

    /// <inheritdoc />
    public async Task<SourceEntity?> GetByIdAsync(int id)
    {
        try
        {
            var dto = await _apiClient.GetAsync<SourceEntityDto>($"api/sourceentities/{id}");
            return dto != null ? MapToEntity(dto) : null;
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    private static SourceEntity MapToEntity(SourceEntityDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        NameEn = dto.NameEn,
        Code = dto.Code,
        IsActive = dto.IsActive,
        DisplayOrder = dto.DisplayOrder
    };
}
