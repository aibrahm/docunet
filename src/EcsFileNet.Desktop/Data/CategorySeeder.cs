using System.Threading.Tasks;
using EcsFileNet.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace EcsFileNet.Desktop.Data;

/// <summary>
/// Seeds default document categories on first run.
/// </summary>
public static class CategorySeeder
{
    /// <summary>
    /// Seeds default categories if none exist.
    /// </summary>
    /// <param name="context">The database context.</param>
    public static async Task SeedAsync(EcsFileNetDbContext context)
    {
        // Check if categories already exist
        if (await context.Categories.AnyAsync())
        {
            return; // Already seeded
        }

        var categories = new[]
        {
            new Category { Name = "الوزارات", NameEn = "Ministries", IsActive = true },
            new Category { Name = "رئيس مجلس الوزراء", NameEn = "Prime Minister", IsActive = true },
            new Category { Name = "جهات تابعة", NameEn = "Government Entities", IsActive = true },
            new Category { Name = "بريد من الخارج", NameEn = "External Mail", IsActive = true },
            new Category { Name = "بريد صادر", NameEn = "Outgoing Mail", IsActive = true },
            new Category { Name = "أخرى", NameEn = "Other", IsActive = true }
        };

        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();
    }
}
