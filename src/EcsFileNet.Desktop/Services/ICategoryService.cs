using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Desktop.Models;

namespace EcsFileNet.Desktop.Services;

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
    /// <param name="id">The category ID.</param>
    Task<Category?> GetByIdAsync(int id);

    /// <summary>
    /// Creates a new category.
    /// </summary>
    /// <param name="name">Arabic category name (required).</param>
    /// <param name="nameEn">English category name (optional).</param>
    Task<Category> CreateAsync(string name, string? nameEn);

    /// <summary>
    /// Updates an existing category. Only non-null fields are updated.
    /// </summary>
    /// <param name="id">The category ID.</param>
    /// <param name="name">New Arabic name (optional).</param>
    /// <param name="nameEn">New English name (optional).</param>
    /// <param name="isActive">New active status (optional).</param>
    Task<Category> UpdateAsync(int id, string? name, string? nameEn, bool? isActive);

    /// <summary>
    /// Soft-deletes a category by setting IsActive to false.
    /// Throws if the category has associated documents.
    /// </summary>
    /// <param name="id">The category ID.</param>
    Task DeleteAsync(int id);
}
