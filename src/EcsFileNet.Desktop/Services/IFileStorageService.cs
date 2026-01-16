using System;
using System.IO;
using System.Threading.Tasks;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service interface for file storage operations.
/// Handles saving and retrieving document versions and attachments.
/// </summary>
public interface IFileStorageService
{
    /// <summary>
    /// Saves a document version file to storage.
    /// </summary>
    /// <param name="documentId">The document's unique identifier.</param>
    /// <param name="versionNumber">The version number of the document.</param>
    /// <param name="content">The file content stream.</param>
    /// <param name="originalFileName">The original file name.</param>
    /// <returns>The relative path where the file was saved.</returns>
    Task<string> SaveDocumentVersionAsync(Guid documentId, int versionNumber, Stream content, string originalFileName);

    /// <summary>
    /// Saves an attachment file to storage.
    /// </summary>
    /// <param name="documentId">The parent document's unique identifier.</param>
    /// <param name="attachmentId">The attachment's unique identifier.</param>
    /// <param name="content">The file content stream.</param>
    /// <param name="originalFileName">The original file name.</param>
    /// <returns>The relative path where the file was saved.</returns>
    Task<string> SaveAttachmentAsync(Guid documentId, Guid attachmentId, Stream content, string originalFileName);

    /// <summary>
    /// Retrieves a file from storage.
    /// </summary>
    /// <param name="filePath">The relative path of the file.</param>
    /// <returns>A stream containing the file contents.</returns>
    Task<Stream> GetFileAsync(string filePath);

    /// <summary>
    /// Deletes a file from storage.
    /// </summary>
    /// <param name="filePath">The relative path of the file to delete.</param>
    Task DeleteFileAsync(string filePath);

    /// <summary>
    /// Gets the full absolute path for a relative file path.
    /// </summary>
    /// <param name="relativePath">The relative path.</param>
    /// <returns>The full absolute path.</returns>
    string GetFullPath(string relativePath);
}
