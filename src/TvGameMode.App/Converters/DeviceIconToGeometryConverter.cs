using System.Globalization;
using System.Windows;
using System.Windows.Data;
using TvGameMode.App.ViewModels.Common;

namespace TvGameMode.App.Converters;

public sealed class DeviceIconToGeometryConverter : IValueConverter
{
    private const string ResourcePrefix = "Icon";

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is DeviceIcon and not DeviceIcon.None
            ? Application.Current.TryFindResource(ResourcePrefix + value)
            : null;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
