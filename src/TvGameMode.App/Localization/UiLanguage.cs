using System.Globalization;

namespace TvGameMode.App.Localization;

public static class UiLanguage
{
    private static CultureInfo ActiveCulture = CultureInfo.CurrentUICulture;

    public static CultureInfo Culture
    {
        get => Volatile.Read(ref ActiveCulture);
        set => Volatile.Write(ref ActiveCulture, value);
    }
}
