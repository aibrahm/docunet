using System;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Records an auditable action in the document management system.
/// Provides a comprehensive audit trail for compliance and forensics.
/// </summary>
public class AuditLog
{
    /// <summary>
    /// Primary key (GUID for distributed-friendly IDs).
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The type of action that was performed.
    /// </summary>
    public AuditAction Action { get; set; }

    /// <summary>
    /// The type of entity affected (e.g., "Document", "Attachment", "Workflow").
    /// </summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>
    /// The ID of the affected entity (null for actions like search or login).
    /// </summary>
    public Guid? EntityId { get; set; }

    /// <summary>
    /// Human-readable description of the entity (e.g., document subject, filename).
    /// Stored for audit trail readability even if entity is deleted.
    /// </summary>
    public string? EntityDescription { get; set; }

    /// <summary>
    /// Username of the person who performed the action.
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Display name of the person who performed the action.
    /// Stored for audit trail readability.
    /// </summary>
    public string? UserDisplayName { get; set; }

    /// <summary>
    /// IP address of the client that performed the action.
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// User agent string of the client that performed the action.
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// Additional context data serialized as JSON (e.g., search query, old/new values).
    /// </summary>
    public string? AdditionalData { get; set; }

    /// <summary>
    /// When the action occurred (UTC).
    /// </summary>
    public DateTime Timestamp { get; set; }
}
