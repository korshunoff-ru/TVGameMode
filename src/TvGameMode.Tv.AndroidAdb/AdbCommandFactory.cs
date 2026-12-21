using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Tv.AndroidAdb.Process;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbCommandFactory(AdbPaths paths, IFileProbe files)
{
    private const string VendorKeysVariable = "ADB_VENDOR_KEYS";

    public Result<ProcessCommand> Create(IReadOnlyList<ProcessArgument> arguments)
    {
        if (!files.Exists(paths.Executable))
            return Result.Fail<ProcessCommand>(new StepFailure(FailureKind.AdbNotInstalled, paths.Executable));

        var environment = new Dictionary<string, string> { [VendorKeysVariable] = paths.KeysDirectory };
        return Result.Ok(new ProcessCommand(paths.Executable, arguments, environment));
    }
}
