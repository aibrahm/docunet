using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace EcsFileNet.Desktop.Converters;

/// <summary>
/// Converts signature status string to a color for visual indication.
/// Uses theme resources when available, falls back to hardcoded values.
/// </summary>
public class SignatureStatusToColorConverter : IValueConverter
{
    public static readonly SignatureStatusToColorConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var key = value?.ToString() switch
        {
            "Signed" => "PalSuccessBrush",
            "Pending" => "PalWarningBrush",
            "Rejected" => "PalDangerBrush",
            _ => null
        };

        if (key != null && Application.Current?.TryFindResource(key, out var resource) == true && resource is ISolidColorBrush brush)
            return brush;

        return value?.ToString() switch
        {
            "Signed" => new SolidColorBrush(Color.Parse("#2E8B57")),
            "Pending" => new SolidColorBrush(Color.Parse("#D68A00")),
            "Rejected" => new SolidColorBrush(Color.Parse("#CF3B3B")),
            _ => new SolidColorBrush(Color.Parse("#656D76"))
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
