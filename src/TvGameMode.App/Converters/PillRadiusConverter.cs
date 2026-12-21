using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace TvGameMode.App.Converters;

public sealed class PillRadiusConverter : IValueConverter
{
    private const double Half = 0.5;

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        new CornerRadius(value is double height ? height * Half : 0);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
