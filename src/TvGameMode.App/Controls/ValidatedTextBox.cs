using System.Windows;
using System.Windows.Controls;

namespace TvGameMode.App.Controls;

public sealed class ValidatedTextBox : TextBox
{
    public static readonly DependencyProperty ErrorTextProperty = DependencyProperty.Register(
        nameof(ErrorText),
        typeof(string),
        typeof(ValidatedTextBox),
        new PropertyMetadata(null, OnErrorTextChanged));

    private static readonly DependencyPropertyKey HasErrorPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(HasError),
        typeof(bool),
        typeof(ValidatedTextBox),
        new PropertyMetadata(false));

    public static readonly DependencyProperty HasErrorProperty = HasErrorPropertyKey.DependencyProperty;

    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    public bool HasError => (bool)GetValue(HasErrorProperty);

    private static void OnErrorTextChanged(DependencyObject source, DependencyPropertyChangedEventArgs e) =>
        source.SetValue(HasErrorPropertyKey, !string.IsNullOrEmpty((string?)e.NewValue));
}
