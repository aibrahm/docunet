namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request to archive a document.
/// </summary>
public record ArchiveDocumentRequest(
    string? Reason,
    int? RetentionPolicyMonths = null  // null = use default 60
);
