using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Services;

public interface IWorkflowService
{
    // Transitions
    Task<WorkflowTransitionDto> TransitionAsync(
        Guid documentId,
        WorkflowStage toStage,
        string actorUsername,
        string actorDisplayName,
        string? comment = null);

    Task<IEnumerable<WorkflowTransitionDto>> GetTransitionsAsync(Guid documentId);

    // Assignments
    Task<WorkflowAssignmentDto> AssignAsync(
        Guid documentId,
        string assignedToUsername,
        string assignedToDisplayName,
        string assignedByUsername,
        string assignedByDisplayName,
        string? notes = null);

    Task<IEnumerable<WorkflowAssignmentDto>> GetAssignmentsAsync(Guid documentId);
    Task<IEnumerable<DocumentDto>> GetMyAssignmentsAsync(string username);

    // Comments
    Task<WorkflowCommentDto> AddCommentAsync(
        Guid documentId,
        string content,
        WorkflowCommentType commentType,
        string authorUsername,
        string authorDisplayName);

    Task<IEnumerable<WorkflowCommentDto>> GetCommentsAsync(Guid documentId);

    // Queries
    Task<IEnumerable<DocumentDto>> GetDocumentsByStageAsync(WorkflowStage stage);

    // Validation
    bool CanTransition(WorkflowStage fromStage, WorkflowStage toStage);
    IEnumerable<WorkflowStage> GetAllowedTransitions(WorkflowStage currentStage);
}
