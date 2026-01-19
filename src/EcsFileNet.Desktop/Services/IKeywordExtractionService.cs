using System.Collections.Generic;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// A keyword with its term frequency score.
/// </summary>
/// <param name="Keyword">The normalized keyword text.</param>
/// <param name="Score">The term frequency score (0-1 range).</param>
public record KeywordScore(string Keyword, double Score);

/// <summary>
/// Service for extracting keywords from document text and calculating similarity.
/// </summary>
public interface IKeywordExtractionService
{
    /// <summary>
    /// Extracts top keywords from text using TF scoring.
    /// </summary>
    /// <param name="text">The text to extract keywords from.</param>
    /// <param name="maxKeywords">Maximum keywords to return (default 10).</param>
    /// <returns>List of keywords with their TF scores, ordered by score descending.</returns>
    IReadOnlyList<KeywordScore> ExtractKeywords(string text, int maxKeywords = 10);

    /// <summary>
    /// Calculates Jaccard similarity between two keyword sets.
    /// </summary>
    /// <param name="keywords1">First set of keywords.</param>
    /// <param name="keywords2">Second set of keywords.</param>
    /// <returns>Jaccard similarity coefficient (0-1 range, where 1 is identical).</returns>
    double CalculateSimilarity(IEnumerable<string> keywords1, IEnumerable<string> keywords2);
}
