using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Workflow service implementation that calls the server API.
/// Provides all workflow operations through HTTP.
/// </summary>
public class ApiWorkflowService : IWorkflowService
{
    private readonly ApiClient _apiClient;

    public ApiWorkflowService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <inheritdoc />
    public async Task<WorkflowTransitionDto> TransitionAsync(Guid documentId, WorkflowStage toStage, string? comment = null)
    {
        var request = new TransitionDocumentRequest(toStage.ToString(), comment);
        var result = await _apiClient.PostAsync<WorkflowTransitionDto>($"api/workflow/{documentId}/transition", request);
        return result ?? throw new InvalidOperationException("Failed to deserialize transition response");
    }

    /// <inheritdoc />
    public async Task<IEnumerable<WorkflowTransitionDto>> GetTransitionsAsync(Guid documentId)
    {
        return await _apiClient.GetAsync<IEnumerable<WorkflowTransitionDto>>($"api/workflow/{documentId}/transitions")
            ?? Array.Empty<WorkflowTransitionDto>();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<string>> GetAllowedTransitionsAsync(WorkflowStage currentStage)
    {
        return await _apiClient.GetAsync<IEnumerable<string>>($"api/workflow/allowed-transitions/{currentStage}")
            ?? Array.Empty<string>();
    }

    /// <inheritdoc />
    public async Task<WorkflowAssignmentDto> AssignAsync(Guid documentId, string username, string displayName, string? notes = null)
    {
        var request = new AssignDocumentRequest(username, displayName, notes);
        var result = await _apiClient.PostAsync<WorkflowAssignmentDto>($"api/workflow/{documentId}/assign", request);
        return result ?? throw new InvalidOperationException("Failed to deserialize assignment response");
    }

    /// <inheritdoc />
    public async Task<IEnumerable<WorkflowAssignmentDto>> GetAssignmentsAsync(Guid documentId)
    {
        return await _apiClient.GetAsync<IEnumerable<WorkflowAssignmentDto>>($"api/workflow/{documentId}/assignments")
            ?? Array.Empty<WorkflowAssignmentDto>();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<DocumentDto>> GetMyAssignmentsAsync()
    {
        return await _apiClient.GetAsync<IEnumerable<DocumentDto>>("api/workflow/my-assignments")
            ?? Array.Empty<DocumentDto>();
    }

    /// <inheritdoc />
    public async Task<WorkflowCommentDto> AddCommentAsync(Guid documentId, string content, WorkflowCommentType commentType)
    {
        var request = new AddWorkflowCommentRequest(content, commentType.ToString());
        var result = await _apiClient.PostAsync<WorkflowCommentDto>($"api/workflow/{documentId}/comments", request);
        return result ?? throw new InvalidOperationException("Failed to deserialize comment response");
    }

    /// <inheritdoc />
    public async Task<IEnumerable<WorkflowCommentDto>> GetCommentsAsync(Guid documentId)
    {
        return await _apiClient.GetAsync<IEnumerable<WorkflowCommentDto>>($"api/workflow/{documentId}/comments")
            ?? Array.Empty<WorkflowCommentDto>();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<DocumentDto>> GetDocumentsByStageAsync(WorkflowStage stage)
    {
        return await _apiClient.GetAsync<IEnumerable<DocumentDto>>($"api/workflow/by-stage/{stage}")
            ?? Array.Empty<DocumentDto>();
    }
}
