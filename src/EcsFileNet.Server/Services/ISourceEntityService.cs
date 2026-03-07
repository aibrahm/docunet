using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service interface for SourceEntity CRUD operations.
/// </summary>
public interface ISourceEntityService
{
    Task<IReadOnlyList<SourceEntity>> GetAllAsync();
    Task<IReadOnlyList<SourceEntity>> GetActiveAsync();
    Task<SourceEntity?> GetByIdAsync(int id);
    Task<SourceEntity> CreateAsync(string name);
    Task<SourceEntity> UpdateAsync(int id, string? name, bool? isActive);
    Task DeleteAsync(int id);
}
