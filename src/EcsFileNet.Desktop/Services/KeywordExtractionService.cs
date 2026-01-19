using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Extracts keywords from document text using TF scoring with Arabic stop word filtering.
/// </summary>
public partial class KeywordExtractionService : IKeywordExtractionService
{
    private readonly HashSet<string> _stopWords;

    /// <summary>
    /// Regex pattern to extract word sequences (Unicode letters).
    /// </summary>
    [GeneratedRegex(@"[\p{L}]+", RegexOptions.Compiled)]
    private static partial Regex WordRegex();

    public KeywordExtractionService()
    {
        _stopWords = LoadStopWords();
    }

    private static HashSet<string> LoadStopWords()
    {
        var assembly = typeof(KeywordExtractionService).Assembly;
        var resourceName = "EcsFileNet.Desktop.Resources.arabic-stopwords.txt";

        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        using var reader = new StreamReader(stream);
        var words = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        while (reader.ReadLine() is { } line)
        {
            var trimmed = line.Trim();
            if (string.IsNullOrEmpty(trimmed))
                continue;

            var normalized = ArabicTextNormalizer.Normalize(trimmed);
            if (!string.IsNullOrEmpty(normalized))
                words.Add(normalized);
        }

        return words;
    }

    /// <inheritdoc />
    public IReadOnlyList<KeywordScore> ExtractKeywords(string text, int maxKeywords = 10)
    {
        if (string.IsNullOrWhiteSpace(text))
            return [];

        var normalized = ArabicTextNormalizer.Normalize(text);

        // Tokenize - extract word sequences
        var tokens = WordRegex().Matches(normalized)
            .Select(m => m.Value.ToLowerInvariant())
            .Where(t => t.Length > 2) // Skip very short words
            .Where(t => !_stopWords.Contains(t))
            .ToList();

        if (tokens.Count == 0)
            return [];

        // Calculate term frequency
        var termFreq = tokens
            .GroupBy(t => t)
            .ToDictionary(g => g.Key, g => (double)g.Count() / tokens.Count);

        // Return top keywords by frequency
        return termFreq
            .OrderByDescending(kvp => kvp.Value)
            .Take(maxKeywords)
            .Select(kvp => new KeywordScore(kvp.Key, kvp.Value))
            .ToList();
    }

    /// <inheritdoc />
    public double CalculateSimilarity(IEnumerable<string> keywords1, IEnumerable<string> keywords2)
    {
        var set1 = keywords1.Select(k => k.ToLowerInvariant()).ToHashSet();
        var set2 = keywords2.Select(k => k.ToLowerInvariant()).ToHashSet();

        if (set1.Count == 0 || set2.Count == 0)
            return 0;

        var intersection = set1.Intersect(set2).Count();
        var union = set1.Union(set2).Count();

        return union == 0 ? 0 : (double)intersection / union;
    }
}
