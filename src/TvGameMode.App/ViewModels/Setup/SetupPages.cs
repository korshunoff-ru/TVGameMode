using TvGameMode.App.ViewModels.SmartTv;

namespace TvGameMode.App.ViewModels.Setup;

public sealed record SetupPages(
    WelcomeViewModel Welcome,
    SetupScreensViewModel Screens,
    SetupComboViewModel Combo,
    TvConnectionViewModel Connection,
    SetupFinishViewModel Finish);
