using TvGameMode.Core.Config.Documents;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config.Mappers;

internal static class ProfileMapper
{
    public static ProfileSettings Read(ProfileDocument? document, Topology fallbackTopology)
    {
        if (document is null)
            return new ProfileSettings { Topology = fallbackTopology };

        return new ProfileSettings
        {
            Topology = document.Topology ?? fallbackTopology,
            Resolution = ReadResolution(document.Resolution),
            RefreshHz = document.RefreshHz,
            Hdr = document.Hdr,
            TvIsPrimary = document.TvIsPrimary,
            Audio = SelectionMapper.ReadAudio(document.Audio),
            Volume = ReadVolume(document),
            DisplayDelay = DurationMapper.Read(document.DisplayDelaySec, Defaults.DisplayDelay),
        };
    }

    public static ProfileDocument Write(ProfileSettings profile)
    {
        var level = profile.Volume as VolumeSetting.Level;
        return new ProfileDocument
        {
            Topology = profile.Topology,
            Resolution = profile.Resolution?.ToString(),
            RefreshHz = profile.RefreshHz,
            Hdr = profile.Hdr,
            TvIsPrimary = profile.TvIsPrimary,
            Audio = SelectionMapper.WriteAudio(profile.Audio),
            ChangeVolume = level is not null,
            Volume = level?.Percent,
            DisplayDelaySec = DurationMapper.Write(profile.DisplayDelay),
        };
    }

    private static DisplayResolution? ReadResolution(string? text) =>
        DisplayResolution.TryParse(text, out var resolution) ? resolution : null;

    private static VolumeSetting ReadVolume(ProfileDocument document)
    {
        if (document is { ChangeVolume: true, Volume: { } percent } && VolumeSetting.Level.TryCreate(percent, out var level))
            return level;

        return new VolumeSetting.Unchanged();
    }
}
