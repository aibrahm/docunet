namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Configuration options for file storage.
/// Binds to the "Storage" section in appsettings.json.
/// </summary>
public class StorageOptions
{
    /// <summary>
    /// Base path for file storage. Empty means use application directory.
    /// In production, this will be a network share path.
    /// </summary>
    public string BasePath { get; set; } = string.Empty;

    /// <summary>
    /// Subfolder for document version files.
    /// </summary>
    public string DocumentsFolder { get; set; } = "Documents";

    /// <summary>
    /// Subfolder for attachment files.
    /// </summary>
    public string AttachmentsFolder { get; set; } = "Attachments";
}
