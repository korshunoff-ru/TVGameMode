using System.Diagnostics;
using System.Globalization;

namespace TvGameMode.App.Hosting;

public static class PreviousInstanceWaiter
{
    public const string Argument = "--wait-for-exit";

    private static readonly TimeSpan ExitTimeout = TimeSpan.FromSeconds(10);

    public static Task WaitAsync(IEnumerable<string> arguments, CancellationToken cancellationToken) =>
        TryReadProcessId(arguments) is { } processId
            ? Task.Run(() => WaitForExit(processId), cancellationToken)
            : Task.CompletedTask;

    public static int? TryReadProcessId(IEnumerable<string> arguments)
    {
        var prefix = Argument + "=";
        var value = arguments.FirstOrDefault(argument => argument.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
        return value is not null && int.TryParse(value[prefix.Length..], CultureInfo.InvariantCulture, out var processId)
            ? processId
            : null;
    }

    private static void WaitForExit(int processId)
    {
        var previous = Process.GetProcesses().FirstOrDefault(process => process.Id == processId);
        previous?.WaitForExit(ExitTimeout);
    }
}
