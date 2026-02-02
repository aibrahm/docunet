using Microsoft.EntityFrameworkCore;
using EcsFileNet.Server.Data;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Implementation of deadline tracking service.
/// </summary>
public class DeadlineService : IDeadlineService
{
    private readonly EcsFileNetDbContext _context;

    /// <summary>
    /// Stages that should NOT show deadline alerts.
    /// </summary>
    private static readonly WorkflowStage[] ClosedStages =
    [
        WorkflowStage.Completed,
        WorkflowStage.Archived,
        WorkflowStage.Rejected
    ];

    public DeadlineService(EcsFileNetDbContext context)
    {
        _context = context;
    }

    public async Task<DeadlineSummaryDto> GetSummaryAsync(string? username = null)
    {
        var now = DateTime.UtcNow.Date;
        var dueSoonThreshold = now.AddDays(3);
        var followUpThreshold = now.AddDays(7);

        // Base query - exclude closed stages
        var baseQuery = _context.Documents
            .Include(d => d.WorkflowAssignments.Where(a => a.IsActive))
            .Where(d => !ClosedStages.Contains(d.WorkflowStage));

        // Overdue: ExpectedCompletionDate < today AND ActualCompletionDate is null
        var overdueCount = await baseQuery
            .CountAsync(d => d.ExpectedCompletionDate != null
                && d.ExpectedCompletionDate < now
                && d.ActualCompletionDate == null);

        // Due soon: ExpectedCompletionDate between today and today+3 days
        var dueSoonCount = await baseQuery
            .CountAsync(d => d.ExpectedCompletionDate != null
                && d.ExpectedCompletionDate >= now
                && d.ExpectedCompletionDate <= dueSoonThreshold
                && d.ActualCompletionDate == null);

        // Follow-up: FollowUpDate between today and today+7 days
        var followUpCount = await baseQuery
            .CountAsync(d => d.FollowUpDate != null
                && d.FollowUpDate >= now
                && d.FollowUpDate <= followUpThreshold);

        // My assignments count (if username provided)
        var myAssignmentsCount = 0;
        if (!string.IsNullOrEmpty(username))
        {
            myAssignmentsCount = await baseQuery
                .CountAsync(d => d.WorkflowAssignments.Any(a => a.AssignedToUsername == username && a.IsActive));
        }

        // Get top alerts (limited to avoid huge payloads)
        var alerts = new List<DeadlineAlertDto>();

        // Add overdue alerts
        var overdue = await GetOverdueAsync();
        alerts.AddRange(overdue.Take(10));

        // Add due soon alerts
        var dueSoon = await GetDueSoonAsync(3);
        alerts.AddRange(dueSoon.Take(5));

        // Add follow-up alerts
        var followUps = await GetFollowUpsAsync(7);
        alerts.AddRange(followUps.Take(5));

        return new DeadlineSummaryDto(
            overdueCount,
            dueSoonCount,
            followUpCount,
            myAssignmentsCount,
            alerts.DistinctBy(a => a.DocumentId).OrderBy(a => a.DeadlineDate).ToList()
        );
    }

    public async Task<IEnumerable<DeadlineAlertDto>> GetOverdueAsync()
    {
        var now = DateTime.UtcNow.Date;

        var documents = await _context.Documents
            .Include(d => d.WorkflowAssignments.Where(a => a.IsActive))
            .Where(d => !ClosedStages.Contains(d.WorkflowStage))
            .Where(d => d.ExpectedCompletionDate != null
                && d.ExpectedCompletionDate < now
                && d.ActualCompletionDate == null)
            .OrderBy(d => d.ExpectedCompletionDate)
            .Take(50)
            .ToListAsync();

        return documents.Select(d => new DeadlineAlertDto(
            d.Id,
            d.ReferenceNumber,
            d.Subject,
            d.WorkflowStage.ToString(),
            "Overdue",
            d.ExpectedCompletionDate,
            (int)(now - d.ExpectedCompletionDate!.Value).TotalDays,
            d.WorkflowAssignments.FirstOrDefault(a => a.IsActive)?.AssignedToDisplayName
        ));
    }

    public async Task<IEnumerable<DeadlineAlertDto>> GetDueSoonAsync(int withinDays = 3)
    {
        var now = DateTime.UtcNow.Date;
        var threshold = now.AddDays(withinDays);

        var documents = await _context.Documents
            .Include(d => d.WorkflowAssignments.Where(a => a.IsActive))
            .Where(d => !ClosedStages.Contains(d.WorkflowStage))
            .Where(d => d.ExpectedCompletionDate != null
                && d.ExpectedCompletionDate >= now
                && d.ExpectedCompletionDate <= threshold
                && d.ActualCompletionDate == null)
            .OrderBy(d => d.ExpectedCompletionDate)
            .Take(50)
            .ToListAsync();

        return documents.Select(d => new DeadlineAlertDto(
            d.Id,
            d.ReferenceNumber,
            d.Subject,
            d.WorkflowStage.ToString(),
            "DueSoon",
            d.ExpectedCompletionDate,
            -(int)(d.ExpectedCompletionDate!.Value - now).TotalDays, // Negative = days until
            d.WorkflowAssignments.FirstOrDefault(a => a.IsActive)?.AssignedToDisplayName
        ));
    }

    public async Task<IEnumerable<DeadlineAlertDto>> GetFollowUpsAsync(int withinDays = 7)
    {
        var now = DateTime.UtcNow.Date;
        var threshold = now.AddDays(withinDays);

        var documents = await _context.Documents
            .Include(d => d.WorkflowAssignments.Where(a => a.IsActive))
            .Where(d => !ClosedStages.Contains(d.WorkflowStage))
            .Where(d => d.FollowUpDate != null
                && d.FollowUpDate >= now
                && d.FollowUpDate <= threshold)
            .OrderBy(d => d.FollowUpDate)
            .Take(50)
            .ToListAsync();

        return documents.Select(d => new DeadlineAlertDto(
            d.Id,
            d.ReferenceNumber,
            d.Subject,
            d.WorkflowStage.ToString(),
            "FollowUp",
            d.FollowUpDate,
            -(int)(d.FollowUpDate!.Value - now).TotalDays,
            d.WorkflowAssignments.FirstOrDefault(a => a.IsActive)?.AssignedToDisplayName
        ));
    }
}
