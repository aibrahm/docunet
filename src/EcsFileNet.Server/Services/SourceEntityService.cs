using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EcsFileNet.Server.Data;
using EcsFileNet.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service implementation for SourceEntity CRUD operations.
/// </summary>
public class SourceEntityService : ISourceEntityService
{
    private readonly EcsFileNetDbContext _dbContext;

    public SourceEntityService(EcsFileNetDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SourceEntity>> GetAllAsync()
    {
        return await _dbContext.SourceEntities
            .AsNoTracking()
            .OrderBy(e => e.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SourceEntity>> GetActiveAsync()
    {
        return await _dbContext.SourceEntities
            .AsNoTracking()
            .Where(e => e.IsActive)
            .OrderBy(e => e.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<SourceEntity?> GetByIdAsync(int id)
    {
        return await _dbContext.SourceEntities
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    /// <inheritdoc />
    public async Task<SourceEntity> CreateAsync(string name)
    {
        var entity = new SourceEntity
        {
            Name = name,
            IsActive = true
        };

        _dbContext.SourceEntities.Add(entity);
        await _dbContext.SaveChangesAsync();

        return entity;
    }

    /// <inheritdoc />
    public async Task<SourceEntity> UpdateAsync(int id, string? name, bool? isActive)
    {
        var entity = await _dbContext.SourceEntities.FindAsync(id);
        if (entity == null)
        {
            throw new InvalidOperationException($"SourceEntity with ID {id} not found.");
        }

        if (name != null)
            entity.Name = name;

        if (isActive.HasValue)
            entity.IsActive = isActive.Value;

        await _dbContext.SaveChangesAsync();

        return entity;
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        var entity = await _dbContext.SourceEntities.FindAsync(id);
        if (entity == null)
        {
            throw new InvalidOperationException($"SourceEntity with ID {id} not found.");
        }

        entity.IsActive = false;
        await _dbContext.SaveChangesAsync();
    }
}
