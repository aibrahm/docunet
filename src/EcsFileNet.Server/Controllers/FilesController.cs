using System;
using System.Security.Claims;
using System.Threading.Tasks;
using EcsFileNet.Server.Data;
using EcsFileNet.Server.Services;
using EcsFileNet.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// REST API controller for secure file downloads.
/// Files are served through the API, not directly from disk.
/// This is critical for security: files are not accessible via network share.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FilesController : ControllerBase
{
    private readonly IFileStorageService _fileStorageService;
    private readonly EcsFileNetDbContext _dbContext;
    private readonly IAuditService _auditService;

    public FilesController(
        IFileStorageService fileStorageService,
        EcsFileNetDbContext dbContext,
        IAuditService auditService)
    {
        _fileStorageService = fileStorageService;
        _dbContext = dbContext;
        _auditService = auditService;
    }

    /// <summary>
    /// Downloads a document version file.
    /// </summary>
    /// <param name="versionId">The document version ID.</param>
    /// <returns>The file content.</returns>
    [HttpGet("versions/{versionId:guid}")]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadVersion(Guid versionId)
    {
        var version = await _dbContext.DocumentVersions
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == versionId);

        if (version == null)
        {
            return NotFound();
        }

        try
        {
            var stream = await _fileStorageService.GetFileAsync(version.FilePath);

            // Fire-and-forget audit log
            var (username, displayName, ip, userAgent) = GetUserContext();
            _ = _auditService.LogAsync(
                AuditAction.AttachmentViewed,
                "DocumentVersion",
                version.Id,
                version.OriginalFileName,
                username,
                displayName,
                ip,
                userAgent,
                new { DocumentId = version.DocumentId, VersionNumber = version.VersionNumber });

            return File(stream, version.MimeType ?? "application/octet-stream", version.OriginalFileName);
        }
        catch (System.IO.FileNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Downloads an attachment file.
    /// </summary>
    /// <param name="attachmentId">The attachment ID.</param>
    /// <returns>The file content.</returns>
    [HttpGet("attachments/{attachmentId:guid}")]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadAttachment(Guid attachmentId)
    {
        var attachment = await _dbContext.Attachments
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == attachmentId);

        if (attachment == null)
        {
            return NotFound();
        }

        try
        {
            var stream = await _fileStorageService.GetFileAsync(attachment.FilePath);

            // Fire-and-forget audit log
            var (username, displayName, ip, userAgent) = GetUserContext();
            _ = _auditService.LogAsync(
                AuditAction.AttachmentViewed,
                "Attachment",
                attachment.Id,
                attachment.OriginalFileName,
                username,
                displayName,
                ip,
                userAgent,
                new { DocumentId = attachment.DocumentId });

            return File(stream, attachment.MimeType ?? "application/octet-stream", attachment.OriginalFileName);
        }
        catch (System.IO.FileNotFoundException)
        {
            return NotFound();
        }
    }

    private (string Username, string? DisplayName, string? Ip, string? UserAgent) GetUserContext()
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value
            ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? "unknown";
        var displayName = User.FindFirst("display_name")?.Value
            ?? User.FindFirst(ClaimTypes.GivenName)?.Value;
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.ToString();
        return (username, displayName, ip, userAgent);
    }
}
