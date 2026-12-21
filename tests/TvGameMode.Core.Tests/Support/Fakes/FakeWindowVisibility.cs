using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeWindowVisibility : IWindowVisibility
{
    public bool IsHidden { get; set; }
}
