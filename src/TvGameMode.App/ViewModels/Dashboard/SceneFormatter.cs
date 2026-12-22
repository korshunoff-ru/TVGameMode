using System.Globalization;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.SmartTv;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Dashboard;

public static class SceneFormatter
{
    public static string NameOf(AppSettings settings, Mode screen) =>
        screen == Mode.Pc
            ? settings.Displays.Pc?.Name ?? Strings.ProfilePcSubtitleNone
            : TvNameOf(settings);

    public static string? CaptionOf(AppSettings settings, Mode screen)
    {
        if (settings.SmartTv.IsStreaming)
            return screen == Mode.Tv ? Strings.SceneSteamLink : Strings.SceneUntouched;

        var profile = screen == Mode.Tv ? settings.TvProfile : settings.PcProfile;
        return (profile.Audio, profile.Volume) switch
        {
            (null, _) => null,
            ({ } audio, VolumeSetting.Level level) => string.Format(CultureInfo.CurrentCulture, Strings.SceneSoundWithVolume, audio.Name, level.Percent),
            ({ } audio, _) => string.Format(CultureInfo.CurrentCulture, Strings.SceneSound, audio.Name),
        };
    }

    public static bool IsLit(AppSettings settings, Mode screen, Mode? activeMode)
    {
        if (activeMode is not { } active)
            return false;

        if (settings.SmartTv.IsStreaming)
            return screen == active || (screen == Mode.Pc && !settings.SmartTv.TurnOffPcMonitor);

        var topology = active == Mode.Tv ? settings.TvProfile.Topology : settings.PcProfile.Topology;
        return topology switch
        {
            Topology.Internal => screen == Mode.Pc,
            Topology.External => screen == Mode.Tv,
            _ => true,
        };
    }

    private static string TvNameOf(AppSettings settings) =>
        settings.SmartTv.IsStreaming
            ? TvDisplayName.Of(settings.SmartTv)
            : settings.Displays.Tv?.Name ?? Strings.ProfileTvSubtitleNone;
}
