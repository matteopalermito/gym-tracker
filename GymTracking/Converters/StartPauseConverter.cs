using System.Globalization;

namespace GymTracking.Converters;

/// <summary>Converts IsRunning bool to a "Pause"/"Start" button label.</summary>
public class StartPauseConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is true ? "Pause" : "Start";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
