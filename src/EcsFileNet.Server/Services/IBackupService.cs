namespace EcsFileNet.Server.Services;

/// <summary>
/// Backup result record returned after creating a backup.
/// </summary>
public record BackupResult(
    string BackupId,
    string? DatabaseBackupPath,
    string? FilesBackupPath,
    DateTime CreatedAt,
    long SizeBytes,
    bool Success,
    string? ErrorMessage
);

/// <summary>
/// Information about an existing backup.
/// </summary>
public record BackupInfo(
    string BackupId,
    DateTime CreatedAt,
    long SizeBytes,
    bool HasDatabase,
    bool HasFiles
);

/// <summary>
/// Service interface for backup operations.
/// </summary>
public interface IBackupService
{
    /// <summary>
    /// Creates a backup of the database and/or files.
    /// </summary>
    /// <param name="includeDatabase">Include database backup</param>
    /// <param name="includeFiles">Include file storage backup</param>
    /// <returns>Backup result with paths and status</returns>
    Task<BackupResult> CreateBackupAsync(bool includeDatabase = true, bool includeFiles = true);

    /// <summary>
    /// Lists all available backups.
    /// </summary>
    /// <returns>List of backup information sorted by date descending</returns>
    Task<List<BackupInfo>> ListBackupsAsync();

    /// <summary>
    /// Deletes a specific backup.
    /// </summary>
    /// <param name="backupId">The backup ID to delete</param>
    /// <returns>True if deleted, false if not found</returns>
    Task<bool> DeleteBackupAsync(string backupId);

    /// <summary>
    /// Removes backups older than the retention period.
    /// </summary>
    /// <returns>Number of backups deleted</returns>
    Task<int> CleanupOldBackupsAsync();
}
