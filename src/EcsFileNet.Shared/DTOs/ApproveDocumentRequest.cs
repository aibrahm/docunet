using System.ComponentModel.DataAnnotations;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for approving an outgoing document.
/// </summary>
public record ApproveDocumentRequest
{
    /// <summary>
    /// Optional comment from the admin when approving.
    /// </summary>
    [MaxLength(1000)]
    public string? Comment { get; init; }
}
