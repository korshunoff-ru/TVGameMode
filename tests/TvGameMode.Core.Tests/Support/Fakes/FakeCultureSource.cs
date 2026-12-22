using System.Globalization;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeCultureSource : ICultureSource
{
    public CultureInfo Culture { get; set; } = CultureInfo.InvariantCulture;
}
