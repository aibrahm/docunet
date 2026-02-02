namespace EcsFileNet.Shared.DTOs;

public record WorkflowAssignmentDto(
    Guid Id,
    Guid DocumentId,
    string AssignedToUsername,
    string AssignedToDisplayName,
    string Stage,
    string? AssignmentNotes,
    string AssignedByUsername,
    string AssignedByDisplayName,
    DateTime AssignedAt,
    DateTime? CompletedAt,
    bool IsActive
);
