using TvGameMode.App.Infrastructure;

namespace TvGameMode.App.Tests.Support;

public sealed class FakeLinkOpener : ILinkOpener
{
    public List<Uri> Opened { get; } = [];

    public void Open(Uri address) => Opened.Add(address);
}
