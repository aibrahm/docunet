using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Category service implementation that calls the server API.
/// Provides all category CRUD operations through HTTP.
/// </summary>
public class ApiCategoryService : ICategoryService
{
    private readonly ApiClient _apiClient;

    public ApiCategoryService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Category>> GetAllAsync()
    {
        var dtos = await _apiClient.GetAsync<List<CategoryDto>>("api/categories?activeOnly=false");
        return dtos?.Select(MapToCategory).ToList() ?? new List<Category>();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Category>> GetActiveAsync()
    {
        var dtos = await _apiClient.GetAsync<List<CategoryDto>>("api/categories?activeOnly=true");
        return dtos?.Select(MapToCategory).ToList() ?? new List<Category>();
    }

    /// <inheritdoc />
    public async Task<Category?> GetByIdAsync(int id)
    {
        try
        {
            var dto = await _apiClient.GetAsync<CategoryDto>($"api/categories/{id}");
            return dto != null ? MapToCategory(dto) : null;
        }
        catch (System.Net.Http.HttpRequestException)
        {
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<Category> CreateAsync(string name, string? nameEn)
    {
        var request = new CreateCategoryRequest
        {
            Name = name,
            NameEn = nameEn
        };
        var dto = await _apiClient.PostAsync<CategoryDto>("api/categories", request);
        return MapToCategory(dto!);
    }

    /// <inheritdoc />
    public async Task<Category> UpdateAsync(int id, string? name, string? nameEn, bool? isActive)
    {
        var request = new UpdateCategoryRequest
        {
            Name = name,
            NameEn = nameEn,
            IsActive = isActive
        };
        var dto = await _apiClient.PutAsync<CategoryDto>($"api/categories/{id}", request);
        return MapToCategory(dto!);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        await _apiClient.DeleteAsync($"api/categories/{id}");
    }

    private static Category MapToCategory(CategoryDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        NameEn = dto.NameEn,
        IsActive = dto.IsActive,
        CreatedAt = dto.CreatedAt,
        UpdatedAt = dto.UpdatedAt
    };
}
