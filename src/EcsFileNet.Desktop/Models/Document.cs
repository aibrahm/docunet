using System;
using System.Collections.Generic;

namespace EcsFileNet.Desktop.Models;

/// <summary>
/// Status of OCR/text extraction for a document.
/// </summary>
public enum OcrStatus
{
    /// <summary>
    /// Text extraction has not started.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Text extraction is currently in progress.
    /// </summary>
    Processing = 1,

    /// <summary>
    /// Text extraction completed successfully.
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Text extraction failed.
    /// </summary>
    Failed = 3,

    /// <summary>
    /// File type is not supported for text extraction.
    /// </summary>
    NotApplicable = 4
}

/// <summary>
/// Represents a document in the correspondence management system.
/// </summary>
public class Document
{
    /// <summary>
    /// Primary key (GUID for distributed-friendly IDs).
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Unique reference number (format: "XXXX/و" or "XXXX/ع").
    /// </summary>
    public string ReferenceNumber { get; set; } = string.Empty;

    /// <summary>
    /// Document subject/title.
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// OCR-extracted text content for full-text search.
    /// </summary>
    public string? Content { get; set; }

    /// <summary>
    /// Foreign key to Category.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Who sent the document (sender name/organization).
    /// </summary>
    public string? Sender { get; set; }

    /// <summary>
    /// When the document was received.
    /// </summary>
    public DateTime ReceivedDate { get; set; }

    /// <summary>
    /// Current status in the workflow lifecycle.
    /// </summary>
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;

    /// <summary>
    /// Status of OCR/text extraction for this document.
    /// </summary>
    public OcrStatus OcrStatus { get; set; } = OcrStatus.Pending;

    /// <summary>
    /// When the document was created in the system.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Who created the document (username).
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// When the document was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Who last updated the document (username).
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// Parent document ID for reply chains (self-referencing FK).
    /// </summary>
    public Guid? ParentDocumentId { get; set; }

    // Navigation properties

    /// <summary>
    /// The category this document belongs to.
    /// </summary>
    public Category Category { get; set; } = null!;

    /// <summary>
    /// Parent document for reply chains.
    /// </summary>
    public Document? ParentDocument { get; set; }

    /// <summary>
    /// Child documents (replies) to this document.
    /// </summary>
    public ICollection<Document> ChildDocuments { get; set; } = new List<Document>();

    /// <summary>
    /// Version history for this document.
    /// </summary>
    public ICollection<DocumentVersion> Versions { get; set; } = new List<DocumentVersion>();

    /// <summary>
    /// File attachments for this document.
    /// </summary>
    public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();

    /// <summary>
    /// Links where this document is the source (outgoing links).
    /// </summary>
    public ICollection<DocumentLink> OutgoingLinks { get; set; } = new List<DocumentLink>();

    /// <summary>
    /// Links where this document is the target (incoming links).
    /// </summary>
    public ICollection<DocumentLink> IncomingLinks { get; set; } = new List<DocumentLink>();

    /// <summary>
    /// Extracted keywords for this document.
    /// </summary>
    public ICollection<DocumentKeyword> Keywords { get; set; } = new List<DocumentKeyword>();
}
