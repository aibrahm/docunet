namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Count of documents by workflow stage.
/// </summary>
public record WorkflowStageCountDto(string Stage, int Count);

/// <summary>
/// Count of documents by document type (Incoming/Outgoing/Internal).
/// </summary>
public record DocumentTypeCountDto(string Type, int Count);

/// <summary>
/// Count of documents by source entity.
/// </summary>
public record SourceEntityCountDto(int EntityId, string EntityName, int Count);

/// <summary>
/// Average processing time per workflow stage (in hours).
/// </summary>
public record ProcessingTimeDto(string Stage, double AverageHours, int SampleCount);

/// <summary>
/// Combined analytics overview for dashboard display.
/// </summary>
public record DashboardAnalyticsDto(
    int TotalDocuments,
    int DocumentsThisMonth,
    int DocumentsThisWeek,
    IReadOnlyList<WorkflowStageCountDto> ByStage,
    IReadOnlyList<DocumentTypeCountDto> ByType,
    IReadOnlyList<SourceEntityCountDto> TopSources,
    IReadOnlyList<ProcessingTimeDto> ProcessingTimes
);
