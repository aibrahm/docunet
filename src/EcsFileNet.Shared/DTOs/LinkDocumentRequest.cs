using System;
using System.ComponentModel.DataAnnotations;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for linking one document to another (Response To or Reference).
/// </summary>
public class LinkDocumentRequest
{
    [Required]
    public Guid TargetDocumentId { get; set; }
}
