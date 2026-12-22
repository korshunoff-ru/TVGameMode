using TvGameMode.App.Hosting;

namespace TvGameMode.App.Tests.Hosting;

public sealed class UpdateArgumentsTests
{
    [Fact]
    public void Arguments_survive_the_hand_over_to_the_new_version()
    {
        var update = new UpdateArguments(@"C:\My Games\TvGameMode.App.exe", 42, ["--minimized"]);

        var parsed = UpdateArguments.Parse(update.Format()).ShouldNotBeNull();

        parsed.TargetExecutable.ShouldBe(update.TargetExecutable);
        parsed.ParentProcessId.ShouldBe(42);
        parsed.Rest.ShouldBe(["--minimized"]);
    }

    [Fact]
    public void Ordinary_start_is_not_an_update()
    {
        UpdateArguments.Parse(["--minimized"]).ShouldBeNull();
    }
}
