namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Count of documents by status.
/// </summary>
public record DocumentStatusCountDto(string Status, int Count);

/// <summary>
/// Count of documents by direction (Incoming/Outgoing/Internal).
/// </summary>
public record DocumentDirectionCountDto(string Direction, int Count);

/// <summary>
/// Count of documents by source entity.
/// </summary>
public record SourceEntityCountDto(int EntityId, string EntityName, int Count);

/// <summary>
/// Average processing time per status (in hours).
/// </summary>
public record ProcessingTimeDto(string Status, double AverageHours, int SampleCount);

/// <summary>
/// Combined analytics overview for dashboard display.
/// </summary>
public record DashboardAnalyticsDto(
    int TotalDocuments,
    int DocumentsThisMonth,
    int DocumentsThisWeek,
    IReadOnlyList<DocumentStatusCountDto> ByStatus,
    IReadOnlyList<DocumentDirectionCountDto> ByDirection,
    IReadOnlyList<SourceEntityCountDto> TopSources,
    IReadOnlyList<ProcessingTimeDto> ProcessingTimes
);
