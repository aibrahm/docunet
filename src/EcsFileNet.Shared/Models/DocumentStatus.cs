namespace EcsFileNet.Shared.Models;

/// <summary>
/// Document status in the workflow lifecycle.
/// </summary>
public enum DocumentStatus
{
    /// <summary>
    /// Incoming document registered (terminal state for incoming).
    /// </summary>
    Registered = 0,

    /// <summary>
    /// Outgoing document initial state.
    /// </summary>
    Draft = 1,

    /// <summary>
    /// Admin approved the outgoing document.
    /// </summary>
    Approved = 2,

    /// <summary>
    /// Admin rejected the outgoing document.
    /// </summary>
    Rejected = 3,

    /// <summary>
    /// Finalized outgoing document (terminal state for outgoing).
    /// </summary>
    Sent = 4,

    /// <summary>
    /// Incoming document has had an action recorded (referred, noted, etc.).
    /// </summary>
    ActionRecorded = 5,

    /// <summary>
    /// Incoming document delivered to relevant department/person.
    /// </summary>
    Delivered = 6
}
