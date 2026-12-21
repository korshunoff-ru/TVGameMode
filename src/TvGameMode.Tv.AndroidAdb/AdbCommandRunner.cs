using Microsoft.Extensions.Logging;
using TvGameMode.Core.Results;
using TvGameMode.Tv.AndroidAdb.Process;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbCommandRunner(IProcessRunner runner, AdbCommandFactory commands, ILogger<AdbCommandRunner> logger)
{
    public async Task<Result<ProcessOutput>> RunAsync(IReadOnlyList<ProcessArgument> arguments, string? customExecutable, CancellationToken cancellationToken)
    {
        var created = commands.Create(arguments, customExecutable);
        if (created is not { Failure: null, Value: { } command })
            return Result.Fail<ProcessOutput>(created.Failure ?? new StepFailure(FailureKind.AdbNotInstalled));

        logger.LogInformation("Running {Command}", command.Describe());
        var result = await runner.RunAsync(command, cancellationToken).ConfigureAwait(false);
        if (result.Value is { } output)
            logger.LogDebug("adb exited with {ExitCode}: {Output}", output.ExitCode, command.Mask(output.Text.Trim()));

        return result;
    }
}
