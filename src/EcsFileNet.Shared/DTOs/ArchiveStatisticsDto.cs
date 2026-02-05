namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Archive statistics summary.
/// </summary>
public record ArchiveStatisticsDto(
    int TotalArchived,
    int ArchivedThisMonth,
    int ArchivedThisYear,
    int NearingRetentionExpiry
);
