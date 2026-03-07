using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service interface for category CRUD operations with soft-delete support.
/// </summary>
public interface ICategoryService
{
    /// <summary>
    /// Gets all categories ordered by name.
    /// </summary>
    Task<IReadOnlyList<Category>> GetAllAsync();

    /// <summary>
    /// Gets all active categories ordered by name.
    /// </summary>
    Task<IReadOnlyList<Category>> GetActiveAsync();

    /// <summary>
    /// Gets a category by ID.
    /// </summary>
    Task<Category?> GetByIdAsync(int id);

    /// <summary>
    /// Creates a new category.
    /// </summary>
    Task<Category> CreateAsync(string name);

    /// <summary>
    /// Updates an existing category. Only non-null fields are updated.
    /// </summary>
    Task<Category> UpdateAsync(int id, string? name, bool? isActive);

    /// <summary>
    /// Soft-deletes a category by setting IsActive to false.
    /// </summary>
    Task DeleteAsync(int id);
}
