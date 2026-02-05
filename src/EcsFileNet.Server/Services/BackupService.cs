using System.IO.Compression;
using EcsFileNet.Server.Configuration;
using EcsFileNet.Server.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service for creating and managing backups of database and document files.
/// </summary>
public class BackupService : IBackupService
{
    private readonly EcsFileNetDbContext _dbContext;
    private readonly BackupOptions _backupOptions;
    private readonly StorageOptions _storageOptions;
    private readonly ILogger<BackupService> _logger;

    private const string DatabaseBackupFile = "database.bak";
    private const string FilesBackupFile = "files.zip";
    private const string MetadataFile = "backup.json";

    public BackupService(
        EcsFileNetDbContext dbContext,
        IOptions<BackupOptions> backupOptions,
        IOptions<StorageOptions> storageOptions,
        ILogger<BackupService> logger)
    {
        _dbContext = dbContext;
        _backupOptions = backupOptions.Value;
        _storageOptions = storageOptions.Value;
        _logger = logger;
    }

    public async Task<BackupResult> CreateBackupAsync(bool includeDatabase = true, bool includeFiles = true)
    {
        var backupId = $"backup-{DateTime.UtcNow:yyyyMMdd-HHmmss}";
        var backupPath = GetBackupPath(backupId);

        string? databaseBackupPath = null;
        string? filesBackupPath = null;
        long totalSize = 0;

        try
        {
            // Create backup directory
            Directory.CreateDirectory(backupPath);
            _logger.LogInformation("Creating backup {BackupId} at {BackupPath}", backupId, backupPath);

            // Database backup
            if (includeDatabase && _backupOptions.DatabaseBackupEnabled)
            {
                databaseBackupPath = Path.Combine(backupPath, DatabaseBackupFile);
                await BackupDatabaseAsync(databaseBackupPath);

                if (File.Exists(databaseBackupPath))
                {
                    totalSize += new FileInfo(databaseBackupPath).Length;
                    _logger.LogInformation("Database backup created: {Path}", databaseBackupPath);
                }
            }

            // Files backup
            if (includeFiles && _backupOptions.FileBackupEnabled)
            {
                filesBackupPath = Path.Combine(backupPath, FilesBackupFile);
                await BackupFilesAsync(filesBackupPath);

                if (File.Exists(filesBackupPath))
                {
                    totalSize += new FileInfo(filesBackupPath).Length;
                    _logger.LogInformation("Files backup created: {Path}", filesBackupPath);
                }
            }

            // Write metadata
            var metadata = new BackupMetadata
            {
                BackupId = backupId,
                CreatedAt = DateTime.UtcNow,
                HasDatabase = databaseBackupPath != null && File.Exists(databaseBackupPath),
                HasFiles = filesBackupPath != null && File.Exists(filesBackupPath),
                SizeBytes = totalSize
            };
            await WriteMetadataAsync(backupPath, metadata);

            return new BackupResult(
                backupId,
                databaseBackupPath,
                filesBackupPath,
                metadata.CreatedAt,
                totalSize,
                Success: true,
                ErrorMessage: null
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create backup {BackupId}", backupId);

            // Try to clean up partial backup
            try
            {
                if (Directory.Exists(backupPath))
                    Directory.Delete(backupPath, recursive: true);
            }
            catch { /* ignore cleanup errors */ }

            return new BackupResult(
                backupId,
                DatabaseBackupPath: null,
                FilesBackupPath: null,
                DateTime.UtcNow,
                SizeBytes: 0,
                Success: false,
                ErrorMessage: ex.Message
            );
        }
    }

    public async Task<List<BackupInfo>> ListBackupsAsync()
    {
        var backups = new List<BackupInfo>();
        var backupRoot = GetBackupRootPath();

        if (!Directory.Exists(backupRoot))
            return backups;

        foreach (var dir in Directory.GetDirectories(backupRoot, "backup-*"))
        {
            try
            {
                var metadata = await ReadMetadataAsync(dir);
                if (metadata != null)
                {
                    backups.Add(new BackupInfo(
                        metadata.BackupId,
                        metadata.CreatedAt,
                        metadata.SizeBytes,
                        metadata.HasDatabase,
                        metadata.HasFiles
                    ));
                }
                else
                {
                    // Fallback: infer from directory contents
                    var backupId = Path.GetFileName(dir);
                    var hasDatabase = File.Exists(Path.Combine(dir, DatabaseBackupFile));
                    var hasFiles = File.Exists(Path.Combine(dir, FilesBackupFile));
                    var size = GetDirectorySize(dir);
                    var createdAt = Directory.GetCreationTimeUtc(dir);

                    backups.Add(new BackupInfo(backupId, createdAt, size, hasDatabase, hasFiles));
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to read backup metadata from {Directory}", dir);
            }
        }

        return backups.OrderByDescending(b => b.CreatedAt).ToList();
    }

    public Task<bool> DeleteBackupAsync(string backupId)
    {
        var backupPath = GetBackupPath(backupId);

        if (!Directory.Exists(backupPath))
            return Task.FromResult(false);

        try
        {
            Directory.Delete(backupPath, recursive: true);
            _logger.LogInformation("Deleted backup {BackupId}", backupId);
            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete backup {BackupId}", backupId);
            throw;
        }
    }

    public async Task<int> CleanupOldBackupsAsync()
    {
        var backups = await ListBackupsAsync();
        var cutoffDate = DateTime.UtcNow.AddDays(-_backupOptions.RetentionDays);
        var deletedCount = 0;

        foreach (var backup in backups.Where(b => b.CreatedAt < cutoffDate))
        {
            try
            {
                if (await DeleteBackupAsync(backup.BackupId))
                    deletedCount++;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to delete old backup {BackupId}", backup.BackupId);
            }
        }

        _logger.LogInformation("Cleanup removed {Count} old backups", deletedCount);
        return deletedCount;
    }

    private async Task BackupDatabaseAsync(string backupPath)
    {
        // Get database name from connection string
        var connectionString = _dbContext.Database.GetConnectionString();
        if (string.IsNullOrEmpty(connectionString))
            throw new InvalidOperationException("Database connection string not configured");

        var builder = new SqlConnectionStringBuilder(connectionString);
        var databaseName = builder.InitialCatalog;

        if (string.IsNullOrEmpty(databaseName))
            throw new InvalidOperationException("Database name not found in connection string");

        // Execute BACKUP DATABASE command
        // Note: This requires appropriate SQL Server permissions
        var sql = $@"
            BACKUP DATABASE [{databaseName}]
            TO DISK = @BackupPath
            WITH FORMAT, COMPRESSION, NAME = @BackupName";

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.CommandTimeout = 600; // 10 minutes for large databases
        command.Parameters.AddWithValue("@BackupPath", backupPath);
        command.Parameters.AddWithValue("@BackupName", $"EcsFileNet Backup - {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");

        await command.ExecuteNonQueryAsync();
    }

    private Task BackupFilesAsync(string backupPath)
    {
        var storagePath = GetStoragePath();

        if (!Directory.Exists(storagePath))
        {
            _logger.LogWarning("Storage path does not exist: {StoragePath}", storagePath);
            return Task.CompletedTask;
        }

        // Create ZIP archive of storage folder
        ZipFile.CreateFromDirectory(storagePath, backupPath, CompressionLevel.Optimal, includeBaseDirectory: false);

        return Task.CompletedTask;
    }

    private string GetBackupRootPath()
    {
        var path = _backupOptions.BackupPath;

        // If relative path, make it relative to app directory
        if (!Path.IsPathRooted(path))
            path = Path.Combine(AppContext.BaseDirectory, path);

        return Path.GetFullPath(path);
    }

    private string GetBackupPath(string backupId)
    {
        return Path.Combine(GetBackupRootPath(), backupId);
    }

    private string GetStoragePath()
    {
        var basePath = _storageOptions.BasePath;

        if (string.IsNullOrEmpty(basePath))
            basePath = Path.Combine(AppContext.BaseDirectory, "storage");
        else if (!Path.IsPathRooted(basePath))
            basePath = Path.Combine(AppContext.BaseDirectory, basePath);

        return Path.GetFullPath(basePath);
    }

    private static long GetDirectorySize(string path)
    {
        return Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories)
            .Sum(file => new FileInfo(file).Length);
    }

    private async Task WriteMetadataAsync(string backupPath, BackupMetadata metadata)
    {
        var metadataPath = Path.Combine(backupPath, MetadataFile);
        var json = System.Text.Json.JsonSerializer.Serialize(metadata, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });
        await File.WriteAllTextAsync(metadataPath, json);
    }

    private async Task<BackupMetadata?> ReadMetadataAsync(string backupPath)
    {
        var metadataPath = Path.Combine(backupPath, MetadataFile);

        if (!File.Exists(metadataPath))
            return null;

        var json = await File.ReadAllTextAsync(metadataPath);
        return System.Text.Json.JsonSerializer.Deserialize<BackupMetadata>(json);
    }

    private class BackupMetadata
    {
        public string BackupId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool HasDatabase { get; set; }
        public bool HasFiles { get; set; }
        public long SizeBytes { get; set; }
    }
}
