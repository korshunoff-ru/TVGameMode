using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.App.ViewModels.Toasts;

namespace TvGameMode.App.ViewModels.Shell;

public sealed partial class MainWindowViewModel
{
    private readonly ToastCenter _toastCenter;

    public MainWindowViewModel(HeaderViewModel header, ShellPagesViewModel pages, ToastCenter toastCenter)
    {
        Header = header;
        Pages = pages;
        _toastCenter = toastCenter;
        header.WindowActionRequested += (_, action) => WindowActionRequested?.Invoke(this, action);
        header.SettingsToggleRequested += (_, _) => pages.ToggleSettings();
        pages.PropertyChanged += (_, _) => header.IsSettingsOpen = pages.IsSettingsOpen;
        pages.Dashboard.OpenSettingsRequested += (_, page) => pages.OpenSettings(page);
    }

    public event EventHandler<WindowAction>? WindowActionRequested;

    public HeaderViewModel Header { get; }

    public ShellPagesViewModel Pages { get; }

    public ObservableCollection<ToastItem> Toasts => _toastCenter.Toasts;

    public void ShowWindow() => WindowActionRequested?.Invoke(this, WindowAction.Restore);

    public void OpenSettings(SettingsPage? page) => Pages.OpenSettings(page);

    [RelayCommand]
    private void GoBack() => Pages.GoBack();
}
