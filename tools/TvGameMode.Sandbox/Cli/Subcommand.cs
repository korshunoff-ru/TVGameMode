namespace TvGameMode.Sandbox.Cli;

public delegate Task<int> Subcommand(ArgumentList arguments, CancellationToken cancellationToken);
