using EcsFileNet.Server.Data;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service implementation for document signature operations.
/// </summary>
public class SignatureService : ISignatureService
{
    private readonly EcsFileNetDbContext _context;

    public SignatureService(EcsFileNetDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentSignatureDto>> GetSignaturesAsync(Guid documentId)
    {
        var signatures = await _context.DocumentSignatures
            .Where(s => s.DocumentId == documentId)
            .OrderBy(s => s.OrderIndex)
            .ToListAsync();

        return signatures.Select(ToDto).ToList();
    }

    /// <inheritdoc />
    public async Task<DocumentSignatureDto?> GetSignatureAsync(Guid signatureId)
    {
        var signature = await _context.DocumentSignatures.FindAsync(signatureId);
        return signature != null ? ToDto(signature) : null;
    }

    /// <inheritdoc />
    public async Task<SignatureSummaryDto> GetSignatureSummaryAsync(Guid documentId)
    {
        var signatures = await _context.DocumentSignatures
            .Where(s => s.DocumentId == documentId)
            .OrderBy(s => s.OrderIndex)
            .ToListAsync();

        var pending = signatures.Count(s => s.Status == SignatureStatus.Pending);
        var signed = signatures.Count(s => s.Status == SignatureStatus.Signed);
        var rejected = signatures.Count(s => s.Status == SignatureStatus.Rejected);

        var nextPending = signatures.FirstOrDefault(s => s.Status == SignatureStatus.Pending);

        return new SignatureSummaryDto(
            documentId,
            signatures.Count,
            pending,
            signed,
            rejected,
            pending == 0 && rejected == 0 && signatures.Count > 0,
            nextPending != null ? ToDto(nextPending) : null
        );
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentSignatureDto>> GetPendingSignaturesForUserAsync(string username)
    {
        var signatures = await _context.DocumentSignatures
            .Where(s => s.AssignedToUsername == username && s.Status == SignatureStatus.Pending)
            .OrderBy(s => s.CreatedAt)
            .ToListAsync();

        return signatures.Select(ToDto).ToList();
    }

    /// <inheritdoc />
    public async Task<DocumentSignatureDto> CreateSignatureRequirementAsync(
        Guid documentId,
        CreateSignatureRequest request,
        string createdBy,
        string createdByDisplayName)
    {
        // Validate document exists
        var documentExists = await _context.Documents.AnyAsync(d => d.Id == documentId);
        if (!documentExists)
        {
            throw new InvalidOperationException("Document not found");
        }

        // Parse role
        if (!Enum.TryParse<SignatureRole>(request.RequiredRole, out var role))
        {
            throw new ArgumentException($"Invalid signature role: {request.RequiredRole}");
        }

        var signature = new DocumentSignature
        {
            Id = Guid.NewGuid(),
            DocumentId = documentId,
            RequiredRole = role,
            OrderIndex = request.OrderIndex,
            PageNumber = request.PageNumber,
            X = request.X,
            Y = request.Y,
            Width = request.Width,
            Height = request.Height,
            AssignedToUsername = request.AssignedToUsername,
            AssignedToDisplayName = request.AssignedToDisplayName,
            AssignmentNotes = request.AssignmentNotes,
            Status = SignatureStatus.Pending,
            CreatedBy = createdBy,
            CreatedByDisplayName = createdByDisplayName,
            CreatedAt = DateTime.UtcNow
        };

        _context.DocumentSignatures.Add(signature);
        await _context.SaveChangesAsync();

        return ToDto(signature);
    }

    /// <inheritdoc />
    public async Task<DocumentSignatureDto> CaptureSignatureAsync(
        Guid signatureId,
        CaptureSignatureRequest request,
        string signedBy)
    {
        var signature = await _context.DocumentSignatures.FindAsync(signatureId)
            ?? throw new InvalidOperationException("Signature not found");

        if (signature.Status != SignatureStatus.Pending)
        {
            throw new InvalidOperationException("Signature is not pending");
        }

        signature.SignatureImage = request.SignatureImage;
        signature.SignerName = request.SignerName;
        signature.SignerEmail = request.SignerEmail;
        signature.SignerPhone = request.SignerPhone;
        signature.SignerNotes = request.SignerNotes;
        signature.SignedAt = DateTime.UtcNow;
        signature.Status = SignatureStatus.Signed;
        signature.UpdatedBy = signedBy;
        signature.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return ToDto(signature);
    }

    /// <inheritdoc />
    public async Task<DocumentSignatureDto> RejectSignatureAsync(
        Guid signatureId,
        RejectSignatureRequest request,
        string rejectedBy)
    {
        var signature = await _context.DocumentSignatures.FindAsync(signatureId)
            ?? throw new InvalidOperationException("Signature not found");

        if (signature.Status != SignatureStatus.Pending)
        {
            throw new InvalidOperationException("Signature is not pending");
        }

        signature.RejectionReason = request.RejectionReason;
        signature.RejectedAt = DateTime.UtcNow;
        signature.Status = SignatureStatus.Rejected;
        signature.UpdatedBy = rejectedBy;
        signature.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return ToDto(signature);
    }

    /// <inheritdoc />
    public async Task<DocumentSignatureDto> ReassignSignatureAsync(
        Guid signatureId,
        ReassignSignatureRequest request,
        string reassignedBy)
    {
        var signature = await _context.DocumentSignatures.FindAsync(signatureId)
            ?? throw new InvalidOperationException("Signature not found");

        if (signature.Status != SignatureStatus.Pending)
        {
            throw new InvalidOperationException("Can only reassign pending signatures");
        }

        signature.AssignedToUsername = request.AssignedToUsername;
        signature.AssignedToDisplayName = request.AssignedToDisplayName;
        signature.AssignmentNotes = request.AssignmentNotes;
        signature.UpdatedBy = reassignedBy;
        signature.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return ToDto(signature);
    }

    /// <inheritdoc />
    public async Task DeleteSignatureAsync(Guid signatureId)
    {
        var signature = await _context.DocumentSignatures.FindAsync(signatureId)
            ?? throw new InvalidOperationException("Signature not found");

        if (signature.Status == SignatureStatus.Signed)
        {
            throw new InvalidOperationException("Cannot delete a signed signature");
        }

        _context.DocumentSignatures.Remove(signature);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc />
    public bool CanUserSign(DocumentSignatureDto signature, string username)
    {
        // User can sign if assigned to them and status is pending
        return signature.AssignedToUsername == username &&
               signature.Status == nameof(SignatureStatus.Pending);
    }

    /// <summary>
    /// Converts a DocumentSignature entity to a DTO.
    /// </summary>
    private static DocumentSignatureDto ToDto(DocumentSignature s) => new(
        s.Id,
        s.DocumentId,
        s.RequiredRole.ToString(),
        s.OrderIndex,
        s.PageNumber,
        s.X,
        s.Y,
        s.Width,
        s.Height,
        s.AssignedToUsername,
        s.AssignedToDisplayName,
        s.AssignmentNotes,
        s.Status.ToString(),
        s.SignatureImage,
        s.SignedAt,
        s.SignerName,
        s.SignerEmail,
        s.SignerPhone,
        s.SignerNotes,
        s.RejectionReason,
        s.RejectedAt,
        s.CreatedBy,
        s.CreatedByDisplayName,
        s.CreatedAt
    );
}
