using System.Globalization;
using TvGameMode.App.Resources;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.SmartTv;

public static class TvDisplayName
{
    public static string Of(SmartTvSettings tv) => Of(tv.Name, tv.Ip);

    public static string Of(string? name, IpAddressV4? ip) =>
        string.IsNullOrWhiteSpace(name) ? string.Format(CultureInfo.CurrentCulture, Strings.TvDefaultName, ip?.Value) : name;
}
