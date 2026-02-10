using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace Workbench.App.Converters;

/// <summary>
/// Converts an int (0=Fit, 1=Actual, 2=Fill) to Stretch enum.
/// </summary>
public class ImageStretchConverter : IValueConverter
{
    public static readonly ImageStretchConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int mode)
        {
            return mode switch
            {
                0 => Stretch.Uniform,      // Fit
                1 => Stretch.None,         // Actual size
                2 => Stretch.UniformToFill, // Fill
                _ => Stretch.Uniform
            };
        }
        return Stretch.Uniform;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
