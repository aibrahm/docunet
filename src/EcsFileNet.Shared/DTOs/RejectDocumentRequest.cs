using System.ComponentModel.DataAnnotations;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for rejecting an outgoing document. Rejection must include a reason.
/// </summary>
public record RejectDocumentRequest
{
    /// <summary>
    /// Required reason for rejection.
    /// </summary>
    [Required, MaxLength(1000)]
    public required string Comment { get; init; }
}
