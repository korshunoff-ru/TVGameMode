using CommunityToolkit.Mvvm.ComponentModel;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Shell;

public sealed partial class ShellPagesViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isSettingsOpen;

    public ShellPagesViewModel(DashboardViewModel dashboard, SettingsViewModel settings)
    {
        Dashboard = dashboard;
        Settings = settings;
        settings.CloseRequested += (_, _) => IsSettingsOpen = false;
    }

    public DashboardViewModel Dashboard { get; }

    public SettingsViewModel Settings { get; }

    public void OpenSettings(SettingsTab? tab)
    {
        if (IsSettingsOpen)
        {
            Settings.Select(tab);
            return;
        }

        Settings.Open(tab);
        IsSettingsOpen = true;
    }

    public void OpenLog()
    {
        OpenSettings(null);
        Settings.SelectedPage = SettingsPage.Logs;
    }

    public void ToggleSettings()
    {
        if (IsSettingsOpen)
            Settings.CancelCommand.Execute(null);
        else
            OpenSettings(null);
    }
}
