using TvGameMode.App.Resources;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Dashboard;

public static class HomeMessageFormatter
{
    public static HomeMessage Of(CoordinatorState state, AppSettings settings) =>
        state switch
        {
            { IsSwitching: true } => new HomeMessage(SwitchingTitle(state.TargetMode), string.Empty),
            { IsConfigured: false } => new HomeMessage(Strings.DashboardBannerTitle, MissingText(settings)),
            _ when NeedsConnection(settings) => new HomeMessage(ModeTitle(state.ActiveMode), Strings.HomeSteamLinkNeedsTv, HomeMessageTone.Warning),
            { Status: StatusKind.Warning } => new HomeMessage(ModeTitle(state.ActiveMode), Strings.HomeWarning, HomeMessageTone.Warning),
            { Status: StatusKind.Error } => new HomeMessage(ModeTitle(state.ActiveMode), Strings.HomeError, HomeMessageTone.Error),
            _ => new HomeMessage(ModeTitle(state.ActiveMode), PromiseFormatter.Of(settings, state.ActiveMode)),
        };

    public static bool NeedsConnection(AppSettings settings) => settings.SmartTv.UseSteamLink && !settings.IsTvConnected;

    private static string SwitchingTitle(Mode? target) =>
        target == Mode.Tv ? Strings.HomeSwitchingToTv : Strings.HomeSwitchingToPc;

    private static string ModeTitle(Mode? mode) =>
        mode switch
        {
            Mode.Pc => Strings.HomeOnPc,
            Mode.Tv => Strings.HomeOnTv,
            _ => Strings.HomeUnknown,
        };

    private static string MissingText(AppSettings settings) =>
        SetupBannerViewModel.FormatMissing(SettingsCompleteness.FindMissing(settings));
}
