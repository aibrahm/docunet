namespace EcsFileNet.Shared.Models;

/// <summary>
/// Represents a signature requirement and captured signature on a document.
/// </summary>
public class DocumentSignature
{
    /// <summary>
    /// Primary key.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to the document requiring the signature.
    /// </summary>
    public Guid DocumentId { get; set; }

    // === Signature Requirement ===

    /// <summary>
    /// The role required to sign (Officer, DepartmentHead, DirectorGeneral, Minister).
    /// </summary>
    public SignatureRole RequiredRole { get; set; }

    /// <summary>
    /// Signing order (1st signer, 2nd signer, etc.). Used for sequential signing workflows.
    /// </summary>
    public int OrderIndex { get; set; }

    // === Placement (similar to DocumentAnnotation) ===

    /// <summary>
    /// Page number for signature placement. Null means sign on all pages.
    /// </summary>
    public int? PageNumber { get; set; }

    /// <summary>
    /// X coordinate for signature placement (72 DPI units). Null means floating (no fixed position).
    /// </summary>
    public double? X { get; set; }

    /// <summary>
    /// Y coordinate for signature placement (72 DPI units). Null means floating (no fixed position).
    /// </summary>
    public double? Y { get; set; }

    /// <summary>
    /// Width of the signature box in 72 DPI units.
    /// </summary>
    public double Width { get; set; } = 200;

    /// <summary>
    /// Height of the signature box in 72 DPI units.
    /// </summary>
    public double Height { get; set; } = 80;

    // === Assignment (similar to WorkflowAssignment) ===

    /// <summary>
    /// Username of the person assigned to sign.
    /// </summary>
    public string? AssignedToUsername { get; set; }

    /// <summary>
    /// Display name of the person assigned to sign.
    /// </summary>
    public string? AssignedToDisplayName { get; set; }

    /// <summary>
    /// Notes or instructions for the signer.
    /// </summary>
    public string? AssignmentNotes { get; set; }

    // === Status ===

    /// <summary>
    /// Current status of the signature request.
    /// </summary>
    public SignatureStatus Status { get; set; } = SignatureStatus.Pending;

    // === Captured Signature Data ===

    /// <summary>
    /// PNG image of the drawn signature.
    /// </summary>
    public byte[]? SignatureImage { get; set; }

    /// <summary>
    /// When the signature was captured.
    /// </summary>
    public DateTime? SignedAt { get; set; }

    /// <summary>
    /// Name as entered/confirmed at signing time.
    /// </summary>
    public string? SignerName { get; set; }

    /// <summary>
    /// Signer's email at signing time.
    /// </summary>
    public string? SignerEmail { get; set; }

    /// <summary>
    /// Signer's phone number at signing time.
    /// </summary>
    public string? SignerPhone { get; set; }

    /// <summary>
    /// Notes or comments added by the signer.
    /// </summary>
    public string? SignerNotes { get; set; }

    // === Rejection ===

    /// <summary>
    /// Reason provided when the signer declined to sign.
    /// </summary>
    public string? RejectionReason { get; set; }

    /// <summary>
    /// When the signature was rejected.
    /// </summary>
    public DateTime? RejectedAt { get; set; }

    // === Audit ===

    /// <summary>
    /// Username of who created the signature requirement.
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Display name of who created the signature requirement.
    /// </summary>
    public string CreatedByDisplayName { get; set; } = string.Empty;

    /// <summary>
    /// When the signature requirement was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Username of who last updated the signature.
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// When the signature was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    // === Navigation ===

    /// <summary>
    /// The document this signature belongs to.
    /// </summary>
    public Document Document { get; set; } = null!;
}
