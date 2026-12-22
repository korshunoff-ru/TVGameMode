using System.Windows;
using System.Windows.Threading;

namespace TvGameMode.App.Views;

public partial class TrayNoticeWindow : Window
{
    private static readonly TimeSpan VisibleTime = TimeSpan.FromSeconds(8);

    private readonly DispatcherTimer _timer = new() { Interval = VisibleTime };

    public TrayNoticeWindow()
    {
        InitializeComponent();
        SizeChanged += (_, _) => MoveToTray();
        MouseLeftButtonUp += (_, _) => Close();
        Closed += (_, _) => _timer.Stop();
        _timer.Tick += (_, _) => Close();
        _timer.Start();
    }

    private void MoveToTray()
    {
        var area = SystemParameters.WorkArea;
        Left = area.Right - ActualWidth;
        Top = area.Bottom - ActualHeight;
    }
}
