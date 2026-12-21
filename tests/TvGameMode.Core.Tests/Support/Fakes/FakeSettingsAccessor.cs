using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeSettingsAccessor(AppSettings current) : ISettingsAccessor
{
    public AppSettings Current { get; set; } = current;
}
