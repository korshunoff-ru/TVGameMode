using System.Globalization;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.Localization;

public sealed class UiLanguageCultureSource : ICultureSource
{
    public CultureInfo Culture => UiLanguage.Culture;
}
