using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace EcsFileNet.Desktop.Converters;

/// <summary>
/// Converts alert type string to a color for visual indication.
/// Uses theme resources when available, falls back to hardcoded values.
/// </summary>
public class AlertTypeToColorConverter : IValueConverter
{
    public static readonly AlertTypeToColorConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var key = value?.ToString() switch
        {
            "Overdue" => "PalDangerBrush",
            "DueSoon" => "PalWarningBrush",
            "FollowUp" => "PalAccentBrush",
            _ => null
        };

        if (key != null && Application.Current?.TryFindResource(key, out var resource) == true && resource is ISolidColorBrush brush)
            return brush;

        return value?.ToString() switch
        {
            "Overdue" => new SolidColorBrush(Color.Parse("#CF3B3B")),
            "DueSoon" => new SolidColorBrush(Color.Parse("#D68A00")),
            "FollowUp" => new SolidColorBrush(Color.Parse("#4B8BBE")),
            _ => new SolidColorBrush(Color.Parse("#656D76"))
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
