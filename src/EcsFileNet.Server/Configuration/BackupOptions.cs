namespace EcsFileNet.Server.Configuration;

/// <summary>
/// Configuration options for backup operations.
/// Binds to the "Backup" section in appsettings.json.
/// </summary>
public class BackupOptions
{
    /// <summary>
    /// Path where backup files are stored.
    /// </summary>
    public string BackupPath { get; set; } = "./backups";

    /// <summary>
    /// Number of days to retain backups before cleanup.
    /// </summary>
    public int RetentionDays { get; set; } = 30;

    /// <summary>
    /// Whether database backups are enabled.
    /// </summary>
    public bool DatabaseBackupEnabled { get; set; } = true;

    /// <summary>
    /// Whether file backups are enabled.
    /// </summary>
    public bool FileBackupEnabled { get; set; } = true;
}
