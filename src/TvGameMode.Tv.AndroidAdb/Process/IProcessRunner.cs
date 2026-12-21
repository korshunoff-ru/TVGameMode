using TvGameMode.Core.Results;

namespace TvGameMode.Tv.AndroidAdb.Process;

public interface IProcessRunner
{
    Task<Result<ProcessOutput>> RunAsync(ProcessCommand command, CancellationToken cancellationToken);
}
