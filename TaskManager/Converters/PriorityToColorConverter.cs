using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using TaskManager.Models;

namespace TaskManager.Converters;

public class PriorityToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not TaskPriority priority)
            return Brushes.Black;

        return priority switch
        {
            TaskPriority.High => new SolidColorBrush(Color.FromRgb(198, 40, 40)),
            TaskPriority.Medium => new SolidColorBrush(Color.FromRgb(239, 108, 0)),
            TaskPriority.Low => new SolidColorBrush(Color.FromRgb(46, 125, 50)),
            _ => Brushes.Black
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}