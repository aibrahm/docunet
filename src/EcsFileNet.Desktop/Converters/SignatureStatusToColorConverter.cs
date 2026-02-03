using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace EcsFileNet.Desktop.Converters;

/// <summary>
/// Converts signature status string to a color for visual indication.
/// </summary>
public class SignatureStatusToColorConverter : IValueConverter
{
    public static readonly SignatureStatusToColorConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value?.ToString() switch
        {
            "Signed" => new SolidColorBrush(Color.Parse("#107C10")),    // Green
            "Pending" => new SolidColorBrush(Color.Parse("#F7630C")),   // Orange
            "Rejected" => new SolidColorBrush(Color.Parse("#C42B1C")),  // Red
            "Expired" => new SolidColorBrush(Color.Parse("#666666")),   // Gray
            _ => new SolidColorBrush(Color.Parse("#666666"))            // Gray
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
