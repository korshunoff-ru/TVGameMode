using CommunityToolkit.Mvvm.ComponentModel;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.App.ViewModels.Setup;
using TvGameMode.Core.Coordination;

namespace TvGameMode.App.ViewModels.Shell;

public sealed partial class ShellPagesViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSettingsOpen), nameof(IsWizardOpen), nameof(IsHomeOpen))]
    private ShellPage _page;

    public ShellPagesViewModel(
        DashboardViewModel dashboard,
        SettingsViewModel settings,
        SetupWizardViewModel wizard,
        ModeCoordinator coordinator,
        IUiContext ui)
    {
        Dashboard = dashboard;
        Settings = settings;
        Wizard = wizard;
        settings.CloseRequested += (_, _) => ShowHome();
        wizard.Finished += (_, _) => Page = ShellPage.Home;
        coordinator.StateChanged += (_, state) => ui.Post(() => Follow(state));
        ShowHome();
    }

    public DashboardViewModel Dashboard { get; }

    public SettingsViewModel Settings { get; }

    public SetupWizardViewModel Wizard { get; }

    public bool IsHomeOpen => Page == ShellPage.Home;

    public bool IsSettingsOpen => Page == ShellPage.Settings;

    public bool IsWizardOpen => Page == ShellPage.Wizard;

    public void OpenSettings(SettingsPage? page)
    {
        if (IsWizardOpen)
            return;

        if (IsSettingsOpen)
        {
            Settings.Select(page);
            return;
        }

        Settings.Open(page);
        Page = ShellPage.Settings;
    }

    public void ToggleSettings()
    {
        if (IsSettingsOpen)
            ShowHome();
        else
            OpenSettings(null);
    }

    public void GoBack()
    {
        if (IsSettingsOpen)
            ShowHome();
        else if (IsHomeOpen)
            Dashboard.Combo.CancelCommand.Execute(null);
    }

    private void ShowHome()
    {
        if (!Wizard.IsNeeded)
        {
            Page = ShellPage.Home;
            return;
        }

        Wizard.Open();
        Page = ShellPage.Wizard;
    }

    private void Follow(CoordinatorState state)
    {
        if (state.IsSwitching)
            ShowSwitch();
        else if (!state.IsConfigured && IsHomeOpen)
            ShowHome();
    }

    private void ShowSwitch()
    {
        if (IsWizardOpen)
            Wizard.Close();

        Page = ShellPage.Home;
    }
}
