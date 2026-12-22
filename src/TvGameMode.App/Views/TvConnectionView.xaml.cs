using System.Windows.Controls;
using TvGameMode.App.ViewModels.SmartTv;

namespace TvGameMode.App.Views;

public partial class TvConnectionView : UserControl
{
    public TvConnectionView()
    {
        InitializeComponent();
        IsVisibleChanged += (_, _) => RefreshActiveInput();
    }

    private void RefreshActiveInput()
    {
        if (IsVisible && DataContext is TvConnectionViewModel { IsConnected: true } connection)
            connection.Parameters.RefreshActiveInputCommand.Execute(null);
    }
}
