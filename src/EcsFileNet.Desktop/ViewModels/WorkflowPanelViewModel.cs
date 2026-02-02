using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Desktop.Services;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.ViewModels;

/// <summary>
/// ViewModel for the workflow panel that displays stage, actions, and history.
/// </summary>
public partial class WorkflowPanelViewModel : ObservableObject
{
    private readonly IWorkflowService _workflowService;
    private Guid _documentId;

    [ObservableProperty]
    private string _currentStage = "Draft";

    [ObservableProperty]
    private string? _currentAssignee;

    [ObservableProperty]
    private ObservableCollection<string> _allowedTransitions = new();

    [ObservableProperty]
    private ObservableCollection<WorkflowTransitionDto> _transitionHistory = new();

    [ObservableProperty]
    private ObservableCollection<WorkflowCommentDto> _comments = new();

    [ObservableProperty]
    private string? _selectedTransition;

    [ObservableProperty]
    private string _transitionComment = string.Empty;

    [ObservableProperty]
    private string _assignToUsername = string.Empty;

    [ObservableProperty]
    private string _assignToDisplayName = string.Empty;

    [ObservableProperty]
    private string _assignmentNotes = string.Empty;

    [ObservableProperty]
    private string _newComment = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string? _errorMessage;

    public WorkflowPanelViewModel(IWorkflowService workflowService)
    {
        _workflowService = workflowService;
    }

    /// <summary>
    /// Loads workflow data for the specified document.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    /// <param name="currentStage">The document's current workflow stage.</param>
    /// <param name="assignee">The current assignee display name, if any.</param>
    public async Task LoadAsync(Guid documentId, string currentStage, string? assignee)
    {
        _documentId = documentId;
        CurrentStage = currentStage;
        CurrentAssignee = assignee;
        IsLoading = true;
        ErrorMessage = null;

        try
        {
            // Parse stage and get allowed transitions
            if (Enum.TryParse<WorkflowStage>(currentStage, out var stage))
            {
                var allowed = await _workflowService.GetAllowedTransitionsAsync(stage);
                AllowedTransitions = new ObservableCollection<string>(allowed);
            }

            // Load transition history
            var transitions = await _workflowService.GetTransitionsAsync(documentId);
            TransitionHistory = new ObservableCollection<WorkflowTransitionDto>(transitions);

            // Load comments
            var comments = await _workflowService.GetCommentsAsync(documentId);
            Comments = new ObservableCollection<WorkflowCommentDto>(comments);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load workflow data: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task TransitionAsync()
    {
        if (string.IsNullOrEmpty(SelectedTransition)) return;
        if (!Enum.TryParse<WorkflowStage>(SelectedTransition, out var toStage)) return;

        // Rejection requires comment
        if (toStage == WorkflowStage.Rejected && string.IsNullOrWhiteSpace(TransitionComment))
        {
            ErrorMessage = "Please provide a reason for rejection";
            return;
        }

        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var transition = await _workflowService.TransitionAsync(
                _documentId, toStage, string.IsNullOrWhiteSpace(TransitionComment) ? null : TransitionComment);

            // Update UI
            CurrentStage = toStage.ToString();
            TransitionHistory.Insert(0, transition);
            TransitionComment = string.Empty;
            SelectedTransition = null;
            CurrentAssignee = null; // Assignment cleared on transition

            // Refresh allowed transitions
            var allowed = await _workflowService.GetAllowedTransitionsAsync(toStage);
            AllowedTransitions = new ObservableCollection<string>(allowed);

            // Notify parent to refresh
            OnTransitionCompleted?.Invoke();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Transition failed: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AssignAsync()
    {
        if (string.IsNullOrWhiteSpace(AssignToUsername)) return;

        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var displayName = string.IsNullOrWhiteSpace(AssignToDisplayName) ? AssignToUsername : AssignToDisplayName;
            await _workflowService.AssignAsync(
                _documentId, AssignToUsername, displayName,
                string.IsNullOrWhiteSpace(AssignmentNotes) ? null : AssignmentNotes);

            CurrentAssignee = displayName;
            AssignToUsername = string.Empty;
            AssignToDisplayName = string.Empty;
            AssignmentNotes = string.Empty;

            OnAssignmentCompleted?.Invoke();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Assignment failed: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AddCommentAsync()
    {
        if (string.IsNullOrWhiteSpace(NewComment)) return;

        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var comment = await _workflowService.AddCommentAsync(
                _documentId, NewComment, WorkflowCommentType.General);

            Comments.Insert(0, comment);
            NewComment = string.Empty;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to add comment: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Event raised when a transition is completed, to notify parent to refresh document data.
    /// </summary>
    public event Action? OnTransitionCompleted;

    /// <summary>
    /// Event raised when an assignment is completed, to notify parent to refresh document data.
    /// </summary>
    public event Action? OnAssignmentCompleted;
}
