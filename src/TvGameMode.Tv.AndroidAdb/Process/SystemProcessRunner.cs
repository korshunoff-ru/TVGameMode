using System.ComponentModel;
using TvGameMode.Core.Results;
using SystemProcess = System.Diagnostics.Process;
using SystemProcessStartInfo = System.Diagnostics.ProcessStartInfo;

namespace TvGameMode.Tv.AndroidAdb.Process;

public sealed class SystemProcessRunner : IProcessRunner
{
    public async Task<Result<ProcessOutput>> RunAsync(ProcessCommand command, CancellationToken cancellationToken)
    {
        using var process = new SystemProcess { StartInfo = StartInfoFor(command) };
        if (!TryStart(process))
            return Result.Fail<ProcessOutput>(new StepFailure(FailureKind.AdbNotInstalled, command.FileName));

        var standardOutput = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var standardError = process.StandardError.ReadToEndAsync(cancellationToken);
        await WaitForExitAsync(process, cancellationToken).ConfigureAwait(false);
        var text = await standardOutput.ConfigureAwait(false) + await standardError.ConfigureAwait(false);
        return Result.Ok(new ProcessOutput(process.ExitCode, text));
    }

    private static SystemProcessStartInfo StartInfoFor(ProcessCommand command)
    {
        var startInfo = new SystemProcessStartInfo(command.FileName)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = Path.GetDirectoryName(command.FileName) ?? string.Empty,
        };
        foreach (var argument in command.Arguments)
            startInfo.ArgumentList.Add(argument.Value);

        foreach (var (name, value) in command.Environment)
            startInfo.Environment[name] = value;

        return startInfo;
    }

    private static bool TryStart(SystemProcess process)
    {
        try
        {
            return process.Start();
        }
        catch (Exception exception) when (exception is Win32Exception or InvalidOperationException)
        {
            return false;
        }
    }

    private static async Task WaitForExitAsync(SystemProcess process, CancellationToken cancellationToken)
    {
        try
        {
            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }
    }
}
