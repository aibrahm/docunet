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
            .OrderBy(e => e.DisplayOrder)
            .ThenBy(e => e.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SourceEntity>> GetActiveAsync()
    {
        return await _dbContext.SourceEntities
            .AsNoTracking()
            .Where(e => e.IsActive)
            .OrderBy(e => e.DisplayOrder)
            .ThenBy(e => e.Name)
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
    public async Task<SourceEntity> CreateAsync(string name, string? nameEn, string? code, int displayOrder)
    {
        var now = DateTime.UtcNow;

        var entity = new SourceEntity
        {
            Name = name,
            NameEn = nameEn,
            Code = code,
            DisplayOrder = displayOrder,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.SourceEntities.Add(entity);
        await _dbContext.SaveChangesAsync();

        return entity;
    }

    /// <inheritdoc />
    public async Task<SourceEntity> UpdateAsync(int id, string? name, string? nameEn, string? code, bool? isActive, int? displayOrder)
    {
        var entity = await _dbContext.SourceEntities.FindAsync(id);
        if (entity == null)
        {
            throw new InvalidOperationException($"SourceEntity with ID {id} not found.");
        }

        // Update only non-null fields
        if (name != null)
        {
            entity.Name = name;
        }

        if (nameEn != null)
        {
            entity.NameEn = nameEn;
        }

        if (code != null)
        {
            entity.Code = code;
        }

        if (isActive.HasValue)
        {
            entity.IsActive = isActive.Value;
        }

        if (displayOrder.HasValue)
        {
            entity.DisplayOrder = displayOrder.Value;
        }

        entity.UpdatedAt = DateTime.UtcNow;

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

        // Soft delete - set IsActive to false
        entity.IsActive = false;
        entity.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
    }
}
