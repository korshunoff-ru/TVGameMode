using System.Globalization;
using System.Runtime.CompilerServices;

namespace TvGameMode.App.Tests.Support;

internal static class TestCulture
{
    private const string DefaultName = "ru";

    [ModuleInitializer]
    internal static void UseDefaultCulture()
    {
        var culture = CultureInfo.GetCultureInfo(DefaultName);
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }
}
