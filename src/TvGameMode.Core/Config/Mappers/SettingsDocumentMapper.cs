using System.Collections.Immutable;
using TvGameMode.Core.Config.Documents;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config.Mappers;

internal static class SettingsDocumentMapper
{
    public static AppSettings ToSettings(ConfigDocument document, ImmutableDictionary<PairingKey, Secret> pairings) =>
        new()
        {
            LastMode = document.LastMode,
            PreviousTvSource = document.PreviousTvSource,
            Displays = SelectionMapper.ReadDisplays(document.Displays),
            PcProfile = ProfileMapper.Read(document.Profiles?.Pc, Defaults.PcTopology),
            TvProfile = ProfileMapper.Read(document.Profiles?.Tv, Defaults.TvTopology),
            Audio = new AudioSettings { AlsoSetCommunications = document.Audio?.AlsoSetCommunications ?? Defaults.AlsoSetCommunications },
            SmartTv = SmartTvMapper.Read(document.SmartTv),
            Steam = ReadSteam(document.Steam),
            App = ShellMapper.Read(document.App),
            Combo = ComboMapper.Read(document.Combo),
            Pairings = pairings,
        };

    public static ConfigDocument ToDocument(AppSettings settings, string? secrets) =>
        new()
        {
            LastMode = settings.LastMode,
            PreviousTvSource = settings.PreviousTvSource,
            Displays = SelectionMapper.WriteDisplays(settings.Displays),
            Profiles = new ProfilesDocument
            {
                Pc = ProfileMapper.Write(settings.PcProfile),
                Tv = ProfileMapper.Write(settings.TvProfile),
            },
            Audio = new AudioDocument { AlsoSetCommunications = settings.Audio.AlsoSetCommunications },
            SmartTv = SmartTvMapper.Write(settings.SmartTv),
            Steam = WriteSteam(settings.Steam),
            App = ShellMapper.Write(settings.App),
            Combo = ComboMapper.Write(settings.Combo),
            Secrets = secrets,
        };

    private static SteamSettings ReadSteam(SteamDocument? document) =>
        document is null
            ? new SteamSettings()
            : new SteamSettings
            {
                Path = document.Path,
                StartIfClosed = document.StartIfClosed,
                BigPicture = document.BigPicture,
                CloseBigPictureOnPc = document.CloseBigPictureOnPc,
            };

    private static SteamDocument WriteSteam(SteamSettings settings) =>
        new()
        {
            Path = settings.Path,
            StartIfClosed = settings.StartIfClosed,
            BigPicture = settings.BigPicture,
            CloseBigPictureOnPc = settings.CloseBigPictureOnPc,
        };
}
