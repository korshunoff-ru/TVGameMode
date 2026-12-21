using TvGameMode.App.Resources;
using TvGameMode.Core.Domain;

namespace TvGameMode.App.ViewModels.SmartTv;

public static class TvPlatformLabels
{
    public static string Of(TvPlatform platform) =>
        platform switch
        {
            TvPlatform.Webos => Strings.PlatformWebOs,
            TvPlatform.Tizen => Strings.PlatformTizen,
            _ => Strings.PlatformAndroid,
        };
}
