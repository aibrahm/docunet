namespace EcsFileNet.Shared.DTOs;

public record WorkflowCommentDto(
    Guid Id,
    Guid DocumentId,
    string Content,
    string CommentType,
    string AtStage,
    string AuthorUsername,
    string AuthorDisplayName,
    DateTime CreatedAt
);
