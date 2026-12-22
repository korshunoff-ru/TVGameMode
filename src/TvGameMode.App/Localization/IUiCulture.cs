using System.Globalization;

namespace TvGameMode.App.Localization;

public interface IUiCulture
{
    void Use(CultureInfo culture);
}
