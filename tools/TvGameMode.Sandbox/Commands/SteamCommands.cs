using TvGameMode.Core.Ports;
using TvGameMode.Core.Steam;
using TvGameMode.Sandbox.Cli;

namespace TvGameMode.Sandbox.Commands;

public sealed class SteamCommands : ICommandGroup
{
    public const string Usage = """
        steam status
        steam launch [--path <steam.exe>] [--bigpicture]
        steam bp-open
        steam bp-close
        steam stream-stop
        """;

    private readonly ISteamService _steam;
    private readonly SandboxConsole _console;
    private readonly SubcommandTable _table;

    public SteamCommands(ISteamService steam, SandboxConsole console)
    {
        _steam = steam;
        _console = console;
        _table = new SubcommandTable(console, Usage)
            .Add("status", StatusAsync)
            .Add("launch", LaunchAsync)
            .Add("bp-open", OpenBigPictureAsync)
            .Add("bp-close", CloseBigPictureAsync)
            .Add("stream-stop", StopStreamingAsync);
    }

    public Task<int> RunAsync(ArgumentList arguments, CancellationToken cancellationToken) =>
        _table.RunAsync(arguments, cancellationToken);

    private async Task<int> StatusAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        _console.Line((await _steam.GetStateAsync(cancellationToken)).ToString());
        return ExitCodes.Success;
    }

    private async Task<int> LaunchAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        var request = new SteamLaunchRequest(arguments.Option("path"), arguments.HasFlag("bigpicture"));
        return _console.Report(await _steam.LaunchAsync(request, cancellationToken));
    }

    private async Task<int> OpenBigPictureAsync(ArgumentList arguments, CancellationToken cancellationToken) =>
        _console.Report(await _steam.OpenBigPictureAsync(cancellationToken));

    private async Task<int> CloseBigPictureAsync(ArgumentList arguments, CancellationToken cancellationToken) =>
        _console.Report(await _steam.CloseBigPictureAsync(cancellationToken));

    private async Task<int> StopStreamingAsync(ArgumentList arguments, CancellationToken cancellationToken) =>
        _console.Report(await _steam.StopStreamingAsync(cancellationToken));
}
