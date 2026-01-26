using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// File service for downloading files from the server API.
/// Provides secure file download through HTTP.
/// </summary>
public class ApiFileService
{
    private readonly ApiClient _apiClient;

    public ApiFileService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <summary>
    /// Downloads a document version file from the server.
    /// </summary>
    /// <param name="versionId">The ID of the version to download.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A stream containing the file content.</returns>
    public async Task<Stream> DownloadVersionAsync(Guid versionId, CancellationToken cancellationToken = default)
    {
        return await _apiClient.GetStreamAsync($"api/files/versions/{versionId}", cancellationToken);
    }

    /// <summary>
    /// Downloads an attachment file from the server.
    /// </summary>
    /// <param name="attachmentId">The ID of the attachment to download.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A stream containing the file content.</returns>
    public async Task<Stream> DownloadAttachmentAsync(Guid attachmentId, CancellationToken cancellationToken = default)
    {
        return await _apiClient.GetStreamAsync($"api/files/attachments/{attachmentId}", cancellationToken);
    }
}
