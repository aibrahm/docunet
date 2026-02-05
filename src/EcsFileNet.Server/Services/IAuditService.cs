using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service for audit trail operations - logging and querying user actions.
/// </summary>
public interface IAuditService
{
    /// <summary>
    /// Logs an auditable action to the audit trail.
    /// </summary>
    /// <param name="action">The type of action performed.</param>
    /// <param name="entityType">The type of entity affected (e.g., "Document", "Attachment").</param>
    /// <param name="entityId">The ID of the affected entity (null for actions like search).</param>
    /// <param name="entityDescription">Human-readable description of the entity.</param>
    /// <param name="username">Username of the person who performed the action.</param>
    /// <param name="userDisplayName">Display name of the person (optional).</param>
    /// <param name="ipAddress">Client IP address (optional).</param>
    /// <param name="userAgent">Client user agent string (optional).</param>
    /// <param name="additionalData">Additional context data to serialize as JSON (optional).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task LogAsync(
        AuditAction action,
        string entityType,
        Guid? entityId,
        string? entityDescription,
        string username,
        string? userDisplayName = null,
        string? ipAddress = null,
        string? userAgent = null,
        object? additionalData = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets audit log entries for a specific entity.
    /// </summary>
    /// <param name="entityType">The type of entity.</param>
    /// <param name="entityId">The ID of the entity.</param>
    /// <param name="limit">Maximum number of entries to return.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of audit log entries, ordered by timestamp descending.</returns>
    Task<List<AuditLog>> GetByEntityAsync(
        string entityType,
        Guid entityId,
        int limit = 100,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets audit log entries for a specific user.
    /// </summary>
    /// <param name="username">The username to query.</param>
    /// <param name="from">Optional start date filter.</param>
    /// <param name="to">Optional end date filter.</param>
    /// <param name="limit">Maximum number of entries to return.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of audit log entries, ordered by timestamp descending.</returns>
    Task<List<AuditLog>> GetByUserAsync(
        string username,
        DateTime? from = null,
        DateTime? to = null,
        int limit = 100,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the most recent audit log entries, optionally filtered by action type.
    /// </summary>
    /// <param name="limit">Maximum number of entries to return.</param>
    /// <param name="action">Optional action type filter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of audit log entries, ordered by timestamp descending.</returns>
    Task<List<AuditLog>> GetRecentAsync(
        int limit = 100,
        AuditAction? action = null,
        CancellationToken cancellationToken = default);
}
