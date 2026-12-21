using System.Windows;
using System.Windows.Controls;
using TvGameMode.App.Resources;

namespace TvGameMode.App.Controls;

public sealed class DeviceDropdown : ComboBox
{
    public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
        nameof(Placeholder),
        typeof(string),
        typeof(DeviceDropdown),
        new PropertyMetadata(Strings.DropdownNotSelected));

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }
}
