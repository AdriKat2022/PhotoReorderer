using System.Globalization;
using System.Windows.Data;
using PhotoSequence.App.Enums;

namespace PhotoSequence.App.Converters;

public sealed class PhotoSortModeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is PhotoSortMode mode
            ? mode.GetDisplayName()
            : "Filename";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}