using Microsoft.EntityFrameworkCore;
using EcsFileNet.Server.Data;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Implementation of analytics service with EF Core aggregation queries.
/// </summary>
public class AnalyticsService : IAnalyticsService
{
    private readonly EcsFileNetDbContext _context;

    public AnalyticsService(EcsFileNetDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardAnalyticsDto> GetOverviewAsync()
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        // Calculate start of week (Monday)
        var daysToMonday = ((int)now.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
        var startOfWeek = now.Date.AddDays(-daysToMonday);

        // Total documents
        var totalDocuments = await _context.Documents.CountAsync();

        // Documents this month
        var documentsThisMonth = await _context.Documents
            .CountAsync(d => d.CreatedAt >= startOfMonth);

        // Documents this week
        var documentsThisWeek = await _context.Documents
            .CountAsync(d => d.CreatedAt >= startOfWeek);

        // Get aggregated data
        var byStage = await GetByStageAsync();
        var byType = await GetByTypeAsync();
        var topSources = await GetBySourceAsync(10);
        var processingTimes = await GetProcessingTimesAsync();

        return new DashboardAnalyticsDto(
            totalDocuments,
            documentsThisMonth,
            documentsThisWeek,
            byStage.ToList(),
            byType.ToList(),
            topSources.ToList(),
            processingTimes.ToList()
        );
    }

    public async Task<IEnumerable<WorkflowStageCountDto>> GetByStageAsync()
    {
        var stageCounts = await _context.Documents
            .GroupBy(d => d.WorkflowStage)
            .Select(g => new { Stage = g.Key, Count = g.Count() })
            .ToListAsync();

        return stageCounts
            .Select(s => new WorkflowStageCountDto(s.Stage.ToString(), s.Count))
            .OrderBy(s => s.Stage);
    }

    public async Task<IEnumerable<DocumentTypeCountDto>> GetByTypeAsync()
    {
        var typeCounts = await _context.Documents
            .GroupBy(d => d.DocumentType)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync();

        return typeCounts
            .Select(t => new DocumentTypeCountDto(t.Type.ToString(), t.Count))
            .OrderBy(t => t.Type);
    }

    public async Task<IEnumerable<SourceEntityCountDto>> GetBySourceAsync(int top = 10)
    {
        // Group by SourceEntityId, join with SourceEntity for name
        var sourceCounts = await _context.Documents
            .GroupBy(d => d.SourceEntityId)
            .Select(g => new { SourceEntityId = g.Key, Count = g.Count() })
            .OrderByDescending(g => g.Count)
            .Take(top)
            .ToListAsync();

        // Get source entity names
        var sourceEntityIds = sourceCounts
            .Where(s => s.SourceEntityId.HasValue)
            .Select(s => s.SourceEntityId!.Value)
            .ToList();

        var sourceEntities = await _context.SourceEntities
            .Where(se => sourceEntityIds.Contains(se.Id))
            .ToDictionaryAsync(se => se.Id, se => se.Name);

        return sourceCounts.Select(s => new SourceEntityCountDto(
            s.SourceEntityId ?? 0,
            s.SourceEntityId.HasValue && sourceEntities.TryGetValue(s.SourceEntityId.Value, out var name)
                ? name
                : "Unspecified",
            s.Count
        ));
    }

    public async Task<IEnumerable<ProcessingTimeDto>> GetProcessingTimesAsync()
    {
        // Get all transitions to calculate time spent in each stage
        var transitions = await _context.WorkflowTransitions
            .OrderBy(t => t.DocumentId)
            .ThenBy(t => t.TransitionedAt)
            .ToListAsync();

        // Group transitions by document
        var transitionsByDoc = transitions
            .GroupBy(t => t.DocumentId)
            .ToList();

        // Calculate time spent in each stage
        var stageTimings = new Dictionary<WorkflowStage, List<double>>();

        foreach (var docTransitions in transitionsByDoc)
        {
            var orderedTransitions = docTransitions.OrderBy(t => t.TransitionedAt).ToList();

            for (int i = 0; i < orderedTransitions.Count - 1; i++)
            {
                var current = orderedTransitions[i];
                var next = orderedTransitions[i + 1];

                // Time spent in ToStage (from when we entered it until we left it)
                var stage = current.ToStage;
                var duration = (next.TransitionedAt - current.TransitionedAt).TotalHours;

                // Only count positive durations (ignore data anomalies)
                if (duration > 0)
                {
                    if (!stageTimings.ContainsKey(stage))
                    {
                        stageTimings[stage] = new List<double>();
                    }
                    stageTimings[stage].Add(duration);
                }
            }
        }

        // Calculate averages
        return stageTimings
            .Select(kvp => new ProcessingTimeDto(
                kvp.Key.ToString(),
                Math.Round(kvp.Value.Average(), 2),
                kvp.Value.Count
            ))
            .OrderBy(p => p.Stage);
    }
}
