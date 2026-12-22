namespace TvGameMode.App.ViewModels.SmartTv;

public sealed record SmartTvParts(
    TvDiscoveryViewModel Discovery,
    TvPairingViewModel Pairing,
    TvTestsViewModel Tests,
    AdbToolsViewModel AdbTools,
    TvInputProbe InputProbe,
    TvSteamLinkProbe SteamLinkProbe);
