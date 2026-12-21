using System.Globalization;
using TvGameMode.App.Resources;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.SmartTv;

public static class TvDisplayName
{
    public static string Of(SmartTvSettings tv) =>
        tv.Name ?? string.Format(CultureInfo.CurrentCulture, Strings.TvDefaultName, tv.Ip?.Value);
}
