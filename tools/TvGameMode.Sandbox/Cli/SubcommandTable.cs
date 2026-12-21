namespace TvGameMode.Sandbox.Cli;

public sealed class SubcommandTable(SandboxConsole console, string usage)
{
    private readonly Dictionary<string, Subcommand> _handlers = new(StringComparer.OrdinalIgnoreCase);

    public SubcommandTable Add(string name, Subcommand handler)
    {
        _handlers[name] = handler;
        return this;
    }

    public Task<int> RunAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        if (arguments.Positional(0) is { } name && _handlers.TryGetValue(name, out var handler))
            return handler(arguments.WithoutFirstPositional(), cancellationToken);

        console.Line(usage);
        return Task.FromResult(ExitCodes.Usage);
    }
}
