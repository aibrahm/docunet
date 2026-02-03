using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace EcsFileNet.Desktop.Converters;

/// <summary>
/// Converts a string to boolean by comparing with a parameter value.
/// Returns true if the value equals the parameter.
/// </summary>
public class StringEqualsConverter : IValueConverter
{
    public static readonly StringEqualsConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value == null && parameter == null)
            return true;

        var stringValue = value?.ToString();
        var stringParameter = parameter?.ToString();

        return string.Equals(stringValue, stringParameter, StringComparison.OrdinalIgnoreCase);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
