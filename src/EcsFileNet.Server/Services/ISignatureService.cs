using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service interface for document signature operations.
/// </summary>
public interface ISignatureService
{
    // === Query Operations ===

    /// <summary>
    /// Gets all signatures for a document ordered by OrderIndex.
    /// </summary>
    Task<IReadOnlyList<DocumentSignatureDto>> GetSignaturesAsync(Guid documentId);

    /// <summary>
    /// Gets a single signature by ID.
    /// </summary>
    Task<DocumentSignatureDto?> GetSignatureAsync(Guid signatureId);

    /// <summary>
    /// Gets a summary of signature status for a document.
    /// </summary>
    Task<SignatureSummaryDto> GetSignatureSummaryAsync(Guid documentId);

    /// <summary>
    /// Gets all pending signatures assigned to a specific user.
    /// </summary>
    Task<IReadOnlyList<DocumentSignatureDto>> GetPendingSignaturesForUserAsync(string username);

    // === Create/Update Operations ===

    /// <summary>
    /// Creates a new signature requirement on a document.
    /// </summary>
    Task<DocumentSignatureDto> CreateSignatureRequirementAsync(
        Guid documentId,
        CreateSignatureRequest request,
        string createdBy,
        string createdByDisplayName);

    /// <summary>
    /// Captures a signature (signs the document).
    /// </summary>
    Task<DocumentSignatureDto> CaptureSignatureAsync(
        Guid signatureId,
        CaptureSignatureRequest request,
        string signedBy);

    /// <summary>
    /// Rejects a signature request.
    /// </summary>
    Task<DocumentSignatureDto> RejectSignatureAsync(
        Guid signatureId,
        RejectSignatureRequest request,
        string rejectedBy);

    /// <summary>
    /// Reassigns a signature to a different user.
    /// </summary>
    Task<DocumentSignatureDto> ReassignSignatureAsync(
        Guid signatureId,
        ReassignSignatureRequest request,
        string reassignedBy);

    // === Delete Operation ===

    /// <summary>
    /// Deletes a signature requirement. Cannot delete signed signatures.
    /// </summary>
    Task DeleteSignatureAsync(Guid signatureId);

    // === Validation ===

    /// <summary>
    /// Checks if a user can sign a specific signature.
    /// </summary>
    bool CanUserSign(DocumentSignatureDto signature, string username);
}
