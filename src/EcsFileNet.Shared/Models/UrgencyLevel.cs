namespace EcsFileNet.Shared.Models;

/// <summary>
/// Urgency level for document prioritization and deadline calculation.
/// </summary>
public enum UrgencyLevel
{
    /// <summary>
    /// 7 calendar days.
    /// </summary>
    Normal = 0,

    /// <summary>
    /// 5 calendar days.
    /// </summary>
    Urgent = 1,

    /// <summary>
    /// 48 hours.
    /// </summary>
    VeryUrgent = 2,

    /// <summary>
    /// Clerk enters custom number of days.
    /// </summary>
    Custom = 3
}
