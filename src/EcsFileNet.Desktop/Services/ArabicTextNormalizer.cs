using System.Text.RegularExpressions;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Static utility class for normalizing Arabic text for keyword extraction and similarity matching.
/// </summary>
public static partial class ArabicTextNormalizer
{
    /// <summary>
    /// Regex pattern for Arabic diacritics (tashkeel).
    /// Matches: Fathatan, Dammatan, Kasratan, Fatha, Damma, Kasra, Shadda, Sukun.
    /// </summary>
    [GeneratedRegex(@"[\u064B-\u0652]", RegexOptions.Compiled)]
    private static partial Regex DiacriticsRegex();

    /// <summary>
    /// Normalizes Arabic text by removing diacritics and standardizing character variants.
    /// </summary>
    /// <param name="text">The Arabic text to normalize.</param>
    /// <returns>Normalized text with standardized characters.</returns>
    public static string Normalize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        // Remove diacritics (tashkeel)
        text = DiacriticsRegex().Replace(text, "");

        // Normalize Alif variants to bare Alif
        text = text.Replace('\u0623', '\u0627')   // Alif with Hamza above -> Alif
                   .Replace('\u0625', '\u0627')   // Alif with Hamza below -> Alif
                   .Replace('\u0622', '\u0627')   // Alif with Madda above -> Alif
                   .Replace('\u0671', '\u0627');  // Alif Wasla -> Alif

        // Normalize Taa Marbuta to Haa
        text = text.Replace('\u0629', '\u0647');  // Taa Marbuta -> Haa

        // Normalize Alif Maksura to Ya
        text = text.Replace('\u0649', '\u064A');  // Alif Maksura -> Ya

        // Normalize Hamza variants
        text = text.Replace('\u0624', '\u0648');  // Waw with Hamza above -> Waw
        text = text.Replace('\u0626', '\u064A');  // Ya with Hamza above -> Ya

        return text.Trim();
    }
}
