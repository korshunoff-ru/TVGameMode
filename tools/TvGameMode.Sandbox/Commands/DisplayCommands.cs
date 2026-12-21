using TvGameMode.Core.Display;
using TvGameMode.Core.Ports;
using TvGameMode.Sandbox.Cli;

namespace TvGameMode.Sandbox.Commands;

public sealed class DisplayCommands : ICommandGroup
{
    public const string Usage = """
        display list [--modes]
        display state
        display apply --topology <internal|external|extend|clone> --pc <n|name> --tv <n|name> [--target pc|tv] [--primary pc|tv] [--mode WxH@Hz] [--hdr on|off|keep]
        display restore
        """;

    private readonly IDisplayService _displays;
    private readonly SandboxConsole _console;
    private readonly SubcommandTable _table;

    public DisplayCommands(IDisplayService displays, SandboxConsole console)
    {
        _displays = displays;
        _console = console;
        _table = new SubcommandTable(console, Usage)
            .Add("list", ListAsync)
            .Add("state", StateAsync)
            .Add("apply", ApplyAsync)
            .Add("restore", RestoreAsync);
    }

    public Task<int> RunAsync(ArgumentList arguments, CancellationToken cancellationToken) =>
        _table.RunAsync(arguments, cancellationToken);

    private Task<int> ListAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        var monitors = _displays.ListMonitors();
        for (var index = 0; index < monitors.Count; index++)
            WriteMonitor(index + 1, monitors[index], arguments.HasFlag("modes"));

        return Task.FromResult(ExitCodes.Success);
    }

    private Task<int> StateAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        var state = _displays.GetState();
        _console.Line($"active: {string.Join(", ", state.ActiveMonitors.Select(monitor => monitor.Value))}");
        _console.Line($"primary: {state.PrimaryMonitor?.Value ?? "none"}");
        _console.Line($"cloned: {state.IsCloned}");
        return Task.FromResult(ExitCodes.Success);
    }

    private async Task<int> ApplyAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        var configuration = DisplayRequestParser.Parse(arguments, _displays.ListMonitors());
        var snapshot = _displays.CaptureSnapshot();
        if (!snapshot.IsSuccess)
            return _console.ReportFailure(snapshot.Failure);

        DisplaySnapshotFile.Save(snapshot.Value!);
        return _console.Report(await _displays.ApplyAsync(configuration, cancellationToken));
    }

    private async Task<int> RestoreAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        if (!DisplaySnapshotFile.TryLoad(out var snapshot))
            return _console.Usage("No saved snapshot. Run 'display apply' first.");

        return _console.Report(await _displays.RestoreAsync(snapshot, cancellationToken));
    }

    private void WriteMonitor(int number, MonitorInfo monitor, bool showModes)
    {
        _console.Line($"{number}. {monitor.Name} [{monitor.Connector}] native {monitor.NativeMode.Resolution}@{monitor.NativeMode.RefreshHz} hdr={monitor.SupportsHdr}");
        _console.Line($"   id: {monitor.Id.Value}");
        if (showModes)
            _console.Line($"   modes: {string.Join(", ", monitor.Modes.Select(mode => $"{mode.Resolution}@{mode.RefreshHz}"))}");
    }
}
