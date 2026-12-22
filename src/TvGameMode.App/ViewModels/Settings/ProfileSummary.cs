using System.Globalization;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Settings;

public static class ProfileSummary
{
    private const string Separator = ", ";

    public static string Of(ProfileSettings profile) =>
        string.Join(Separator, Parts(profile).OfType<string>());

    private static IEnumerable<string?> Parts(ProfileSettings profile)
    {
        yield return TopologyLabels.Of(profile.Topology);
        yield return ResolutionText(profile);
        yield return profile.Hdr switch
        {
            HdrSetting.On => Strings.SummaryHdrOn,
            HdrSetting.Off => Strings.SummaryHdrOff,
            _ => null,
        };
        yield return profile.Volume is VolumeSetting.Level level
            ? string.Format(CultureInfo.CurrentCulture, Strings.SummaryVolume, level.Percent)
            : Strings.SummaryVolumeUnchanged;
    }

    private static string ResolutionText(ProfileSettings profile) =>
        profile is { Resolution: { } resolution, RefreshHz: { } refreshHz }
            ? string.Format(CultureInfo.CurrentCulture, Strings.VideoModeFormat, resolution.Width, resolution.Height, refreshHz)
            : Strings.SummaryResolutionUnchanged;
}
