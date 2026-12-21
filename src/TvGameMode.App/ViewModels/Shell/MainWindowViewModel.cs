using System.Collections.ObjectModel;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Shell;

public sealed class MainWindowViewModel
{
    private readonly ToastCenter _toastCenter;

    public MainWindowViewModel(HeaderViewModel header, StatusBarViewModel statusBar, ShellPagesViewModel pages, ToastCenter toastCenter)
    {
        Header = header;
        StatusBar = statusBar;
        Pages = pages;
        _toastCenter = toastCenter;
        header.WindowActionRequested += (_, action) => WindowActionRequested?.Invoke(this, action);
        header.SettingsToggleRequested += (_, _) => pages.ToggleSettings();
        pages.PropertyChanged += (_, _) => header.IsSettingsOpen = pages.IsSettingsOpen;
        pages.Dashboard.OpenSettingsRequested += (_, tab) => pages.OpenSettings(tab);
    }

    public event EventHandler<WindowAction>? WindowActionRequested;

    public HeaderViewModel Header { get; }

    public StatusBarViewModel StatusBar { get; }

    public ShellPagesViewModel Pages { get; }

    public ObservableCollection<ToastItem> Toasts => _toastCenter.Toasts;

    public void ShowWindow() => WindowActionRequested?.Invoke(this, WindowAction.Restore);

    public void OpenSettings(SettingsTab? tab) => Pages.OpenSettings(tab);
}
