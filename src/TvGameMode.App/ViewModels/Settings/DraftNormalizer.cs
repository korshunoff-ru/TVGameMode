using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Settings;

public static class DraftNormalizer
{
    public static AppSettings Normalize(AppSettings settings, IReadOnlyList<MonitorInfo> connected) =>
        settings with
        {
            PcProfile = NormalizeProfile(settings.PcProfile, Find(connected, settings.Displays.Pc)),
            TvProfile = NormalizeProfile(settings.TvProfile, Find(connected, settings.Displays.Tv)),
        };

    private static MonitorInfo? Find(IReadOnlyList<MonitorInfo> connected, MonitorSelection? selection) =>
        selection is null ? null : connected.FirstOrDefault(monitor => monitor.Id == selection.Id);

    private static ProfileSettings NormalizeProfile(ProfileSettings profile, MonitorInfo? monitor)
    {
        if (monitor is null)
            return profile;

        var supportsMode = profile.Resolution is null || monitor.Modes.Any(mode => IsSame(mode, profile));
        var withMode = supportsMode ? profile : profile with { Resolution = null, RefreshHz = null };
        return monitor.SupportsHdr ? withMode : withMode with { Hdr = HdrSetting.Keep };
    }

    private static bool IsSame(VideoMode mode, ProfileSettings profile) =>
        mode.Resolution == profile.Resolution && mode.RefreshHz == profile.RefreshHz;
}
