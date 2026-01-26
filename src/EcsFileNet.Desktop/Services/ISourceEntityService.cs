using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service interface for source entity lookup operations.
/// </summary>
public interface ISourceEntityService
{
    /// <summary>
    /// Gets all source entities.
    /// </summary>
    Task<IReadOnlyList<SourceEntity>> GetAllAsync();

    /// <summary>
    /// Gets only active source entities for selection.
    /// </summary>
    Task<IReadOnlyList<SourceEntity>> GetActiveAsync();

    /// <summary>
    /// Gets a source entity by ID.
    /// </summary>
    Task<SourceEntity?> GetByIdAsync(int id);
}
