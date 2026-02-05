using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcsFileNet.Server.Services;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// Request body for creating a backup.
/// </summary>
public record CreateBackupRequest(
    bool IncludeDatabase = true,
    bool IncludeFiles = true
);

/// <summary>
/// Response for backup cleanup operation.
/// </summary>
public record CleanupResponse(
    int DeletedCount
);

/// <summary>
/// REST API controller for backup operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BackupController : ControllerBase
{
    private readonly IBackupService _backupService;
    private readonly ILogger<BackupController> _logger;

    public BackupController(
        IBackupService backupService,
        ILogger<BackupController> logger)
    {
        _backupService = backupService;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new backup of database and/or files.
    /// </summary>
    /// <param name="request">Optional request specifying what to include</param>
    /// <returns>Backup result with paths and status</returns>
    [HttpPost]
    [ProducesResponseType(typeof(BackupResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(BackupResult), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BackupResult>> CreateBackup([FromBody] CreateBackupRequest? request = null)
    {
        var includeDatabase = request?.IncludeDatabase ?? true;
        var includeFiles = request?.IncludeFiles ?? true;

        _logger.LogInformation("Creating backup (database: {IncludeDatabase}, files: {IncludeFiles})",
            includeDatabase, includeFiles);

        var result = await _backupService.CreateBackupAsync(includeDatabase, includeFiles);

        if (result.Success)
        {
            return Created($"/api/backup/{result.BackupId}", result);
        }

        return StatusCode(StatusCodes.Status500InternalServerError, result);
    }

    /// <summary>
    /// Lists all available backups.
    /// </summary>
    /// <returns>List of backup information sorted by date descending</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<BackupInfo>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BackupInfo>>> ListBackups()
    {
        var backups = await _backupService.ListBackupsAsync();
        return Ok(backups);
    }

    /// <summary>
    /// Gets a specific backup by ID.
    /// </summary>
    /// <param name="backupId">The backup ID</param>
    /// <returns>Backup information</returns>
    [HttpGet("{backupId}")]
    [ProducesResponseType(typeof(BackupInfo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BackupInfo>> GetBackup(string backupId)
    {
        var backups = await _backupService.ListBackupsAsync();
        var backup = backups.FirstOrDefault(b => b.BackupId == backupId);

        if (backup == null)
            return NotFound($"Backup '{backupId}' not found");

        return Ok(backup);
    }

    /// <summary>
    /// Deletes a specific backup.
    /// </summary>
    /// <param name="backupId">The backup ID to delete</param>
    /// <returns>204 No Content on success</returns>
    [HttpDelete("{backupId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteBackup(string backupId)
    {
        _logger.LogInformation("Deleting backup {BackupId}", backupId);

        var deleted = await _backupService.DeleteBackupAsync(backupId);

        if (!deleted)
            return NotFound($"Backup '{backupId}' not found");

        return NoContent();
    }

    /// <summary>
    /// Cleans up backups older than the retention period.
    /// </summary>
    /// <returns>Number of backups deleted</returns>
    [HttpPost("cleanup")]
    [ProducesResponseType(typeof(CleanupResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CleanupResponse>> CleanupOldBackups()
    {
        _logger.LogInformation("Starting backup cleanup");

        var deletedCount = await _backupService.CleanupOldBackupsAsync();

        return Ok(new CleanupResponse(deletedCount));
    }
}
