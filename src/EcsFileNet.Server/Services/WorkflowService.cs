using Microsoft.EntityFrameworkCore;
using EcsFileNet.Server.Data;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Services;

public class WorkflowService : IWorkflowService
{
    private readonly EcsFileNetDbContext _context;

    // Define allowed transitions
    private static readonly Dictionary<WorkflowStage, WorkflowStage[]> AllowedTransitions = new()
    {
        [WorkflowStage.Draft] = [WorkflowStage.PendingReview],
        [WorkflowStage.PendingReview] = [WorkflowStage.UnderReview, WorkflowStage.Rejected],
        [WorkflowStage.UnderReview] = [WorkflowStage.PendingApproval, WorkflowStage.Rejected, WorkflowStage.PendingReview],
        [WorkflowStage.PendingApproval] = [WorkflowStage.Approved, WorkflowStage.Rejected, WorkflowStage.UnderReview],
        [WorkflowStage.Approved] = [WorkflowStage.PendingInstructions],
        [WorkflowStage.PendingInstructions] = [WorkflowStage.InExecution, WorkflowStage.Approved],
        [WorkflowStage.InExecution] = [WorkflowStage.Completed, WorkflowStage.PendingInstructions],
        [WorkflowStage.Completed] = [WorkflowStage.Archived, WorkflowStage.InExecution],
        [WorkflowStage.Archived] = [], // Terminal state
        [WorkflowStage.Rejected] = [WorkflowStage.Draft] // Can restart
    };

    public WorkflowService(EcsFileNetDbContext context)
    {
        _context = context;
    }

    public async Task<WorkflowTransitionDto> TransitionAsync(
        Guid documentId,
        WorkflowStage toStage,
        string actorUsername,
        string actorDisplayName,
        string? comment = null)
    {
        var document = await _context.Documents
            .FirstOrDefaultAsync(d => d.Id == documentId)
            ?? throw new KeyNotFoundException($"Document {documentId} not found");

        var fromStage = document.WorkflowStage;

        if (!CanTransition(fromStage, toStage))
            throw new InvalidOperationException($"Cannot transition from {fromStage} to {toStage}");

        // Rejection requires comment
        if (toStage == WorkflowStage.Rejected && string.IsNullOrWhiteSpace(comment))
            throw new ArgumentException("Rejection requires a comment explaining the reason");

        // Update document stage
        document.WorkflowStage = toStage;
        document.UpdatedAt = DateTime.UtcNow;
        document.UpdatedBy = actorUsername;

        // Deactivate current assignments on transition
        var activeAssignments = await _context.WorkflowAssignments
            .Where(a => a.DocumentId == documentId && a.IsActive)
            .ToListAsync();
        foreach (var assignment in activeAssignments)
        {
            assignment.IsActive = false;
            assignment.CompletedAt = DateTime.UtcNow;
        }

        // Record transition
        var transition = new WorkflowTransition
        {
            Id = Guid.NewGuid(),
            DocumentId = documentId,
            FromStage = fromStage,
            ToStage = toStage,
            ActorUsername = actorUsername,
            ActorDisplayName = actorDisplayName,
            TransitionedAt = DateTime.UtcNow,
            Comment = comment
        };
        _context.WorkflowTransitions.Add(transition);

        await _context.SaveChangesAsync();

        return ToDto(transition);
    }

    public async Task<IEnumerable<WorkflowTransitionDto>> GetTransitionsAsync(Guid documentId)
    {
        var transitions = await _context.WorkflowTransitions
            .Where(t => t.DocumentId == documentId)
            .OrderByDescending(t => t.TransitionedAt)
            .ToListAsync();

        return transitions.Select(ToDto);
    }

    public async Task<WorkflowAssignmentDto> AssignAsync(
        Guid documentId,
        string assignedToUsername,
        string assignedToDisplayName,
        string assignedByUsername,
        string assignedByDisplayName,
        string? notes = null)
    {
        var document = await _context.Documents
            .FirstOrDefaultAsync(d => d.Id == documentId)
            ?? throw new KeyNotFoundException($"Document {documentId} not found");

        // Deactivate existing active assignments
        var activeAssignments = await _context.WorkflowAssignments
            .Where(a => a.DocumentId == documentId && a.IsActive)
            .ToListAsync();
        foreach (var existing in activeAssignments)
        {
            existing.IsActive = false;
            existing.CompletedAt = DateTime.UtcNow;
        }

        // Create new assignment
        var assignment = new WorkflowAssignment
        {
            Id = Guid.NewGuid(),
            DocumentId = documentId,
            AssignedToUsername = assignedToUsername,
            AssignedToDisplayName = assignedToDisplayName,
            Stage = document.WorkflowStage,
            AssignmentNotes = notes,
            AssignedByUsername = assignedByUsername,
            AssignedByDisplayName = assignedByDisplayName,
            AssignedAt = DateTime.UtcNow,
            IsActive = true
        };
        _context.WorkflowAssignments.Add(assignment);

        await _context.SaveChangesAsync();

        return ToDto(assignment);
    }

    public async Task<IEnumerable<WorkflowAssignmentDto>> GetAssignmentsAsync(Guid documentId)
    {
        var assignments = await _context.WorkflowAssignments
            .Where(a => a.DocumentId == documentId)
            .OrderByDescending(a => a.AssignedAt)
            .ToListAsync();

        return assignments.Select(ToDto);
    }

    public async Task<IEnumerable<DocumentDto>> GetMyAssignmentsAsync(string username)
    {
        var documents = await _context.Documents
            .Include(d => d.Category)
            .Include(d => d.SourceEntity)
            .Include(d => d.Versions)
            .Include(d => d.Attachments)
            .Include(d => d.WorkflowAssignments.Where(a => a.IsActive))
            .Include(d => d.WorkflowTransitions)
            .Include(d => d.WorkflowComments)
            .Where(d => d.WorkflowAssignments.Any(a => a.AssignedToUsername == username && a.IsActive))
            .OrderByDescending(d => d.UpdatedAt)
            .ToListAsync();

        return documents.Select(DocumentDto.FromEntity);
    }

    public async Task<WorkflowCommentDto> AddCommentAsync(
        Guid documentId,
        string content,
        WorkflowCommentType commentType,
        string authorUsername,
        string authorDisplayName)
    {
        var document = await _context.Documents
            .FirstOrDefaultAsync(d => d.Id == documentId)
            ?? throw new KeyNotFoundException($"Document {documentId} not found");

        var comment = new WorkflowComment
        {
            Id = Guid.NewGuid(),
            DocumentId = documentId,
            Content = content,
            CommentType = commentType,
            AtStage = document.WorkflowStage,
            AuthorUsername = authorUsername,
            AuthorDisplayName = authorDisplayName,
            CreatedAt = DateTime.UtcNow
        };
        _context.WorkflowComments.Add(comment);

        await _context.SaveChangesAsync();

        return ToDto(comment);
    }

    public async Task<IEnumerable<WorkflowCommentDto>> GetCommentsAsync(Guid documentId)
    {
        var comments = await _context.WorkflowComments
            .Where(c => c.DocumentId == documentId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return comments.Select(ToDto);
    }

    public async Task<IEnumerable<DocumentDto>> GetDocumentsByStageAsync(WorkflowStage stage)
    {
        var documents = await _context.Documents
            .Include(d => d.Category)
            .Include(d => d.SourceEntity)
            .Include(d => d.Versions)
            .Include(d => d.Attachments)
            .Include(d => d.WorkflowAssignments.Where(a => a.IsActive))
            .Include(d => d.WorkflowTransitions)
            .Include(d => d.WorkflowComments)
            .Where(d => d.WorkflowStage == stage)
            .OrderByDescending(d => d.UpdatedAt)
            .ToListAsync();

        return documents.Select(DocumentDto.FromEntity);
    }

    public bool CanTransition(WorkflowStage fromStage, WorkflowStage toStage)
    {
        return AllowedTransitions.TryGetValue(fromStage, out var allowed)
            && allowed.Contains(toStage);
    }

    public IEnumerable<WorkflowStage> GetAllowedTransitions(WorkflowStage currentStage)
    {
        return AllowedTransitions.TryGetValue(currentStage, out var allowed)
            ? allowed
            : [];
    }

    // DTO mappers
    private static WorkflowTransitionDto ToDto(WorkflowTransition t) => new(
        t.Id,
        t.DocumentId,
        t.FromStage.ToString(),
        t.ToStage.ToString(),
        t.ActorUsername,
        t.ActorDisplayName,
        t.TransitionedAt,
        t.Comment
    );

    private static WorkflowAssignmentDto ToDto(WorkflowAssignment a) => new(
        a.Id,
        a.DocumentId,
        a.AssignedToUsername,
        a.AssignedToDisplayName,
        a.Stage.ToString(),
        a.AssignmentNotes,
        a.AssignedByUsername,
        a.AssignedByDisplayName,
        a.AssignedAt,
        a.CompletedAt,
        a.IsActive
    );

    private static WorkflowCommentDto ToDto(WorkflowComment c) => new(
        c.Id,
        c.DocumentId,
        c.Content,
        c.CommentType.ToString(),
        c.AtStage.ToString(),
        c.AuthorUsername,
        c.AuthorDisplayName,
        c.CreatedAt
    );
}
