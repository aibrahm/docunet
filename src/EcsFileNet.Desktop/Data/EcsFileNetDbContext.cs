using Microsoft.EntityFrameworkCore;

namespace EcsFileNet.Desktop.Data;

/// <summary>
/// Entity Framework Core database context for the ECS FileNet document management system.
/// </summary>
public class EcsFileNetDbContext : DbContext
{
    public EcsFileNetDbContext(DbContextOptions<EcsFileNetDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure SQL Server-specific settings
        // Use Arabic_CI_AS collation for proper Arabic text handling
        // This will be applied to string columns in entity configurations
    }
}
