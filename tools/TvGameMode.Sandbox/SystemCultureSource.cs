using System.Globalization;
using TvGameMode.Core.Ports;

namespace TvGameMode.Sandbox;

internal sealed class SystemCultureSource : ICultureSource
{
    public CultureInfo Culture => CultureInfo.CurrentUICulture;
}
