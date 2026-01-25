namespace EcsFileNet.Shared.Models;

/// <summary>
/// Document status in the workflow lifecycle.
/// </summary>
public enum DocumentStatus
{
    /// <summary>
    /// Document is being drafted, not yet finalized.
    /// </summary>
    Draft = 0,

    /// <summary>
    /// Document is active and available for routing/approval.
    /// </summary>
    Active = 1,

    /// <summary>
    /// Document has been archived.
    /// </summary>
    Archived = 2
}
