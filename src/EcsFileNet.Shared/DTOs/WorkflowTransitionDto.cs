namespace EcsFileNet.Shared.DTOs;

public record WorkflowTransitionDto(
    Guid Id,
    Guid DocumentId,
    string FromStage,
    string ToStage,
    string ActorUsername,
    string ActorDisplayName,
    DateTime TransitionedAt,
    string? Comment
);
