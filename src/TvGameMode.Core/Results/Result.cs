namespace TvGameMode.Core.Results;

public static class Result
{
    public static Result<T> Ok<T>(T value) => new(value, null);

    public static Result<T> Fail<T>(StepFailure failure) => new(default, failure);
}
