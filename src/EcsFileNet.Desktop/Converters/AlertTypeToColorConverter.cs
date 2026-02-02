using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace EcsFileNet.Desktop.Converters;

/// <summary>
/// Converts alert type string to a color for visual indication.
/// </summary>
public class AlertTypeToColorConverter : IValueConverter
{
    public static readonly AlertTypeToColorConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value?.ToString() switch
        {
            "Overdue" => new SolidColorBrush(Color.Parse("#C42B1C")),    // Red
            "DueSoon" => new SolidColorBrush(Color.Parse("#F7630C")),    // Orange
            "FollowUp" => new SolidColorBrush(Color.Parse("#0078D4")),   // Blue
            _ => new SolidColorBrush(Color.Parse("#666666"))             // Gray
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
