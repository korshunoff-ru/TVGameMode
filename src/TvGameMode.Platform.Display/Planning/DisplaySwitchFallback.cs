using System.ComponentModel;
using System.Diagnostics;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;

namespace TvGameMode.Platform.Display.Planning;

internal static class DisplaySwitchFallback
{
    private const string ExecutableName = "DisplaySwitch.exe";

    public static async Task<StepResult> RunAsync(Topology topology, CancellationToken cancellationToken)
    {
        try
        {
            using var process = Process.Start(CreateStartInfo(topology));
            if (process is null)
                return Failed("process did not start");

            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            return process.ExitCode == 0 ? UsedFallback(topology) : Failed($"exit code {process.ExitCode}");
        }
        catch (Win32Exception exception)
        {
            return Failed(exception.Message);
        }
    }

    private static ProcessStartInfo CreateStartInfo(Topology topology) =>
        new(Path.Combine(Environment.SystemDirectory, ExecutableName), ArgumentFor(topology))
        {
            UseShellExecute = false,
            CreateNoWindow = true,
        };

    private static string ArgumentFor(Topology topology) =>
        topology switch
        {
            Topology.Internal => "/internal",
            Topology.External => "/external",
            Topology.Extend => "/extend",
            Topology.Clone => "/clone",
            _ => throw new ArgumentOutOfRangeException(nameof(topology)),
        };

    private static StepResult UsedFallback(Topology topology) =>
        StepResult.Warning(new StepFailure(FailureKind.DisplayFallbackUsed, topology.ToString()));

    private static StepResult Failed(string reason) =>
        StepResult.Failed(new StepFailure(FailureKind.DisplayApplyFailed, $"{ExecutableName}: {reason}"));
}
