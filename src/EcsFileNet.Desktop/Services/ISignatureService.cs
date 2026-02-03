using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service interface for managing document signatures on the desktop client.
/// </summary>
public interface ISignatureService
{
    /// <summary>
    /// Gets all signatures for a document.
    /// </summary>
    Task<IReadOnlyList<DocumentSignatureDto>> GetSignaturesAsync(Guid documentId);

    /// <summary>
    /// Gets a single signature by ID.
    /// </summary>
    Task<DocumentSignatureDto?> GetSignatureAsync(Guid signatureId);

    /// <summary>
    /// Gets the signature summary for a document.
    /// </summary>
    Task<SignatureSummaryDto> GetSignatureSummaryAsync(Guid documentId);

    /// <summary>
    /// Gets pending signatures for the current user.
    /// </summary>
    Task<IReadOnlyList<DocumentSignatureDto>> GetPendingSignaturesForCurrentUserAsync();

    /// <summary>
    /// Creates a signature requirement on a document.
    /// </summary>
    Task<DocumentSignatureDto> CreateSignatureRequirementAsync(Guid documentId, CreateSignatureRequest request);

    /// <summary>
    /// Captures a signature (signs the document).
    /// </summary>
    Task<DocumentSignatureDto> CaptureSignatureAsync(Guid signatureId, CaptureSignatureRequest request);

    /// <summary>
    /// Rejects a signature request.
    /// </summary>
    Task<DocumentSignatureDto> RejectSignatureAsync(Guid signatureId, RejectSignatureRequest request);

    /// <summary>
    /// Reassigns a signature to a different user.
    /// </summary>
    Task<DocumentSignatureDto> ReassignSignatureAsync(Guid signatureId, ReassignSignatureRequest request);

    /// <summary>
    /// Deletes a signature requirement.
    /// </summary>
    Task DeleteSignatureAsync(Guid signatureId);
}
