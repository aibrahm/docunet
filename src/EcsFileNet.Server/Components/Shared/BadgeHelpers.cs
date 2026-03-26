using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Components.Shared;

public static class BadgeHelpers
{
    public static string DirectionBadge(DocumentDirection direction) => direction switch
    {
        DocumentDirection.Incoming => "pal-badge-incoming",
        DocumentDirection.Outgoing => "pal-badge-outgoing",
        DocumentDirection.Internal => "pal-badge-neutral",
        _ => "pal-badge-secondary"
    };

    public static string StatusBadge(DocumentStatus status) => status switch
    {
        DocumentStatus.Registered => "pal-badge-info",
        DocumentStatus.Draft => "pal-badge-neutral",
        DocumentStatus.Approved => "pal-badge-approved",
        DocumentStatus.Rejected => "pal-badge-rejected",
        DocumentStatus.Sent => "pal-badge-sent",
        DocumentStatus.ActionRecorded => "pal-badge-warning",
        DocumentStatus.Delivered => "pal-badge-sent",
        _ => "pal-badge-secondary"
    };

    public static string UrgencyBadge(UrgencyLevel urgency) => urgency switch
    {
        UrgencyLevel.Normal => "pal-badge-muted",
        UrgencyLevel.Urgent => "pal-badge-warning",
        UrgencyLevel.VeryUrgent => "pal-badge-danger",
        UrgencyLevel.Custom => "pal-badge-info",
        _ => "pal-badge-muted"
    };

    public static string FormatUrgency(UrgencyLevel urgency) => urgency switch
    {
        UrgencyLevel.Normal => "Normal",
        UrgencyLevel.Urgent => "Urgent",
        UrgencyLevel.VeryUrgent => "Very Urgent",
        UrgencyLevel.Custom => "Custom",
        _ => urgency.ToString()
    };

    public static string DirectionBorderClass(DocumentDirection direction) => direction switch
    {
        DocumentDirection.Incoming => "border-s-dir-incoming",
        DocumentDirection.Outgoing => "border-s-dir-outgoing",
        DocumentDirection.Internal => "border-s-dir-internal",
        _ => ""
    };

    public static string DirectionBorderTopClass(DocumentDirection direction) => direction switch
    {
        DocumentDirection.Incoming => "border-t-dir-incoming",
        DocumentDirection.Outgoing => "border-t-dir-outgoing",
        DocumentDirection.Internal => "border-t-dir-internal",
        _ => ""
    };

    public static string DirectionIcon(DocumentDirection direction) => direction switch
    {
        DocumentDirection.Incoming => "bi-arrow-down-circle",
        DocumentDirection.Outgoing => "bi-arrow-up-circle",
        DocumentDirection.Internal => "bi-arrow-left-right",
        _ => "bi-circle"
    };

    public static string TimelineIcon(TimelineEntryType type) => type switch
    {
        TimelineEntryType.Created => "bi-plus-circle",
        TimelineEntryType.BarcodeStamped => "bi-upc-scan",
        TimelineEntryType.PagePrinted => "bi-printer",
        TimelineEntryType.AdminAction => "bi-shield-check",
        TimelineEntryType.StatusChanged => "bi-arrow-repeat",
        TimelineEntryType.PageReplaced => "bi-file-earmark-arrow-up",
        TimelineEntryType.FileScanUploaded => "bi-upload",
        TimelineEntryType.ReminderSet => "bi-bell",
        TimelineEntryType.LinkedDocument => "bi-link-45deg",
        TimelineEntryType.MetadataEdited => "bi-pencil",
        TimelineEntryType.ActionRecorded => "bi-check2-square",
        TimelineEntryType.DocumentDelivered => "bi-box-arrow-in-right",
        _ => "bi-circle"
    };

    public static string FormatEntryType(TimelineEntryType type) => type switch
    {
        TimelineEntryType.Created => "Created",
        TimelineEntryType.BarcodeStamped => "Barcode Stamped",
        TimelineEntryType.PagePrinted => "Page Printed",
        TimelineEntryType.AdminAction => "Admin Action",
        TimelineEntryType.StatusChanged => "Status Changed",
        TimelineEntryType.PageReplaced => "Page Replaced",
        TimelineEntryType.FileScanUploaded => "File Uploaded",
        TimelineEntryType.ReminderSet => "Reminder Set",
        TimelineEntryType.LinkedDocument => "Document Linked",
        TimelineEntryType.MetadataEdited => "Metadata Edited",
        TimelineEntryType.ActionRecorded => "Action Recorded",
        TimelineEntryType.DocumentDelivered => "Document Delivered",
        _ => type.ToString()
    };
}
