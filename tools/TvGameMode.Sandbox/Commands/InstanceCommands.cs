using TvGameMode.Platform.Shell.Instance;
using TvGameMode.Sandbox.Cli;

namespace TvGameMode.Sandbox.Commands;

public sealed class InstanceCommands : ICommandGroup
{
    public const string Usage = "instance run";

    private readonly ISingleInstance _instance;
    private readonly SandboxConsole _console;
    private readonly SubcommandTable _table;

    public InstanceCommands(ISingleInstance instance, SandboxConsole console)
    {
        _instance = instance;
        _console = console;
        _table = new SubcommandTable(console, Usage).Add("run", RunInstanceAsync);
    }

    public Task<int> RunAsync(ArgumentList arguments, CancellationToken cancellationToken) =>
        _table.RunAsync(arguments, cancellationToken);

    private async Task<int> RunInstanceAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        if (!_instance.TryBecomePrimary())
            return await SignalPrimaryAsync(cancellationToken);

        _instance.ActivationRequested += OnActivationRequested;
        _console.Line("Primary instance.");
        return await _console.WaitForCancellationAsync(cancellationToken);
    }

    private async Task<int> SignalPrimaryAsync(CancellationToken cancellationToken)
    {
        var isSignaled = await _instance.SignalPrimaryAsync(cancellationToken);
        _console.Line(isSignaled ? "Primary instance activated, exiting." : "Primary instance did not respond.");
        return isSignaled ? ExitCodes.Success : ExitCodes.Failure;
    }

    private void OnActivationRequested(object? sender, EventArgs eventArgs) => _console.Line("activate received");
}
