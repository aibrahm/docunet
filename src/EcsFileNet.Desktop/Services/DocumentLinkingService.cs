using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EcsFileNet.Desktop.Data;
using EcsFileNet.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service for managing document links and generating similarity suggestions.
/// </summary>
public class DocumentLinkingService : IDocumentLinkingService
{
    private readonly EcsFileNetDbContext _dbContext;
    private readonly IKeywordExtractionService _keywordExtraction;

    /// <summary>
    /// Minimum similarity score for suggestions (Jaccard coefficient threshold).
    /// </summary>
    private const double SimilarityThreshold = 0.1;

    public DocumentLinkingService(
        EcsFileNetDbContext dbContext,
        IKeywordExtractionService keywordExtraction)
    {
        _dbContext = dbContext;
        _keywordExtraction = keywordExtraction;
    }

    /// <inheritdoc />
    public async Task<DocumentLink> CreateLinkAsync(Guid sourceId, Guid targetId, LinkType linkType, string? createdBy = null)
    {
        // Validate
        if (sourceId == targetId)
            throw new ArgumentException("Cannot link a document to itself.");

        if (await _dbContext.DocumentLinks.AnyAsync(l =>
            l.SourceDocumentId == sourceId && l.TargetDocumentId == targetId))
        {
            throw new InvalidOperationException("A link between these documents already exists.");
        }

        // Verify both documents exist
        var sourceExists = await _dbContext.Documents.AnyAsync(d => d.Id == sourceId);
        var targetExists = await _dbContext.Documents.AnyAsync(d => d.Id == targetId);

        if (!sourceExists)
            throw new ArgumentException("Source document not found.", nameof(sourceId));
        if (!targetExists)
            throw new ArgumentException("Target document not found.", nameof(targetId));

        var link = new DocumentLink
        {
            Id = Guid.NewGuid(),
            SourceDocumentId = sourceId,
            TargetDocumentId = targetId,
            LinkType = linkType,
            IsAutoSuggested = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        _dbContext.DocumentLinks.Add(link);
        await _dbContext.SaveChangesAsync();

        return link;
    }

    /// <inheritdoc />
    public async Task DeleteLinkAsync(Guid linkId)
    {
        var link = await _dbContext.DocumentLinks.FindAsync(linkId);
        if (link == null)
            return;

        _dbContext.DocumentLinks.Remove(link);
        await _dbContext.SaveChangesAsync();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentLink>> GetLinksForDocumentAsync(Guid documentId)
    {
        return await _dbContext.DocumentLinks
            .AsNoTracking()
            .Include(l => l.SourceDocument)
            .Include(l => l.TargetDocument)
            .Where(l => l.SourceDocumentId == documentId || l.TargetDocumentId == documentId)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task UpdateKeywordsAsync(Guid documentId, string content)
    {
        // Use a transaction for atomicity
        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        try
        {
            // Delete existing keywords for this document
            var existingKeywords = await _dbContext.DocumentKeywords
                .Where(k => k.DocumentId == documentId)
                .ToListAsync();

            _dbContext.DocumentKeywords.RemoveRange(existingKeywords);

            // Extract new keywords
            var keywords = _keywordExtraction.ExtractKeywords(content);

            if (keywords.Count > 0)
            {
                var now = DateTime.UtcNow;
                var newKeywords = keywords.Select(kw => new DocumentKeyword
                {
                    DocumentId = documentId,
                    Keyword = kw.Keyword,
                    Score = kw.Score,
                    CreatedAt = now
                });

                _dbContext.DocumentKeywords.AddRange(newKeywords);
            }

            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentKeyword>> GetKeywordsAsync(Guid documentId)
    {
        return await _dbContext.DocumentKeywords
            .AsNoTracking()
            .Where(k => k.DocumentId == documentId)
            .OrderByDescending(k => k.Score)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentSuggestion>> GetSuggestionsAsync(Guid documentId, int maxSuggestions = 5)
    {
        // Get the document's keywords
        var docKeywords = await _dbContext.DocumentKeywords
            .AsNoTracking()
            .Where(k => k.DocumentId == documentId)
            .Select(k => k.Keyword)
            .ToListAsync();

        if (docKeywords.Count == 0)
            return [];

        // Get existing linked document IDs to exclude them
        var linkedDocIds = await _dbContext.DocumentLinks
            .AsNoTracking()
            .Where(l => l.SourceDocumentId == documentId || l.TargetDocumentId == documentId)
            .Select(l => l.SourceDocumentId == documentId ? l.TargetDocumentId : l.SourceDocumentId)
            .Distinct()
            .ToListAsync();

        // Find other documents with overlapping keywords
        var candidateDocIds = await _dbContext.DocumentKeywords
            .AsNoTracking()
            .Where(k => k.DocumentId != documentId)
            .Where(k => docKeywords.Contains(k.Keyword))
            .Select(k => k.DocumentId)
            .Distinct()
            .ToListAsync();

        // Exclude already linked documents
        candidateDocIds = candidateDocIds.Except(linkedDocIds).ToList();

        if (candidateDocIds.Count == 0)
            return [];

        // Get candidate document info and keywords
        var candidates = await _dbContext.Documents
            .AsNoTracking()
            .Where(d => candidateDocIds.Contains(d.Id))
            .Select(d => new
            {
                d.Id,
                d.ReferenceNumber,
                d.Subject,
                Keywords = d.Keywords.Select(k => k.Keyword).ToList()
            })
            .ToListAsync();

        var docKeywordsSet = docKeywords.ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Calculate similarity and filter by threshold
        var suggestions = candidates
            .Select(c => new
            {
                c.Id,
                c.ReferenceNumber,
                c.Subject,
                Score = _keywordExtraction.CalculateSimilarity(docKeywords, c.Keywords)
            })
            .Where(s => s.Score >= SimilarityThreshold)
            .OrderByDescending(s => s.Score)
            .Take(maxSuggestions)
            .Select(s => new DocumentSuggestion(s.Id, s.ReferenceNumber, s.Subject, s.Score))
            .ToList();

        return suggestions;
    }

    /// <inheritdoc />
    public async Task<bool> CanLinkAsync(Guid sourceId, Guid targetId)
    {
        // Cannot link to self
        if (sourceId == targetId)
            return false;

        // Check if link already exists (in either direction)
        var linkExists = await _dbContext.DocumentLinks
            .AsNoTracking()
            .AnyAsync(l =>
                (l.SourceDocumentId == sourceId && l.TargetDocumentId == targetId) ||
                (l.SourceDocumentId == targetId && l.TargetDocumentId == sourceId));

        return !linkExists;
    }
}
