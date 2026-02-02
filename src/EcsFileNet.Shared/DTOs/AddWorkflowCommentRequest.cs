namespace EcsFileNet.Shared.DTOs;

public record AddWorkflowCommentRequest(
    string Content,
    string CommentType = "General" // WorkflowCommentType enum name
);
