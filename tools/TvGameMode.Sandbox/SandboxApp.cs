using Microsoft.Extensions.DependencyInjection;
using TvGameMode.Sandbox.Cli;

namespace TvGameMode.Sandbox;

public sealed class SandboxApp(IServiceProvider services, SandboxConsole console)
{
    private const string HelpFlag = "help";

    public async Task<int> RunAsync(IReadOnlyList<string> tokens, CancellationToken cancellationToken)
    {
        var arguments = ArgumentList.Parse(tokens);
        if (arguments.HasFlag(HelpFlag) || arguments.Positional(0) is not { } groupName)
        {
            console.Line(HelpText.Overview);
            return ExitCodes.Success;
        }

        return await RunGroupAsync(groupName, arguments.WithoutFirstPositional(), cancellationToken);
    }

    private async Task<int> RunGroupAsync(string groupName, ArgumentList arguments, CancellationToken cancellationToken)
    {
        try
        {
            var group = services.GetKeyedService<ICommandGroup>(groupName.ToLowerInvariant());
            return group is null ? console.Usage(HelpText.Overview) : await group.RunAsync(arguments, cancellationToken);
        }
        catch (UsageException exception)
        {
            return console.Usage(exception.Message);
        }
        catch (InvalidOperationException exception)
        {
            return console.ReportUnavailable(exception.Message);
        }
    }
}
