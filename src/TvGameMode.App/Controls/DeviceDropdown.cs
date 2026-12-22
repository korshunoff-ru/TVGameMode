using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using TvGameMode.App.ViewModels.Common;

namespace TvGameMode.App.Controls;

public sealed class DeviceDropdown : ComboBox
{
    public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
        nameof(Placeholder),
        typeof(string),
        typeof(DeviceDropdown));

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
    {
        base.OnItemsChanged(e);
        if (SelectedItem is null && FindOption(SelectedValue) is { } option)
            SetCurrentValue(SelectedItemProperty, option);
    }

    private DeviceOption? FindOption(object? id) =>
        id is null ? null : Items.OfType<DeviceOption>().FirstOrDefault(option => Equals(option.Id, id));
}
