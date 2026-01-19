using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EcsFileNet.Desktop.Data;
using EcsFileNet.Desktop.Models;
using Microsoft.Extensions.Logging;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Coordinates text extraction for documents, updating the Content field.
/// Also extracts keywords after text extraction for similarity suggestions.
/// Designed to run in background tasks.
/// </summary>
public class DocumentTextExtractor
{
    private readonly ITextExtractionService _textExtraction;
    private readonly IFileStorageService _fileStorage;
    private readonly IDocumentLinkingService _linkingService;
    private readonly ILogger<DocumentTextExtractor> _logger;

    public DocumentTextExtractor(
        ITextExtractionService textExtraction,
        IFileStorageService fileStorage,
        IDocumentLinkingService linkingService,
        ILogger<DocumentTextExtractor> logger)
    {
        _textExtraction = textExtraction;
        _fileStorage = fileStorage;
        _linkingService = linkingService;
        _logger = logger;
    }

    /// <summary>
    /// Extracts text from the document's latest version and updates the Content field.
    /// Also updates OcrStatus to track extraction progress.
    /// </summary>
    /// <param name="document">The document to extract text from.</param>
    /// <param name="dbContext">Database context for saving changes.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task ExtractAndUpdateAsync(
        Document document,
        EcsFileNetDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        var latestVersion = document.Versions
            .OrderByDescending(v => v.VersionNumber)
            .FirstOrDefault();

        if (latestVersion == null)
        {
            _logger.LogDebug("Document {DocumentId} has no versions, skipping extraction", document.Id);
            return;
        }

        if (!_textExtraction.IsSupported(latestVersion.OriginalFileName))
        {
            _logger.LogDebug(
                "File type not supported for extraction: {FileName}",
                latestVersion.OriginalFileName);
            document.OcrStatus = OcrStatus.NotApplicable;
            document.UpdatedAt = DateTime.UtcNow;
            await dbContext.SaveChangesAsync(cancellationToken);
            return;
        }

        var filePath = _fileStorage.GetFullPath(latestVersion.FilePath);

        // Set status to Processing
        document.OcrStatus = OcrStatus.Processing;
        document.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Starting text extraction for document {DocumentId}, file: {FileName}",
            document.Id,
            latestVersion.OriginalFileName);

        try
        {
            var extractedText = await _textExtraction.ExtractTextAsync(filePath, cancellationToken);

            if (!string.IsNullOrWhiteSpace(extractedText))
            {
                document.Content = extractedText;
                document.OcrStatus = OcrStatus.Completed;
                document.UpdatedAt = DateTime.UtcNow;
                await dbContext.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "Text extraction completed for document {DocumentId}: {Length} characters",
                    document.Id,
                    extractedText.Length);

                // Extract keywords for similarity suggestions
                try
                {
                    await _linkingService.UpdateKeywordsAsync(document.Id, extractedText);
                    _logger.LogDebug(
                        "Keywords extracted for document {DocumentId}",
                        document.Id);
                }
                catch (Exception kwEx)
                {
                    // Log but don't fail the whole extraction
                    _logger.LogWarning(kwEx,
                        "Keyword extraction failed for document {DocumentId}",
                        document.Id);
                }
            }
            else
            {
                document.OcrStatus = OcrStatus.Completed;
                document.UpdatedAt = DateTime.UtcNow;
                await dbContext.SaveChangesAsync(cancellationToken);

                _logger.LogWarning(
                    "Text extraction returned empty for document {DocumentId}",
                    document.Id);
            }
        }
        catch (OperationCanceledException)
        {
            // Reset status to Pending on cancellation
            document.OcrStatus = OcrStatus.Pending;
            document.UpdatedAt = DateTime.UtcNow;
            await dbContext.SaveChangesAsync(CancellationToken.None);
            throw;
        }
        catch (Exception ex)
        {
            document.OcrStatus = OcrStatus.Failed;
            document.UpdatedAt = DateTime.UtcNow;
            await dbContext.SaveChangesAsync(CancellationToken.None);

            _logger.LogError(ex, "Text extraction failed for document {DocumentId}", document.Id);
        }
    }
}
