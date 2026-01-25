using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for updating an existing document.
/// Only non-null fields will be updated.
/// </summary>
public record UpdateDocumentRequest
{
    /// <summary>
    /// New subject (optional).
    /// </summary>
    public string? Subject { get; init; }

    /// <summary>
    /// New sender (optional).
    /// </summary>
    public string? Sender { get; init; }

    /// <summary>
    /// New category ID (optional).
    /// </summary>
    public int? CategoryId { get; init; }

    /// <summary>
    /// New status (optional).
    /// </summary>
    public DocumentStatus? Status { get; init; }
}
