using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TvGameMode.App.ViewModels.SmartTv;

namespace TvGameMode.App.Views;

public partial class SmartTvView : UserControl
{
    public SmartTvView()
    {
        InitializeComponent();
        IsVisibleChanged += (_, _) => RefreshActiveInput();
        DataContextChanged += (_, _) => RefreshActiveInput();
    }

    private void OnMethodChanged(object sender, SelectionChangedEventArgs e) => RefreshActiveInput();

    private void RefreshActiveInput()
    {
        if (IsVisible && DataContext is SmartTvViewModel viewModel)
            viewModel.RefreshActiveInputCommand.Execute(null);
    }

    private static bool IsDigits(string? text) => text is not null && text.All(char.IsAsciiDigit);

    private void OnDigitsPreviewTextInput(object sender, TextCompositionEventArgs e) => e.Handled = !IsDigits(e.Text);

    private void OnDigitsPasting(object sender, DataObjectPastingEventArgs e)
    {
        if (!IsDigits(e.DataObject.GetData(DataFormats.UnicodeText) as string))
            e.CancelCommand();
    }
}
