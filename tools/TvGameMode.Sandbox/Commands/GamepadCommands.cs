using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Ports;
using TvGameMode.Sandbox.Cli;

namespace TvGameMode.Sandbox.Commands;

public sealed class GamepadCommands : ICommandGroup
{
    public const string Usage = """
        gamepad list
        gamepad watch
        """;

    private readonly IGamepadService _gamepads;
    private readonly SandboxConsole _console;
    private readonly SubcommandTable _table;

    public GamepadCommands(IGamepadService gamepads, SandboxConsole console)
    {
        _gamepads = gamepads;
        _console = console;
        _table = new SubcommandTable(console, Usage)
            .Add("list", ListAsync)
            .Add("watch", WatchAsync);
    }

    public Task<int> RunAsync(ArgumentList arguments, CancellationToken cancellationToken) =>
        _table.RunAsync(arguments, cancellationToken);

    private Task<int> ListAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        foreach (var device in _gamepads.ListDevices())
            _console.Line(Describe(device));

        return Task.FromResult(ExitCodes.Success);
    }

    private async Task<int> WatchAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        _gamepads.StateChanged += OnStateChanged;
        _gamepads.DeviceConnected += OnConnected;
        _gamepads.DeviceDisconnected += OnDisconnected;
        try
        {
            return await _console.WaitForCancellationAsync(cancellationToken);
        }
        finally
        {
            _gamepads.StateChanged -= OnStateChanged;
            _gamepads.DeviceConnected -= OnConnected;
            _gamepads.DeviceDisconnected -= OnDisconnected;
        }
    }

    private static string Describe(GamepadDevice device) =>
        $"{device.Name} id={device.Id} vid={device.VendorId:X4} pid={device.ProductId:X4} steamVirtual={device.IsSteamVirtual}";

    private void OnStateChanged(object? sender, GamepadStateChange change) =>
        _console.Line($"state  {change.Device.Name}: {change.Pressed}");

    private void OnConnected(object? sender, GamepadDevice device) => _console.Line($"added  {Describe(device)}");

    private void OnDisconnected(object? sender, GamepadDevice device) => _console.Line($"removed {Describe(device)}");
}
