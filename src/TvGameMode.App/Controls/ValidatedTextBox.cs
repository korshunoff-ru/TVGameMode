using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TvGameMode.App.Controls;

public sealed class ValidatedTextBox : TextBox
{
    public static readonly DependencyProperty ErrorTextProperty = DependencyProperty.Register(
        nameof(ErrorText),
        typeof(string),
        typeof(ValidatedTextBox),
        new PropertyMetadata(null, OnErrorTextChanged));

    public static readonly DependencyProperty LabelProperty = DependencyProperty.Register(
        nameof(Label),
        typeof(string),
        typeof(ValidatedTextBox));

    public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
        nameof(Placeholder),
        typeof(string),
        typeof(ValidatedTextBox));

    public static readonly DependencyProperty AcceptsOnlyDigitsProperty = DependencyProperty.Register(
        nameof(AcceptsOnlyDigits),
        typeof(bool),
        typeof(ValidatedTextBox));

    private static readonly DependencyPropertyKey HasErrorPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(HasError),
        typeof(bool),
        typeof(ValidatedTextBox),
        new PropertyMetadata(false));

    public static readonly DependencyProperty HasErrorProperty = HasErrorPropertyKey.DependencyProperty;

    public ValidatedTextBox() => DataObject.AddPastingHandler(this, OnPasting);

    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public string? Placeholder
    {
        get => (string?)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    public bool AcceptsOnlyDigits
    {
        get => (bool)GetValue(AcceptsOnlyDigitsProperty);
        set => SetValue(AcceptsOnlyDigitsProperty, value);
    }

    public bool HasError => (bool)GetValue(HasErrorProperty);

    protected override void OnPreviewTextInput(TextCompositionEventArgs e)
    {
        e.Handled = !IsAllowed(e.Text);
        base.OnPreviewTextInput(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            GetBindingExpression(TextProperty)?.UpdateSource();

        base.OnKeyDown(e);
    }

    private static void OnErrorTextChanged(DependencyObject source, DependencyPropertyChangedEventArgs e) =>
        source.SetValue(HasErrorPropertyKey, !string.IsNullOrEmpty((string?)e.NewValue));

    private void OnPasting(object sender, DataObjectPastingEventArgs e)
    {
        if (!IsAllowed(e.DataObject.GetData(DataFormats.UnicodeText) as string))
            e.CancelCommand();
    }

    private bool IsAllowed(string? text) => !AcceptsOnlyDigits || (text is not null && text.All(char.IsAsciiDigit));
}
