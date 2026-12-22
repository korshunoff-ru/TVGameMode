using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.Core.Audio;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.App.Tests.Settings;

public sealed class AudioOptionsTests
{
    private const string TvSound = "Mi TV (NVIDIA)";

    [Fact]
    public void Sound_of_a_dark_tv_is_offered_once_with_an_explanation()
    {
        var options = DeviceOptions.Audio([Absent("old"), Absent("new")], selected: null);

        var option = options.ShouldHaveSingleItem();
        option.Description.ShouldBe(Strings.AudioAppearsWithScreen);
        option.IsEnabled.ShouldBeTrue();
    }

    [Fact]
    public void Selected_copy_of_the_tv_sound_is_the_one_that_stays()
    {
        var selected = SettingsFactory.Audio("new") with { Name = TvSound };

        DeviceOptions.Audio([Absent("old"), Absent("new")], selected).ShouldHaveSingleItem().Id.ShouldBe("new");
    }

    [Fact]
    public void Present_sound_replaces_its_forgotten_copies()
    {
        var present = Absent("current") with { IsActive = true, IsPresent = true };

        DeviceOptions.Audio([Absent("old"), present], selected: null).ShouldHaveSingleItem().Id.ShouldBe("current");
    }

    private static AudioEndpoint Absent(string id) => new(SettingsFactory.Audio(id).Id, TvSound, IsActive: false) { IsPresent = false };
}
