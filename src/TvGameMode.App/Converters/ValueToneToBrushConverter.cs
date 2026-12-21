using System.Globalization;
using System.Windows;
using System.Windows.Data;
using TvGameMode.App.ViewModels.Dashboard;

namespace TvGameMode.App.Converters;

public sealed class ValueToneToBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        Application.Current.TryFindResource(value is ValueTone tone ? BrushKeyOf(tone) : BrushKeyOf(ValueTone.Normal));

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();

    private static string BrushKeyOf(ValueTone tone) =>
        tone switch
        {
            ValueTone.Muted => "TextSecondaryBrush",
            ValueTone.Missing => "WarningBrush",
            ValueTone.Positive => "SuccessBrush",
            _ => "TextPrimaryBrush",
        };
}
