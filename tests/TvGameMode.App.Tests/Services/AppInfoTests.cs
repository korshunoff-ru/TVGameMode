using TvGameMode.App.Services;

namespace TvGameMode.App.Tests.Services;

public sealed class AppInfoTests
{
    [Fact]
    public void Prerelease_version_is_shown_in_full()
    {
        AppInfo.Format("0.1.0-alpha.1").ShouldBe("v0.1.0-alpha.1");
    }

    [Fact]
    public void Build_metadata_is_dropped_from_the_shown_version()
    {
        AppInfo.Format("0.1.0-alpha.1+4458fb4c1d").ShouldBe("v0.1.0-alpha.1");
    }

    [Fact]
    public void Missing_version_is_shown_as_empty_text()
    {
        AppInfo.Format(null).ShouldBeEmpty();
    }
}
