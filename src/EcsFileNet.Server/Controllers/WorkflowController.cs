using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;
using System.Security.Claims;

namespace EcsFileNet.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkflowController : ControllerBase
{
    private readonly IWorkflowService _workflowService;
    private readonly IDocumentService _documentService;
    private readonly IAuditService _auditService;

    public WorkflowController(
        IWorkflowService workflowService,
        IDocumentService documentService,
        IAuditService auditService)
    {
        _workflowService = workflowService;
        _documentService = documentService;
        _auditService = auditService;
    }

    // POST /api/workflow/{documentId}/transition
    [HttpPost("{documentId:guid}/transition")]
    public async Task<ActionResult<WorkflowTransitionDto>> Transition(
        Guid documentId,
        [FromBody] TransitionDocumentRequest request)
    {
        if (!Enum.TryParse<WorkflowStage>(request.ToStage, true, out var toStage))
            return BadRequest($"Invalid stage: {request.ToStage}");

        var (username, displayName) = GetCurrentUser();

        try
        {
            // Get document for audit logging
            var document = await _documentService.GetByIdAsync(documentId);
            var fromStage = document?.WorkflowStage.ToString() ?? "Unknown";
            var subject = document?.Subject ?? "Unknown";

            var result = await _workflowService.TransitionAsync(
                documentId, toStage, username, displayName, request.Comment);

            // Fire-and-forget audit log
            var (_, _, ip, userAgent) = GetUserContext();
            _ = _auditService.LogAsync(
                AuditAction.WorkflowTransitioned,
                "Document",
                documentId,
                subject,
                username,
                displayName,
                ip,
                userAgent,
                new { FromStage = fromStage, ToStage = toStage.ToString(), Comment = request.Comment });

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // GET /api/workflow/{documentId}/transitions
    [HttpGet("{documentId:guid}/transitions")]
    public async Task<ActionResult<IEnumerable<WorkflowTransitionDto>>> GetTransitions(Guid documentId)
    {
        var transitions = await _workflowService.GetTransitionsAsync(documentId);
        return Ok(transitions);
    }

    // POST /api/workflow/{documentId}/assign
    [HttpPost("{documentId:guid}/assign")]
    public async Task<ActionResult<WorkflowAssignmentDto>> Assign(
        Guid documentId,
        [FromBody] AssignDocumentRequest request)
    {
        var (username, displayName) = GetCurrentUser();

        try
        {
            // Get document for audit logging
            var document = await _documentService.GetByIdAsync(documentId);
            var subject = document?.Subject ?? "Unknown";

            var result = await _workflowService.AssignAsync(
                documentId,
                request.AssignedToUsername,
                request.AssignedToDisplayName,
                username,
                displayName,
                request.AssignmentNotes);

            // Fire-and-forget audit log
            var (_, _, ip, userAgent) = GetUserContext();
            _ = _auditService.LogAsync(
                AuditAction.WorkflowAssigned,
                "Document",
                documentId,
                subject,
                username,
                displayName,
                ip,
                userAgent,
                new
                {
                    AssignedTo = request.AssignedToUsername,
                    AssignedToDisplayName = request.AssignedToDisplayName,
                    Notes = request.AssignmentNotes
                });

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // GET /api/workflow/{documentId}/assignments
    [HttpGet("{documentId:guid}/assignments")]
    public async Task<ActionResult<IEnumerable<WorkflowAssignmentDto>>> GetAssignments(Guid documentId)
    {
        var assignments = await _workflowService.GetAssignmentsAsync(documentId);
        return Ok(assignments);
    }

    // GET /api/workflow/my-assignments
    [HttpGet("my-assignments")]
    public async Task<ActionResult<IEnumerable<DocumentDto>>> GetMyAssignments()
    {
        var (username, _) = GetCurrentUser();
        var documents = await _workflowService.GetMyAssignmentsAsync(username);
        return Ok(documents);
    }

    // POST /api/workflow/{documentId}/comments
    [HttpPost("{documentId:guid}/comments")]
    public async Task<ActionResult<WorkflowCommentDto>> AddComment(
        Guid documentId,
        [FromBody] AddWorkflowCommentRequest request)
    {
        if (!Enum.TryParse<WorkflowCommentType>(request.CommentType, true, out var commentType))
            commentType = WorkflowCommentType.General;

        var (username, displayName) = GetCurrentUser();

        try
        {
            // Get document for audit logging
            var document = await _documentService.GetByIdAsync(documentId);
            var subject = document?.Subject ?? "Unknown";

            var result = await _workflowService.AddCommentAsync(
                documentId, request.Content, commentType, username, displayName);

            // Fire-and-forget audit log
            var (_, _, ip, userAgent) = GetUserContext();
            _ = _auditService.LogAsync(
                AuditAction.WorkflowCommentAdded,
                "Document",
                documentId,
                subject,
                username,
                displayName,
                ip,
                userAgent,
                new { CommentType = commentType.ToString() });

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // GET /api/workflow/{documentId}/comments
    [HttpGet("{documentId:guid}/comments")]
    public async Task<ActionResult<IEnumerable<WorkflowCommentDto>>> GetComments(Guid documentId)
    {
        var comments = await _workflowService.GetCommentsAsync(documentId);
        return Ok(comments);
    }

    // GET /api/workflow/by-stage/{stage}
    [HttpGet("by-stage/{stage}")]
    public async Task<ActionResult<IEnumerable<DocumentDto>>> GetByStage(string stage)
    {
        if (!Enum.TryParse<WorkflowStage>(stage, true, out var workflowStage))
            return BadRequest($"Invalid stage: {stage}");

        var documents = await _workflowService.GetDocumentsByStageAsync(workflowStage);
        return Ok(documents);
    }

    // GET /api/workflow/allowed-transitions/{stage}
    [HttpGet("allowed-transitions/{stage}")]
    public ActionResult<IEnumerable<string>> GetAllowedTransitions(string stage)
    {
        if (!Enum.TryParse<WorkflowStage>(stage, true, out var workflowStage))
            return BadRequest($"Invalid stage: {stage}");

        var allowed = _workflowService.GetAllowedTransitions(workflowStage);
        return Ok(allowed.Select(s => s.ToString()));
    }

    private (string Username, string DisplayName) GetCurrentUser()
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value
            ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? "unknown";
        var displayName = User.FindFirst("display_name")?.Value
            ?? User.FindFirst(ClaimTypes.GivenName)?.Value
            ?? username;
        return (username, displayName);
    }

    private (string Username, string? DisplayName, string? Ip, string? UserAgent) GetUserContext()
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value
            ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? "unknown";
        var displayName = User.FindFirst("display_name")?.Value
            ?? User.FindFirst(ClaimTypes.GivenName)?.Value;
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.ToString();
        return (username, displayName, ip, userAgent);
    }
}
