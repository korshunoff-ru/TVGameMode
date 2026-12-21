using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Tests.Domain;

public sealed class VolumeSettingTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(55)]
    [InlineData(100)]
    public void Level_in_range_is_accepted(int percent)
    {
        var isCreated = VolumeSetting.Level.TryCreate(percent, out var level);

        isCreated.ShouldBeTrue();
        level.Percent.ShouldBe(percent);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Level_out_of_range_is_rejected(int percent) =>
        VolumeSetting.Level.TryCreate(percent, out _).ShouldBeFalse();

    [Fact]
    public void Equal_levels_are_equal()
    {
        VolumeSetting.Level.TryCreate(40, out var first);
        VolumeSetting.Level.TryCreate(40, out var second);

        first.ShouldBe(second);
    }
}
