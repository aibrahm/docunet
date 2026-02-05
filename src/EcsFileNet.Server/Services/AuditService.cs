using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using EcsFileNet.Server.Data;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service for audit trail operations - logging and querying user actions.
/// </summary>
public class AuditService : IAuditService
{
    private readonly EcsFileNetDbContext _context;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public AuditService(EcsFileNetDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(
        AuditAction action,
        string entityType,
        Guid? entityId,
        string? entityDescription,
        string username,
        string? userDisplayName = null,
        string? ipAddress = null,
        string? userAgent = null,
        object? additionalData = null,
        CancellationToken cancellationToken = default)
    {
        var auditLog = new AuditLog
        {
            Id = Guid.NewGuid(),
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            EntityDescription = entityDescription,
            Username = username,
            UserDisplayName = userDisplayName,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            AdditionalData = additionalData != null
                ? JsonSerializer.Serialize(additionalData, _jsonOptions)
                : null,
            Timestamp = DateTime.UtcNow
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<AuditLog>> GetByEntityAsync(
        string entityType,
        Guid entityId,
        int limit = 100,
        CancellationToken cancellationToken = default)
    {
        return await _context.AuditLogs
            .Where(a => a.EntityType == entityType && a.EntityId == entityId)
            .OrderByDescending(a => a.Timestamp)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<AuditLog>> GetByUserAsync(
        string username,
        DateTime? from = null,
        DateTime? to = null,
        int limit = 100,
        CancellationToken cancellationToken = default)
    {
        var query = _context.AuditLogs
            .Where(a => a.Username == username);

        if (from.HasValue)
        {
            query = query.Where(a => a.Timestamp >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(a => a.Timestamp <= to.Value);
        }

        return await query
            .OrderByDescending(a => a.Timestamp)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<AuditLog>> GetRecentAsync(
        int limit = 100,
        AuditAction? action = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.AuditLogs.AsQueryable();

        if (action.HasValue)
        {
            query = query.Where(a => a.Action == action.Value);
        }

        return await query
            .OrderByDescending(a => a.Timestamp)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }
}
