using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Implementation of file storage service.
/// Handles file operations for document versions and attachments.
/// </summary>
public class FileStorageService : IFileStorageService
{
    private readonly StorageOptions _options;
    private readonly string _basePath;

    public FileStorageService(IOptions<StorageOptions> options)
    {
        _options = options.Value;

        // If BasePath is empty, use application directory
        _basePath = string.IsNullOrEmpty(_options.BasePath)
            ? AppContext.BaseDirectory
            : _options.BasePath;
    }

    /// <inheritdoc />
    public async Task<string> SaveDocumentVersionAsync(Guid documentId, int versionNumber, Stream content, string originalFileName)
    {
        var sanitizedFileName = SanitizeFileName(originalFileName);
        var relativePath = Path.Combine(
            _options.DocumentsFolder,
            documentId.ToString(),
            $"{versionNumber}_{sanitizedFileName}");

        var fullPath = GetFullPath(relativePath);
        await SaveFileAsync(fullPath, content);

        return relativePath;
    }

    /// <inheritdoc />
    public async Task<string> SaveAttachmentAsync(Guid documentId, Guid attachmentId, Stream content, string originalFileName)
    {
        var sanitizedFileName = SanitizeFileName(originalFileName);
        var relativePath = Path.Combine(
            _options.AttachmentsFolder,
            documentId.ToString(),
            $"{attachmentId}_{sanitizedFileName}");

        var fullPath = GetFullPath(relativePath);
        await SaveFileAsync(fullPath, content);

        return relativePath;
    }

    /// <inheritdoc />
    public async Task<Stream> GetFileAsync(string filePath)
    {
        var fullPath = GetFullPath(filePath);

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"File not found: {filePath}", filePath);
        }

        // Return a new FileStream - caller is responsible for disposing
        return new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);
    }

    /// <inheritdoc />
    public Task DeleteFileAsync(string filePath)
    {
        var fullPath = GetFullPath(filePath);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public string GetFullPath(string relativePath)
    {
        return Path.Combine(_basePath, relativePath);
    }

    private async Task SaveFileAsync(string fullPath, Stream content)
    {
        // Ensure directory exists
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Save file using async operations
        await using var fileStream = new FileStream(
            fullPath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            4096,
            useAsync: true);

        await content.CopyToAsync(fileStream);
    }

    private static string SanitizeFileName(string fileName)
    {
        // Remove invalid path characters
        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = fileName;

        foreach (var c in invalidChars)
        {
            sanitized = sanitized.Replace(c, '_');
        }

        return sanitized;
    }
}
