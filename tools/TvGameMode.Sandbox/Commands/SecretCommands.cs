using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Sandbox.Cli;

namespace TvGameMode.Sandbox.Commands;

public sealed class SecretCommands : ICommandGroup
{
    public const string Usage = """
        secret protect <text>
        secret unprotect <protected-text>
        """;

    private readonly ISecretProtector _protector;
    private readonly SandboxConsole _console;
    private readonly SubcommandTable _table;

    public SecretCommands(ISecretProtector protector, SandboxConsole console)
    {
        _protector = protector;
        _console = console;
        _table = new SubcommandTable(console, Usage)
            .Add("protect", ProtectAsync)
            .Add("unprotect", UnprotectAsync);
    }

    public Task<int> RunAsync(ArgumentList arguments, CancellationToken cancellationToken) =>
        _table.RunAsync(arguments, cancellationToken);

    private Task<int> ProtectAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        _console.Line(_protector.Protect(arguments.RequiredPositional(0, "text")));
        return Task.FromResult(ExitCodes.Success);
    }

    private Task<int> UnprotectAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        if (!_protector.TryUnprotect(arguments.RequiredPositional(0, "protected-text"), out var plainText))
            return Task.FromResult(_console.ReportFailure(new StepFailure(FailureKind.Unexpected, "Cannot unprotect")));

        _console.Line(plainText);
        return Task.FromResult(ExitCodes.Success);
    }
}
