using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using TvGameMode.App.Infrastructure;
using TvGameMode.Core.Logging;
using TvGameMode.Core.Updates;
using TvGameMode.Platform.Shell.Updates;

namespace TvGameMode.App.Hosting;

public sealed class UpdateStartup(UpdateStager stager, UpdateInstaller installer, InstalledApp installed, ILogger<UpdateStartup> logger) : IUpdateHandover
{
    private static readonly TimeSpan LaunchProbe = TimeSpan.FromSeconds(3);
    private static readonly TimeSpan ParentExitTimeout = TimeSpan.FromSeconds(30);

    public async Task<bool> TryHandOverAsync(IReadOnlyList<string> arguments)
    {
        CleanLeftovers();
        try
        {
            if (await Task.Run(stager.Stage) is not { } staged)
                return false;

            var update = new UpdateArguments(installed.Executable, Environment.ProcessId, arguments);
            return await IsRunningAsync(Process.Start(staged, update.Format()));
        }
        catch (Exception exception) when (IsExpected(exception))
        {
            logger.LogError("Downloaded update could not be started: {Reason}", exception.Message);
            return false;
        }
    }

    public async Task InstallAsync(UpdateArguments update)
    {
        try
        {
            await WaitForExitAsync(update.ParentProcessId);
            installer.Install(installed.Executable, update.TargetExecutable);
            logger.LogSuccess("Version {Version} is installed", installed.Version);
        }
        catch (Exception exception) when (IsExpected(exception))
        {
            logger.LogError("Update was not installed, the previous version is kept: {Reason}", exception.Message);
        }

        using var started = Process.Start(update.TargetExecutable, update.Rest);
    }

    private void CleanLeftovers()
    {
        try
        {
            stager.CleanLeftovers();
        }
        catch (Exception exception) when (IsExpected(exception))
        {
            logger.LogInformation("Files of the previous update will be removed on the next start: {Reason}", exception.Message);
        }
    }

    private static async Task<bool> IsRunningAsync(Process process)
    {
        using var probed = process;
        using var probe = new CancellationTokenSource(LaunchProbe);
        try
        {
            await probed.WaitForExitAsync(probe.Token);
            return false;
        }
        catch (OperationCanceledException)
        {
            return true;
        }
    }

    private static async Task WaitForExitAsync(int processId)
    {
        using var timeout = new CancellationTokenSource(ParentExitTimeout);
        try
        {
            using var parent = Process.GetProcessById(processId);
            await parent.WaitForExitAsync(timeout.Token);
        }
        catch (ArgumentException)
        {
            return;
        }
    }

    private static bool IsExpected(Exception exception) =>
        exception is IOException or UnauthorizedAccessException or InvalidDataException or Win32Exception or OperationCanceledException;
}
