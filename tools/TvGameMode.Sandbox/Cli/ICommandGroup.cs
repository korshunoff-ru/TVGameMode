namespace TvGameMode.Sandbox.Cli;

public interface ICommandGroup
{
    Task<int> RunAsync(ArgumentList arguments, CancellationToken cancellationToken);
}
