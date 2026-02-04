using System;
using Avalonia.Media;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service for managing application localization and language switching.
/// </summary>
public interface ILocalizationService
{
    /// <summary>
    /// Gets the current language code (e.g., "en" or "ar").
    /// </summary>
    string CurrentLanguage { get; }

    /// <summary>
    /// Gets whether the current language uses RTL (Right-to-Left) layout.
    /// </summary>
    bool IsRtl { get; }

    /// <summary>
    /// Gets the current FlowDirection based on RTL setting.
    /// </summary>
    FlowDirection CurrentFlowDirection { get; }

    /// <summary>
    /// Event raised when the language changes.
    /// </summary>
    event Action? LanguageChanged;

    /// <summary>
    /// Sets the application language.
    /// </summary>
    /// <param name="cultureCode">Culture code ("en" for English, "ar" for Arabic).</param>
    void SetLanguage(string cultureCode);

    /// <summary>
    /// Gets a localized string by key.
    /// </summary>
    /// <param name="key">The resource key.</param>
    /// <returns>The localized string, or the key if not found.</returns>
    string GetString(string key);
}
