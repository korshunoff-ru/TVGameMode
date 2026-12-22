using CommunityToolkit.Mvvm.ComponentModel;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.App.Services;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Steam;

namespace TvGameMode.App.ViewModels.Shell;

public sealed partial class StatusBarViewModel : ObservableObject, ILanguageAware
{
    private readonly ModeCoordinator _coordinator;
    private readonly SteamStatusPoller _steam;
    private readonly IUiContext _ui;

    [ObservableProperty]
    private string _statusText = Strings.StatusReady;

    [ObservableProperty]
    private StatusKind _statusKind = StatusKind.Ok;

    [ObservableProperty]
    private string _steamText = Strings.SteamNotRunning;

    public StatusBarViewModel(ModeCoordinator coordinator, SteamStatusPoller steam, IUiContext ui)
    {
        _coordinator = coordinator;
        _steam = steam;
        _ui = ui;
        _coordinator.StateChanged += (_, _) => _ui.Post(Refresh);
        _steam.StateChanged += (_, _) => _ui.Post(Refresh);
        Refresh();
    }

    public void OnLanguageChanged() => Refresh();

    private void Refresh()
    {
        var state = _coordinator.State;
        (StatusKind, StatusText) = Describe(state);
        SteamText = _steam.State switch
        {
            SteamState.Running => Strings.SteamRunning,
            SteamState.BigPicture => Strings.SteamBigPicture,
            _ => Strings.SteamNotRunning,
        };
    }

    private static (StatusKind Kind, string Text) Describe(CoordinatorState state) =>
        state switch
        {
            { IsSwitching: true } => (StatusKind.Busy, Strings.StatusSwitching),
            { IsConfigured: false } => (StatusKind.Warning, Strings.StatusSetupRequired),
            { Status: StatusKind.Warning } => (StatusKind.Warning, Strings.StatusWarnings),
            { Status: StatusKind.Error } => (StatusKind.Error, Strings.StatusError),
            _ => (StatusKind.Ok, Strings.StatusReady),
        };
}
