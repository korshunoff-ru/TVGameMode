using TvGameMode.Core.Results;

namespace TvGameMode.Sandbox.Cli;

public sealed class SandboxConsole(TextWriter output, TimeProvider time)
{
    public void Line(string text) => output.WriteLine(text);

    public int Report(StepResult result)
    {
        output.WriteLine(Describe(result.Status.ToString(), result.Failure));
        return result.IsFailed ? ExitCodes.Failure : ExitCodes.Success;
    }

    public int ReportFailure(StepFailure failure)
    {
        output.WriteLine(Describe(StepStatus.Failed.ToString(), failure));
        return ExitCodes.Failure;
    }

    public int Usage(string text)
    {
        output.WriteLine(text);
        return ExitCodes.Usage;
    }

    public int ReportUnavailable(string reason)
    {
        output.WriteLine($"Adapter is not available: {reason}");
        return ExitCodes.Unavailable;
    }

    public async Task<int> WaitForCancellationAsync(CancellationToken cancellationToken)
    {
        output.WriteLine("Watching. Press Ctrl+C to stop.");
        try
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, time, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            output.WriteLine("Stopped.");
        }

        return ExitCodes.Success;
    }

    private static string Describe(string status, StepFailure? failure) =>
        failure is null ? status : $"{status}: {failure.Kind} {failure.Subject}".TrimEnd();
}
