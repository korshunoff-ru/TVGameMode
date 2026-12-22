using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Settings;

public sealed class InstalledPathsFiller(ISteamService steam, IAdbToolchain toolchain)
{
    public AppSettings Fill(AppSettings settings) =>
        settings with
        {
            Steam = settings.Steam with { Path = settings.Steam.Path ?? steam.FindExecutable() },
            SmartTv = settings.SmartTv with
            {
                Adb = settings.SmartTv.Adb with { Path = settings.SmartTv.Adb.Path ?? toolchain.FindDownloaded() },
            },
        };
}
