using TvGameMode.App.Resources;
using TvGameMode.Core.Domain;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed record PairingTexts(string Title, string Hint, string Action, string PairedStatus, string UnpairedStatus)
{
    public static PairingTexts For(TvPlatform platform) =>
        platform switch
        {
            TvPlatform.Webos => new(
                Strings.PairingWebOsTitle,
                Strings.PairingWebOsHint,
                Strings.PairingWebOsAction,
                Strings.PairingWebOsPaired,
                Strings.PairingWebOsUnpaired),
            TvPlatform.Tizen => new(
                Strings.PairingTizenTitle,
                Strings.PairingTizenHint,
                Strings.PairingTizenAction,
                Strings.PairingTizenPaired,
                Strings.PairingTizenUnpaired),
            _ => new(
                Strings.PairingAndroidTitle,
                Strings.PairingAndroidHint,
                Strings.PairingAndroidAction,
                Strings.PairingAndroidPaired,
                Strings.PairingAndroidUnpaired),
        };
}
