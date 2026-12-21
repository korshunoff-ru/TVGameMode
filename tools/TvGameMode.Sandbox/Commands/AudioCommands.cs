using System.Globalization;
using TvGameMode.Core.Audio;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Sandbox.Cli;

namespace TvGameMode.Sandbox.Commands;

public sealed class AudioCommands : ICommandGroup
{
    public const string Usage = """
        audio list
        audio watch
        audio set <n|name> [--communications]
        audio volume <n|name> <0-100>
        """;

    private readonly IAudioService _audio;
    private readonly SandboxConsole _console;
    private readonly SubcommandTable _table;

    public AudioCommands(IAudioService audio, SandboxConsole console)
    {
        _audio = audio;
        _console = console;
        _table = new SubcommandTable(console, Usage)
            .Add("list", ListAsync)
            .Add("watch", WatchAsync)
            .Add("set", SetAsync)
            .Add("volume", VolumeAsync);
    }

    public Task<int> RunAsync(ArgumentList arguments, CancellationToken cancellationToken) =>
        _table.RunAsync(arguments, cancellationToken);

    private Task<int> ListAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        WriteEndpoints();
        return Task.FromResult(ExitCodes.Success);
    }

    private async Task<int> WatchAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        _audio.EndpointsChanged += OnEndpointsChanged;
        WriteEndpoints();
        try
        {
            return await _console.WaitForCancellationAsync(cancellationToken);
        }
        finally
        {
            _audio.EndpointsChanged -= OnEndpointsChanged;
        }
    }

    private async Task<int> SetAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        var endpoint = FindEndpoint(arguments.RequiredPositional(0, "endpoint"));
        var roles = arguments.HasFlag("communications") ? AllRoles : DefaultRoles;
        return _console.Report(await _audio.SetDefaultAsync(endpoint, roles, cancellationToken));
    }

    private async Task<int> VolumeAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        var endpoint = FindEndpoint(arguments.RequiredPositional(0, "endpoint"));
        var percent = int.Parse(arguments.RequiredPositional(1, "percent"), CultureInfo.InvariantCulture);
        if (!VolumeSetting.Level.TryCreate(percent, out var level))
            throw new UsageException("Volume must be 0-100");

        return _console.Report(await _audio.SetVolumeAsync(endpoint, level, cancellationToken));
    }

    private static AudioRoles DefaultRoles => AudioRoles.Console | AudioRoles.Multimedia;

    private static AudioRoles AllRoles => DefaultRoles | AudioRoles.Communications;

    private void OnEndpointsChanged(object? sender, EventArgs eventArgs) => WriteEndpoints();

    private AudioEndpoint FindEndpoint(string reference) =>
        ListReference.Resolve(_audio.ListEndpoints(), reference, endpoint => $"{endpoint.Name} {endpoint.Id.Value}");

    private void WriteEndpoints()
    {
        var endpoints = _audio.ListEndpoints();
        for (var index = 0; index < endpoints.Count; index++)
            _console.Line($"{index + 1}. {(endpoints[index].IsActive ? "active  " : "inactive")} {endpoints[index].Name} ({endpoints[index].Id.Value})");
    }
}
