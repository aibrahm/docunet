using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// DTO for archived document display (archive-specific view without full document payload).
/// </summary>
public record ArchivedDocumentDto(
    Guid Id,
    string ReferenceNumber,
    string? Barcode,
    string Subject,
    string? Sender,
    string CategoryName,
    string DocumentType,
    DateTime? ArchivedAt,
    string? ArchivedBy,
    string? ArchivedByDisplayName,
    string? ArchiveReason,
    int RetentionPolicyMonths,
    DateTime? RetentionExpiryDate,
    int VersionCount,
    int AttachmentCount,
    int SignatureCount
)
{
    /// <summary>
    /// Maps a Document entity to an ArchivedDocumentDto.
    /// </summary>
    public static ArchivedDocumentDto FromEntity(Document document)
    {
        return new ArchivedDocumentDto(
            Id: document.Id,
            ReferenceNumber: document.ReferenceNumber,
            Barcode: document.Barcode,
            Subject: document.Subject,
            Sender: document.Sender,
            CategoryName: document.Category?.Name ?? string.Empty,
            DocumentType: document.DocumentType.ToString(),
            ArchivedAt: document.ArchivedAt,
            ArchivedBy: document.ArchivedBy,
            ArchivedByDisplayName: document.ArchivedByDisplayName,
            ArchiveReason: document.ArchiveReason,
            RetentionPolicyMonths: document.RetentionPolicyMonths,
            RetentionExpiryDate: document.RetentionExpiryDate,
            VersionCount: document.Versions?.Count ?? 0,
            AttachmentCount: document.Attachments?.Count ?? 0,
            SignatureCount: document.Signatures?.Count ?? 0
        );
    }
}
