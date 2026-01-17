namespace EcsFileNet.Desktop.Models;

/// <summary>
/// Represents a search result with content preview.
/// </summary>
public class SearchResult
{
    /// <summary>
    /// The matching document.
    /// </summary>
    public Document Document { get; set; } = null!;

    /// <summary>
    /// Preview of the matched content (~200 characters around match).
    /// </summary>
    public string? ContentPreview { get; set; }

    /// <summary>
    /// Gets a truncated preview of the document content for display.
    /// </summary>
    /// <param name="maxLength">Maximum length of preview (default 200).</param>
    /// <returns>Truncated content or null if no content.</returns>
    public static string? GetContentPreview(Document document, int maxLength = 200)
    {
        if (string.IsNullOrWhiteSpace(document.Content))
        {
            return null;
        }

        var content = document.Content.Trim();

        if (content.Length <= maxLength)
        {
            return content;
        }

        // Truncate and add ellipsis
        return content.Substring(0, maxLength).TrimEnd() + "...";
    }

    /// <summary>
    /// Gets a preview of content around a search term match.
    /// </summary>
    /// <param name="document">The document to get preview from.</param>
    /// <param name="searchTerm">The search term to find.</param>
    /// <param name="contextLength">Characters to show before/after match (default 100).</param>
    /// <returns>Content preview with match context or null if no match.</returns>
    public static string? GetMatchPreview(Document document, string searchTerm, int contextLength = 100)
    {
        if (string.IsNullOrWhiteSpace(document.Content) || string.IsNullOrWhiteSpace(searchTerm))
        {
            return GetContentPreview(document);
        }

        var content = document.Content;
        var matchIndex = content.IndexOf(searchTerm, System.StringComparison.OrdinalIgnoreCase);

        if (matchIndex < 0)
        {
            // No match in content, check subject
            if (document.Subject.Contains(searchTerm, System.StringComparison.OrdinalIgnoreCase))
            {
                return GetContentPreview(document);
            }
            return null;
        }

        // Calculate start and end positions for context
        var start = System.Math.Max(0, matchIndex - contextLength);
        var end = System.Math.Min(content.Length, matchIndex + searchTerm.Length + contextLength);

        var preview = content.Substring(start, end - start);

        // Add ellipsis if truncated
        if (start > 0)
        {
            preview = "..." + preview;
        }
        if (end < content.Length)
        {
            preview = preview + "...";
        }

        return preview;
    }
}
