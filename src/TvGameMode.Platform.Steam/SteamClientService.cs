using System.ComponentModel;
using System.Diagnostics;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Steam;

namespace TvGameMode.Platform.Steam;

internal sealed class SteamClientService : ISteamService
{
    private const string BigPictureArgument = "-bigpicture";
    private const string OpenBigPictureUri = "steam://open/bigpicture";
    private const string CloseBigPictureUri = "steam://close/bigpicture";
    private const string StopStreamingUri = "steam://stopstreaming";

    public string? FindExecutable() => SteamExecutable.Resolve(null);

    public Task<SteamState> GetStateAsync(CancellationToken cancellationToken) => Task.Run(ReadState, cancellationToken);

    public Task<StepResult> LaunchAsync(SteamLaunchRequest request, CancellationToken cancellationToken)
    {
        var executable = SteamExecutable.Resolve(request.ExecutablePath);
        if (executable is null)
            return Task.FromResult(StepResult.Failed(new StepFailure(FailureKind.SteamNotFound, request.ExecutablePath)));

        var arguments = request.InBigPicture ? BigPictureArgument : string.Empty;
        return Task.FromResult(Start(new ProcessStartInfo(executable, arguments) { UseShellExecute = false }, FailureKind.SteamLaunchFailed));
    }

    public Task<StepResult> OpenBigPictureAsync(CancellationToken cancellationToken) =>
        Task.FromResult(OpenUri(OpenBigPictureUri));

    public Task<StepResult> CloseBigPictureAsync(CancellationToken cancellationToken) =>
        Task.FromResult(OpenUri(CloseBigPictureUri));

    public Task<StepResult> StopStreamingAsync(CancellationToken cancellationToken) =>
        Task.FromResult(OpenUri(StopStreamingUri));

    private readonly Lazy<string?> _bigPictureTitle = new(BigPictureTitleSource.Read);

    private SteamState ReadState()
    {
        if (!SteamProcesses.IsClientRunning())
            return SteamState.NotRunning;

        return BigPictureWindowFinder.IsOpen(SteamProcesses.CollectWebHelperIds(), _bigPictureTitle.Value) ? SteamState.BigPicture : SteamState.Running;
    }

    private static StepResult OpenUri(string uri) =>
        Start(new ProcessStartInfo(uri) { UseShellExecute = true }, FailureKind.SteamCommandFailed);

    private static StepResult Start(ProcessStartInfo startInfo, FailureKind failureKind)
    {
        try
        {
            using var process = Process.Start(startInfo);
            return StepResult.Success;
        }
        catch (Win32Exception exception)
        {
            return StepResult.Failed(new StepFailure(failureKind, exception.Message));
        }
    }
}
