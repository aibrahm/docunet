namespace EcsFileNet.Shared.Models;

/// <summary>
/// Types of timeline entries that track document lifecycle events.
/// </summary>
public enum TimelineEntryType
{
    Created = 0,
    BarcodeStamped = 1,
    PagePrinted = 2,
    AdminAction = 3,
    StatusChanged = 4,
    PageReplaced = 5,
    FileScanUploaded = 6,
    ReminderSet = 7,
    LinkedDocument = 8,
    MetadataEdited = 9,
    ActionRecorded = 10,
    DocumentDelivered = 11
}
