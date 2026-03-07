using System;

namespace EcsFileNet.Shared.Models;

/// <summary>
/// Represents a reference link between two documents (source references target).
/// </summary>
public class DocumentReference
{
    public int Id { get; set; }

    public Guid SourceDocumentId { get; set; }

    public Guid TargetDocumentId { get; set; }

    // Navigation properties

    public Document SourceDocument { get; set; } = null!;

    public Document TargetDocument { get; set; } = null!;
}
