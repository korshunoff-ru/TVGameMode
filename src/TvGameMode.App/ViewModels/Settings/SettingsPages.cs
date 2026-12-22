using TvGameMode.App.ViewModels.Logs;
using TvGameMode.App.ViewModels.SmartTv;

namespace TvGameMode.App.ViewModels.Settings;

public sealed record SettingsPages(
    PlayOnTvViewModel PlayOnTv,
    BackToPcViewModel BackToPc,
    TvConnectionViewModel TvConnection,
    AppPageViewModel App,
    LogsViewModel Log);
