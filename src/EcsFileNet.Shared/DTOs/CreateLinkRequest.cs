using System;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for creating a document link via API.
/// </summary>
public record CreateLinkRequest
{
    /// <summary>
    /// The source document ID.
    /// </summary>
    public required Guid SourceId { get; init; }

    /// <summary>
    /// The target document ID.
    /// </summary>
    public required Guid TargetId { get; init; }

    /// <summary>
    /// The type of link.
    /// </summary>
    public required LinkType LinkType { get; init; }
}
