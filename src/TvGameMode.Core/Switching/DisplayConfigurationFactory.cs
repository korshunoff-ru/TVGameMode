using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Switching;

public static class DisplayConfigurationFactory
{
    public static bool TryCreate(AppSettings settings, Mode target, out DisplayConfiguration configuration)
    {
        configuration = null!;
        if (settings.Displays is not { Pc: { } pc, Tv: { } tv })
            return false;

        var profile = target == Mode.Tv ? settings.TvProfile : settings.PcProfile;
        configuration = new DisplayConfiguration
        {
            Topology = profile.Topology,
            PcMonitor = pc.Id,
            TvMonitor = tv.Id,
            PrimaryMonitor = ChoosePrimary(profile, target, pc.Id, tv.Id),
            TargetMonitor = target == Mode.Tv ? tv.Id : pc.Id,
            Mode = ChooseMode(profile),
            Hdr = profile.Hdr,
        };
        return true;
    }

    private static MonitorId ChoosePrimary(ProfileSettings profile, Mode target, MonitorId pc, MonitorId tv) =>
        profile.Topology switch
        {
            Topology.Internal => pc,
            Topology.External => tv,
            _ => target == Mode.Tv && profile.TvIsPrimary ? tv : pc,
        };

    private static VideoMode? ChooseMode(ProfileSettings profile) =>
        profile is { Resolution: { } resolution, RefreshHz: { } refreshHz } ? new VideoMode(resolution, refreshHz) : null;
}
