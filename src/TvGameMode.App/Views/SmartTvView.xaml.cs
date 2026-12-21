using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TvGameMode.App.Views;

public partial class SmartTvView : UserControl
{
    public SmartTvView() => InitializeComponent();

    private static bool IsDigits(string? text) => text is not null && text.All(char.IsAsciiDigit);

    private void OnDigitsPreviewTextInput(object sender, TextCompositionEventArgs e) => e.Handled = !IsDigits(e.Text);

    private void OnDigitsPasting(object sender, DataObjectPastingEventArgs e)
    {
        if (!IsDigits(e.DataObject.GetData(DataFormats.UnicodeText) as string))
            e.CancelCommand();
    }
}
