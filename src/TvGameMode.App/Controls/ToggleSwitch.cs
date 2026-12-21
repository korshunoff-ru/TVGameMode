using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace TvGameMode.App.Controls;

public sealed class ToggleSwitch : ToggleButton
{
    public static readonly DependencyProperty DisabledReasonProperty = DependencyProperty.Register(
        nameof(DisabledReason),
        typeof(string),
        typeof(ToggleSwitch));

    public string? DisabledReason
    {
        get => (string?)GetValue(DisabledReasonProperty);
        set => SetValue(DisabledReasonProperty, value);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
        {
            base.OnKeyDown(e);
            return;
        }

        OnToggle();
        e.Handled = true;
    }
}
