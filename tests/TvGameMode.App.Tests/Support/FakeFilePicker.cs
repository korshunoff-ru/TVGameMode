using TvGameMode.App.Infrastructure;

namespace TvGameMode.App.Tests.Support;

public sealed class FakeFilePicker : IFilePicker
{
    public string? Result { get; set; }

    public string? AdbResult { get; set; }

    public string? PickSteamExecutable(string? currentPath) => Result;

    public string? PickAdbExecutable(string? currentPath) => AdbResult;
}
