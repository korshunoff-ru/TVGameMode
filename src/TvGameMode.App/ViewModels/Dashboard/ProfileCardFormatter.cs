using System.Globalization;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.App.ViewModels.SmartTv;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Dashboard;

public static class ProfileCardFormatter
{
    private const string PartSeparator = " • ";
    private const double PercentScale = 100.0;

    public static ProfileCardContent Format(AppSettings settings, Mode mode)
    {
        var profile = mode == Mode.Tv ? settings.TvProfile : settings.PcProfile;
        var display = mode == Mode.Tv ? settings.Displays.Tv : settings.Displays.Pc;
        if (settings.SmartTv.IsStreaming)
            return FormatStreaming(settings, mode);

        var (volume, fraction) = FormatVolume(profile);
        return new ProfileCardContent(
            mode == Mode.Tv ? TvSubtitle(settings) : PcSubtitle(settings),
            FormatScreen(settings, profile),
            FormatVideo(profile, display),
            FormatAudio(profile),
            volume,
            fraction,
            mode == Mode.Tv ? FormatPower(settings.SmartTv) : null,
            mode == Mode.Tv ? FormatTvSteam(settings.Steam) : FormatPcSteam(settings.Steam));
    }

    private static ProfileCardContent FormatStreaming(AppSettings settings, Mode mode)
    {
        var untouched = new FieldText(Strings.ValueUnchanged, ValueTone.Muted);
        var content = new ProfileCardContent(PcSubtitle(settings), untouched, untouched, untouched, untouched, 0, null, FormatPcSteam(settings.Steam));
        if (mode == Mode.Pc)
            return content;

        var steamLink = new FieldText(Strings.ValueSteamLink);
        return content with { Subtitle = TvDisplayName.Of(settings.SmartTv), Screen = steamLink, Power = FormatPower(settings.SmartTv), Steam = steamLink };
    }

    private static string PcSubtitle(AppSettings settings) => settings.Displays.Pc?.Name ?? Strings.ProfilePcSubtitleNone;

    private static string TvSubtitle(AppSettings settings)
    {
        var tv = settings.SmartTv;
        if (tv.IsEnabled)
            return string.Format(CultureInfo.CurrentCulture, Strings.ProfileTvSubtitleNetwork, TvDisplayName.Of(tv), tv.HdmiInput);

        return settings.Displays.Tv is { } display
            ? string.Format(CultureInfo.CurrentCulture, Strings.ProfileTvSubtitleNoNetwork, display.Name)
            : Strings.ProfileTvSubtitleNone;
    }

    private static FieldText FormatScreen(AppSettings settings, ProfileSettings profile) =>
        settings.Displays is { Pc: not null, Tv: not null }
            ? new FieldText(TopologyLabels.Of(profile.Topology))
            : new FieldText(Strings.ValueNotSet, ValueTone.Missing);

    private static FieldText FormatVideo(ProfileSettings profile, MonitorSelection? display)
    {
        if (display is null)
            return new FieldText(Strings.ValueDash, ValueTone.Muted);

        List<string> parts = [];
        if (profile.Resolution is { } resolution)
            parts.Add(FormatMode(resolution, profile.RefreshHz));

        parts.AddRange(HdrParts(profile.Hdr));
        return parts.Count == 0
            ? new FieldText(Strings.ValueUnchanged, ValueTone.Muted)
            : new FieldText(string.Join(PartSeparator, parts));
    }

    private static string FormatMode(DisplayResolution resolution, int? refreshHz) =>
        refreshHz is { } hz
            ? string.Format(CultureInfo.CurrentCulture, Strings.VideoModeFormat, resolution.Width, resolution.Height, hz)
            : string.Format(CultureInfo.CurrentCulture, Strings.VideoResolutionFormat, resolution.Width, resolution.Height);

    private static IEnumerable<string> HdrParts(HdrSetting hdr) =>
        hdr switch
        {
            HdrSetting.On => [Strings.VideoHdr],
            HdrSetting.Off => [Strings.VideoSdr],
            _ => [],
        };

    private static FieldText FormatAudio(ProfileSettings profile) =>
        profile.Audio is { } audio
            ? new FieldText(audio.Name)
            : new FieldText(Strings.DropdownNotSelected, ValueTone.Missing);

    private static (FieldText Text, double Fraction) FormatVolume(ProfileSettings profile) =>
        (profile.Audio, profile.Volume) switch
        {
            (null, _) => (new FieldText(Strings.ValueDash, ValueTone.Muted), 0),
            (_, VolumeSetting.Level level) => (new FieldText($"{level.Percent}%"), level.Percent / PercentScale),
            _ => (new FieldText(Strings.ValueUnchanged, ValueTone.Muted), 0),
        };

    private static FieldText FormatPower(SmartTvSettings tv)
    {
        if (!tv.IsEnabled)
            return new FieldText(Strings.PowerDisabled, ValueTone.Muted);

        List<string> parts =
        [
            tv.WakeOnLan ? Strings.PowerWolOn : Strings.PowerWolOff,
        ];
        if (!tv.IsStreaming)
            parts.Add(string.Format(CultureInfo.CurrentCulture, Strings.PowerHdmi, tv.HdmiInput));

        if (tv.TurnOffOnPc)
            parts.Add(Strings.PowerOffOnPc);

        return new FieldText(string.Join(PartSeparator, parts), tv.WakeOnLan ? ValueTone.Positive : ValueTone.Normal);
    }

    private static FieldText FormatTvSteam(SteamSettings steam) =>
        steam switch
        {
            { BigPicture: true } => new FieldText(Strings.SteamBigPictureValue),
            { StartIfClosed: true } => new FieldText(Strings.SteamStartWithoutBigPicture),
            _ => new FieldText(Strings.SteamLeaveAlone, ValueTone.Muted),
        };

    private static FieldText FormatPcSteam(SteamSettings steam) =>
        steam.CloseBigPictureOnPc
            ? new FieldText(Strings.SteamCloseBigPicture)
            : new FieldText(Strings.SteamLeaveAlone, ValueTone.Muted);
}
