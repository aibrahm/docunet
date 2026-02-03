namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Main signature DTO returned from all endpoints.
/// </summary>
public record DocumentSignatureDto(
    Guid Id,
    Guid DocumentId,
    string RequiredRole,
    int OrderIndex,
    int? PageNumber,
    double? X,
    double? Y,
    double Width,
    double Height,
    string? AssignedToUsername,
    string? AssignedToDisplayName,
    string? AssignmentNotes,
    string Status,
    byte[]? SignatureImage,
    DateTime? SignedAt,
    string? SignerName,
    string? SignerEmail,
    string? SignerPhone,
    string? SignerNotes,
    string? RejectionReason,
    DateTime? RejectedAt,
    string CreatedBy,
    string CreatedByDisplayName,
    DateTime CreatedAt
);

/// <summary>
/// Request to create a signature requirement.
/// </summary>
public record CreateSignatureRequest(
    string RequiredRole,
    int OrderIndex,
    int? PageNumber,
    double? X,
    double? Y,
    double Width,
    double Height,
    string? AssignedToUsername,
    string? AssignedToDisplayName,
    string? AssignmentNotes
);

/// <summary>
/// Request to capture a signature (sign the document).
/// </summary>
public record CaptureSignatureRequest(
    byte[] SignatureImage,
    string SignerName,
    string? SignerEmail,
    string? SignerPhone,
    string? SignerNotes
);

/// <summary>
/// Request to reject a signature.
/// </summary>
public record RejectSignatureRequest(
    string RejectionReason
);

/// <summary>
/// Request to reassign a signature to a different user.
/// </summary>
public record ReassignSignatureRequest(
    string AssignedToUsername,
    string AssignedToDisplayName,
    string? AssignmentNotes
);

/// <summary>
/// Summary for document signature status.
/// </summary>
public record SignatureSummaryDto(
    Guid DocumentId,
    int TotalRequired,
    int Pending,
    int Signed,
    int Rejected,
    bool IsFullySigned,
    DocumentSignatureDto? NextPendingSignature
);
