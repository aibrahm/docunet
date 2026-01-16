using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EcsFileNet.Desktop.Data;

/// <summary>
/// Design-time factory for creating EcsFileNetDbContext instances.
/// Used by EF Core tools (dotnet ef) to create migrations without running the application.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<EcsFileNetDbContext>
{
    public EcsFileNetDbContext CreateDbContext(string[] args)
    {
        // Build configuration from appsettings files
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' not found. " +
                "Please ensure appsettings.Development.json exists with a valid connection string.");
        }

        var optionsBuilder = new DbContextOptionsBuilder<EcsFileNetDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new EcsFileNetDbContext(optionsBuilder.Options);
    }
}
