using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EcsFileNet.Desktop.Data;
using EcsFileNet.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service implementation for category CRUD operations with soft-delete support.
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly EcsFileNetDbContext _dbContext;

    public CategoryService(EcsFileNetDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Category>> GetAllAsync()
    {
        return await _dbContext.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Category>> GetActiveAsync()
    {
        return await _dbContext.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _dbContext.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    /// <inheritdoc />
    public async Task<Category> CreateAsync(string name, string? nameEn)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Category name is required.", nameof(name));
        }

        var now = DateTime.UtcNow;

        var category = new Category
        {
            Name = name,
            NameEn = nameEn,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.Categories.Add(category);
        await _dbContext.SaveChangesAsync();

        return category;
    }

    /// <inheritdoc />
    public async Task<Category> UpdateAsync(int id, string? name, string? nameEn, bool? isActive)
    {
        var category = await _dbContext.Categories.FindAsync(id);
        if (category == null)
        {
            throw new InvalidOperationException($"Category with ID {id} not found.");
        }

        // Update only non-null fields
        if (name != null)
        {
            category.Name = name;
        }

        if (nameEn != null)
        {
            category.NameEn = nameEn;
        }

        if (isActive.HasValue)
        {
            category.IsActive = isActive.Value;
        }

        category.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();

        return category;
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        var category = await _dbContext.Categories.FindAsync(id);
        if (category == null)
        {
            throw new InvalidOperationException($"Category with ID {id} not found.");
        }

        // Check if any documents use this category
        var hasDocuments = await _dbContext.Documents.AnyAsync(d => d.CategoryId == id);
        if (hasDocuments)
        {
            throw new InvalidOperationException($"Cannot delete category '{category.Name}' because it has associated documents. Deactivate it instead.");
        }

        // Soft-delete by setting IsActive to false
        category.IsActive = false;
        category.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
    }
}
