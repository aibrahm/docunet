using System;
using System.Globalization;
using System.Threading;
using Avalonia.Media;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service implementation for managing application localization and language switching.
/// </summary>
public class LocalizationService : ILocalizationService
{
    private static readonly string[] RtlLanguages = { "ar", "he", "fa", "ur" };
    private CultureInfo _currentCulture;

    /// <inheritdoc />
    public string CurrentLanguage => _currentCulture.TwoLetterISOLanguageName;

    /// <inheritdoc />
    public bool IsRtl => Array.Exists(RtlLanguages, lang =>
        lang.Equals(_currentCulture.TwoLetterISOLanguageName, StringComparison.OrdinalIgnoreCase));

    /// <inheritdoc />
    public FlowDirection CurrentFlowDirection => IsRtl ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

    /// <inheritdoc />
    public event Action? LanguageChanged;

    /// <summary>
    /// Initializes a new instance of <see cref="LocalizationService"/>.
    /// Defaults to system culture, falling back to English if not supported.
    /// </summary>
    public LocalizationService()
    {
        // Try to use system culture, fallback to English
        var systemCulture = CultureInfo.CurrentUICulture;
        var twoLetter = systemCulture.TwoLetterISOLanguageName;

        // Only support English and Arabic for now
        if (twoLetter == "ar" || twoLetter == "en")
        {
            _currentCulture = systemCulture;
        }
        else
        {
            // Default to English
            _currentCulture = new CultureInfo("en");
        }

        // Set the Resources culture on startup
        Resources.Resources.Culture = _currentCulture;
    }

    /// <inheritdoc />
    public void SetLanguage(string cultureCode)
    {
        if (string.IsNullOrWhiteSpace(cultureCode))
        {
            throw new ArgumentException("Culture code cannot be null or empty.", nameof(cultureCode));
        }

        // Normalize the culture code
        var normalizedCode = cultureCode.ToLowerInvariant() switch
        {
            "ar" or "ar-sa" or "ar-eg" => "ar",
            "en" or "en-us" or "en-gb" => "en",
            _ => "en" // Default to English for unsupported languages
        };

        try
        {
            _currentCulture = new CultureInfo(normalizedCode);

            // Update the thread culture
            Thread.CurrentThread.CurrentUICulture = _currentCulture;
            Thread.CurrentThread.CurrentCulture = _currentCulture;

            // Update the Resources static culture
            Resources.Resources.Culture = _currentCulture;

            // Raise the language changed event
            LanguageChanged?.Invoke();
        }
        catch (CultureNotFoundException)
        {
            // If culture not found, default to English
            _currentCulture = new CultureInfo("en");
            Thread.CurrentThread.CurrentUICulture = _currentCulture;
            Thread.CurrentThread.CurrentCulture = _currentCulture;
            Resources.Resources.Culture = _currentCulture;
            LanguageChanged?.Invoke();
        }
    }

    /// <inheritdoc />
    public string GetString(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return string.Empty;
        }

        try
        {
            var value = Resources.Resources.ResourceManager.GetString(key, _currentCulture);
            return value ?? key;
        }
        catch
        {
            // Return the key if resource not found
            return key;
        }
    }
}
