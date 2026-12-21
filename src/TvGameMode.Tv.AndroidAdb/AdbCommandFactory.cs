using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Tv.AndroidAdb.Process;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbCommandFactory(AdbPaths paths, IFileProbe files)
{
    private const string VendorKeysVariable = "ADB_VENDOR_KEYS";

    public Result<ProcessCommand> Create(IReadOnlyList<ProcessArgument> arguments, string? customExecutable)
    {
        var executable = string.IsNullOrWhiteSpace(customExecutable) ? paths.Executable : customExecutable;
        if (!files.Exists(executable))
            return Result.Fail<ProcessCommand>(new StepFailure(FailureKind.AdbNotInstalled, executable));

        var environment = new Dictionary<string, string> { [VendorKeysVariable] = paths.KeysDirectory };
        return Result.Ok(new ProcessCommand(executable, arguments, environment));
    }
}
