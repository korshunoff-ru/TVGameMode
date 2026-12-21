using System.Windows;
using System.Windows.Controls;

namespace TvGameMode.App.Controls;

public sealed class SegmentedControl : ListBox
{
    public static readonly DependencyProperty DisabledReasonProperty = DependencyProperty.Register(
        nameof(DisabledReason),
        typeof(string),
        typeof(SegmentedControl));

    public string? DisabledReason
    {
        get => (string?)GetValue(DisabledReasonProperty);
        set => SetValue(DisabledReasonProperty, value);
    }
}
