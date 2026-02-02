using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service interface for document workflow operations.
/// Mirrors the server-side workflow API endpoints.
/// </summary>
public interface IWorkflowService
{
    // Transitions

    /// <summary>
    /// Transitions a document to a new workflow stage.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    /// <param name="toStage">The target workflow stage.</param>
    /// <param name="comment">Optional comment (required for rejections).</param>
    Task<WorkflowTransitionDto> TransitionAsync(Guid documentId, WorkflowStage toStage, string? comment = null);

    /// <summary>
    /// Gets the transition history for a document.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    Task<IEnumerable<WorkflowTransitionDto>> GetTransitionsAsync(Guid documentId);

    /// <summary>
    /// Gets the allowed transitions from a given stage.
    /// </summary>
    /// <param name="currentStage">The current workflow stage.</param>
    Task<IEnumerable<string>> GetAllowedTransitionsAsync(WorkflowStage currentStage);

    // Assignments

    /// <summary>
    /// Assigns a document to a user.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    /// <param name="username">The assignee's username.</param>
    /// <param name="displayName">The assignee's display name.</param>
    /// <param name="notes">Optional assignment notes.</param>
    Task<WorkflowAssignmentDto> AssignAsync(Guid documentId, string username, string displayName, string? notes = null);

    /// <summary>
    /// Gets the assignment history for a document.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    Task<IEnumerable<WorkflowAssignmentDto>> GetAssignmentsAsync(Guid documentId);

    /// <summary>
    /// Gets documents assigned to the current user.
    /// </summary>
    Task<IEnumerable<DocumentDto>> GetMyAssignmentsAsync();

    // Comments

    /// <summary>
    /// Adds a comment to a document's workflow.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    /// <param name="content">The comment content.</param>
    /// <param name="commentType">The type of comment.</param>
    Task<WorkflowCommentDto> AddCommentAsync(Guid documentId, string content, WorkflowCommentType commentType);

    /// <summary>
    /// Gets the workflow comments for a document.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    Task<IEnumerable<WorkflowCommentDto>> GetCommentsAsync(Guid documentId);

    // Queries

    /// <summary>
    /// Gets documents at a specific workflow stage.
    /// </summary>
    /// <param name="stage">The workflow stage to filter by.</param>
    Task<IEnumerable<DocumentDto>> GetDocumentsByStageAsync(WorkflowStage stage);
}
