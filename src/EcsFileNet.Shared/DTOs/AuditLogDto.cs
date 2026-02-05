using System;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// DTO for audit log entries in API responses.
/// </summary>
public record AuditLogDto
{
    public Guid Id { get; init; }
    public string Action { get; init; } = string.Empty;
    public string EntityType { get; init; } = string.Empty;
    public Guid? EntityId { get; init; }
    public string? EntityDescription { get; init; }
    public string Username { get; init; } = string.Empty;
    public string? UserDisplayName { get; init; }
    public string? IpAddress { get; init; }
    public string? AdditionalData { get; init; }
    public DateTime Timestamp { get; init; }

    /// <summary>
    /// Maps an AuditLog entity to an AuditLogDto.
    /// </summary>
    public static AuditLogDto FromEntity(AuditLog auditLog)
    {
        return new AuditLogDto
        {
            Id = auditLog.Id,
            Action = auditLog.Action.ToString(),
            EntityType = auditLog.EntityType,
            EntityId = auditLog.EntityId,
            EntityDescription = auditLog.EntityDescription,
            Username = auditLog.Username,
            UserDisplayName = auditLog.UserDisplayName,
            IpAddress = auditLog.IpAddress,
            AdditionalData = auditLog.AdditionalData,
            Timestamp = auditLog.Timestamp
        };
    }
}
