using System.Diagnostics;

namespace TvGameMode.App.Infrastructure;

public sealed class BrowserLinkOpener : ILinkOpener
{
    public void Open(Uri address)
    {
        using var process = Process.Start(new ProcessStartInfo(address.AbsoluteUri) { UseShellExecute = true });
    }
}
