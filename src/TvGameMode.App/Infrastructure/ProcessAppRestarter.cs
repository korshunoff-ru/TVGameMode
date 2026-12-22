using System.Diagnostics;
using TvGameMode.App.Hosting;

namespace TvGameMode.App.Infrastructure;

public sealed class ProcessAppRestarter(IAppLifecycle lifecycle) : IAppRestarter
{
    public async Task RestartAsync(CancellationToken cancellationToken)
    {
        var executable = Environment.ProcessPath ?? throw new InvalidOperationException("The process path is unknown");
        var startInfo = new ProcessStartInfo(executable) { UseShellExecute = false };
        startInfo.ArgumentList.Add($"{PreviousInstanceWaiter.Argument}={Environment.ProcessId}");
        using var next = Process.Start(startInfo);
        await lifecycle.ExitAsync(cancellationToken);
    }
}
