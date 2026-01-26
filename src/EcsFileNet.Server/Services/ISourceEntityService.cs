using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service interface for SourceEntity CRUD operations.
/// </summary>
public interface ISourceEntityService
{
    /// <summary>
    /// Gets all source entities ordered by DisplayOrder, then Name.
    /// </summary>
    Task<IReadOnlyList<SourceEntity>> GetAllAsync();

    /// <summary>
    /// Gets only active source entities ordered by DisplayOrder, then Name.
    /// </summary>
    Task<IReadOnlyList<SourceEntity>> GetActiveAsync();

    /// <summary>
    /// Gets a source entity by ID.
    /// </summary>
    /// <param name="id">The source entity ID.</param>
    Task<SourceEntity?> GetByIdAsync(int id);

    /// <summary>
    /// Creates a new source entity.
    /// </summary>
    /// <param name="name">Arabic name (required).</param>
    /// <param name="nameEn">English name (optional).</param>
    /// <param name="code">Short code/abbreviation (optional).</param>
    /// <param name="displayOrder">Display order for sorting.</param>
    Task<SourceEntity> CreateAsync(string name, string? nameEn, string? code, int displayOrder);

    /// <summary>
    /// Updates an existing source entity.
    /// </summary>
    /// <param name="id">The source entity ID.</param>
    /// <param name="name">New Arabic name (optional).</param>
    /// <param name="nameEn">New English name (optional).</param>
    /// <param name="code">New code (optional).</param>
    /// <param name="isActive">New active status (optional).</param>
    /// <param name="displayOrder">New display order (optional).</param>
    Task<SourceEntity> UpdateAsync(int id, string? name, string? nameEn, string? code, bool? isActive, int? displayOrder);

    /// <summary>
    /// Soft deletes a source entity (sets IsActive = false).
    /// </summary>
    /// <param name="id">The source entity ID.</param>
    Task DeleteAsync(int id);
}
