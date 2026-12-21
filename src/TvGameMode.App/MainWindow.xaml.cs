using System.Windows;
using System.Windows.Interop;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.ViewModels.Shell;

namespace TvGameMode.App;

public partial class MainWindow : Window
{
    private const int NonClientLeftButtonDoubleClick = 0x00A3;

    private readonly WindowVisibilityState _visibility;

    public MainWindow(MainWindowViewModel viewModel, WindowVisibilityState visibility)
    {
        _visibility = visibility;
        InitializeComponent();
        DataContext = viewModel;
        viewModel.WindowActionRequested += OnWindowActionRequested;
        StateChanged += OnStateChanged;
        IsVisibleChanged += (_, _) => UpdateVisibility();
        SourceInitialized += OnSourceInitialized;
    }

    private void OnSourceInitialized(object? sender, EventArgs e) =>
        HwndSource.FromHwnd(new WindowInteropHelper(this).Handle)?.AddHook(IgnoreCaptionDoubleClick);

    private static IntPtr IgnoreCaptionDoubleClick(IntPtr window, int message, IntPtr wordParameter, IntPtr longParameter, ref bool handled)
    {
        handled = message == NonClientLeftButtonDoubleClick;
        return IntPtr.Zero;
    }

    private void OnStateChanged(object? sender, EventArgs e)
    {
        if (WindowState == WindowState.Maximized)
            WindowState = WindowState.Normal;

        UpdateVisibility();
    }

    private void OnWindowActionRequested(object? sender, WindowAction action)
    {
        switch (action)
        {
            case WindowAction.Minimize:
                WindowState = WindowState.Minimized;
                break;
            case WindowAction.HideToTray:
                Hide();
                break;
            default:
                Restore();
                break;
        }
    }

    private void Restore()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
    }

    private void UpdateVisibility() => _visibility.Update(!IsVisible || WindowState == WindowState.Minimized);
}
