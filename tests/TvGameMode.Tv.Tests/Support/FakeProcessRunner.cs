using TvGameMode.Core.Results;
using TvGameMode.Tv.AndroidAdb.Process;

namespace TvGameMode.Tv.Tests.Support;

public sealed class FakeProcessRunner : IProcessRunner
{
    private readonly Queue<Result<ProcessOutput>> _results = new();

    public List<ProcessCommand> Commands { get; } = [];

    public bool NeverFinishes { get; init; }

    public FakeProcessRunner Returns(int exitCode, string text)
    {
        _results.Enqueue(Result.Ok(new ProcessOutput(exitCode, text)));
        return this;
    }

    public FakeProcessRunner Fails(FailureKind kind)
    {
        _results.Enqueue(Result.Fail<ProcessOutput>(new StepFailure(kind)));
        return this;
    }

    public async Task<Result<ProcessOutput>> RunAsync(ProcessCommand command, CancellationToken cancellationToken)
    {
        Commands.Add(command);
        if (NeverFinishes)
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);

        return _results.TryDequeue(out var result) ? result : Result.Ok(new ProcessOutput(0, string.Empty));
    }
}
