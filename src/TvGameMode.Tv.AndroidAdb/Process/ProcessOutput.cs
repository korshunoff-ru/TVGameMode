namespace TvGameMode.Tv.AndroidAdb.Process;

public sealed record ProcessOutput(int ExitCode, string Text)
{
    public bool IsSuccess => ExitCode == 0;
}
