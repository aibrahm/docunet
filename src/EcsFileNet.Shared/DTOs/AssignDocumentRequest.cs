namespace EcsFileNet.Shared.DTOs;

public record AssignDocumentRequest(
    string AssignedToUsername,
    string AssignedToDisplayName,
    string? AssignmentNotes = null
);
