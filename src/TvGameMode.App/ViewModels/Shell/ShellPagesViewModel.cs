using CommunityToolkit.Mvvm.ComponentModel;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.Core.Coordination;

namespace TvGameMode.App.ViewModels.Shell;

public sealed partial class ShellPagesViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isSettingsOpen;

    public ShellPagesViewModel(DashboardViewModel dashboard, SettingsViewModel settings, ModeCoordinator coordinator, IUiContext ui)
    {
        Dashboard = dashboard;
        Settings = settings;
        settings.CloseRequested += (_, _) => IsSettingsOpen = false;
        coordinator.StateChanged += (_, state) => ui.Post(() => ShowSwitch(state));
    }

    public DashboardViewModel Dashboard { get; }

    public SettingsViewModel Settings { get; }

    public void OpenSettings(SettingsPage? page)
    {
        if (IsSettingsOpen)
        {
            Settings.Select(page);
            return;
        }

        Settings.Open(page);
        IsSettingsOpen = true;
    }

    public void ToggleSettings()
    {
        if (IsSettingsOpen)
            IsSettingsOpen = false;
        else
            OpenSettings(null);
    }

    public void GoBack()
    {
        if (IsSettingsOpen)
            IsSettingsOpen = false;
        else
            Dashboard.Combo.CancelCommand.Execute(null);
    }

    private void ShowSwitch(CoordinatorState state)
    {
        if (state.IsSwitching)
            IsSettingsOpen = false;
    }
}
