namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Represents a deadline alert for a document.
/// </summary>
public record DeadlineAlertDto(
    Guid DocumentId,
    string ReferenceNumber,
    string Subject,
    string WorkflowStage,
    string AlertType,           // "Overdue", "DueSoon", "FollowUp"
    DateTime? DeadlineDate,     // The relevant date
    int DaysOverdue,            // Negative = days until, Positive = days past
    string? AssignedTo
);

/// <summary>
/// Summary of deadline alerts for dashboard display.
/// </summary>
public record DeadlineSummaryDto(
    int OverdueCount,
    int DueSoonCount,           // Due within 3 days
    int FollowUpCount,          // Follow-up within 7 days
    int MyAssignmentsCount,
    IEnumerable<DeadlineAlertDto> Alerts
);
