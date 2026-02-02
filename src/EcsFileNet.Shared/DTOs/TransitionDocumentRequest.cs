namespace EcsFileNet.Shared.DTOs;

public record TransitionDocumentRequest(
    string ToStage,        // WorkflowStage enum name
    string? Comment = null // Optional comment (required for rejections)
);
