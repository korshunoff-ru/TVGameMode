using NSubstitute;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.Tests;

public sealed class TvControllerFactoryTests
{
    [Fact]
    public void Factory_delegates_to_the_registration_matching_the_platform()
    {
        var webos = CreatePlatformFactory(TvPlatform.Webos);
        var tizen = CreatePlatformFactory(TvPlatform.Tizen);
        var factory = new TvControllerFactory([webos, tizen]);
        var connection = new TvConnection(new SmartTvSettings { Platform = TvPlatform.Tizen }, null);

        var controller = factory.Create(connection);

        controller.ShouldBe(tizen.Create(connection));
        webos.DidNotReceive().Create(Arg.Any<TvConnection>());
    }

    [Fact]
    public void Factory_rejects_a_platform_without_registration()
    {
        var factory = new TvControllerFactory([CreatePlatformFactory(TvPlatform.Webos)]);
        var connection = new TvConnection(new SmartTvSettings { Platform = TvPlatform.Android }, null);

        Should.Throw<InvalidOperationException>(() => factory.Create(connection));
    }

    private static IPlatformControllerFactory CreatePlatformFactory(TvPlatform platform)
    {
        var factory = Substitute.For<IPlatformControllerFactory>();
        factory.Platform.Returns(platform);
        factory.Create(Arg.Any<TvConnection>()).Returns(Substitute.For<ITvController>());
        return factory;
    }
}
