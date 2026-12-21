using Microsoft.Extensions.Logging;
using NSubstitute;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tv;
using TvGameMode.Tv.Network.Discovery;
using TvGameMode.Tv.Tests.Support;

namespace TvGameMode.Tv.Tests.Discovery;

public sealed class TvAddressRelocatorTests
{
    private const string Uuid = "a9c3c1c2-0f4b-4a2e-8a56-1d2c3e4f5a6b";

    private readonly ITvDiscovery _discovery = Substitute.For<ITvDiscovery>();
    private readonly ISettingsStore _store = Substitute.For<ISettingsStore>();
    private readonly ListLogger<TvAddressRelocator> _logger = new();
    private AppSettings _settings = CreateSettings();

    [Fact]
    public async Task Moved_tv_updates_the_address_keeps_the_pairing_and_logs_a_warning()
    {
        var relocated = await RelocateToAsync(Ips.Parse("192.168.1.77"));

        relocated.ShouldBeTrue();
        _settings.SmartTv.Ip.ShouldBe(Ips.Parse("192.168.1.77"));
        _settings.Pairings[new PairingKey(TvPlatform.Webos, Ips.Parse("192.168.1.77"))].Value.ShouldBe("client-key");
        _settings.Pairings.ContainsKey(new PairingKey(TvPlatform.Webos, Ips.Tv)).ShouldBeFalse();
        _logger.Entries.ShouldContain(entry => entry.Level == LogLevel.Warning && entry.Message.Contains("192.168.1.77"));
    }

    [Fact]
    public async Task Tv_at_the_same_address_changes_nothing()
    {
        var relocated = await RelocateToAsync(Ips.Tv);

        relocated.ShouldBeFalse();
        await _store.DidNotReceive().UpdateAsync(Arg.Any<Func<AppSettings, AppSettings>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Tv_that_cannot_be_found_changes_nothing()
    {
        _discovery.FindAsync(Arg.Any<TvIdentity>(), Arg.Any<CancellationToken>()).Returns((DiscoveredTv?)null);
        ConfigureStore();

        var relocated = await new TvAddressRelocator(_discovery, _store, _logger).TryRelocateAsync(CancellationToken.None);

        relocated.ShouldBeFalse();
    }

    [Fact]
    public async Task Tv_without_uuid_and_mac_is_not_searched()
    {
        _settings = _settings with { SmartTv = _settings.SmartTv with { Uuid = null, Mac = null } };
        ConfigureStore();

        var relocated = await new TvAddressRelocator(_discovery, _store, _logger).TryRelocateAsync(CancellationToken.None);

        relocated.ShouldBeFalse();
        await _discovery.DidNotReceive().FindAsync(Arg.Any<TvIdentity>(), Arg.Any<CancellationToken>());
    }

    private async Task<bool> RelocateToAsync(IpAddressV4 foundIp)
    {
        _discovery.FindAsync(Arg.Any<TvIdentity>(), Arg.Any<CancellationToken>())
            .Returns(new DiscoveredTv("TV", foundIp, TvPlatform.Webos, Uuid, true));
        ConfigureStore();
        return await new TvAddressRelocator(_discovery, _store, _logger).TryRelocateAsync(CancellationToken.None);
    }

    private void ConfigureStore()
    {
        _store.Current.Returns(_ => _settings);
        _store.UpdateAsync(Arg.Any<Func<AppSettings, AppSettings>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                _settings = call.Arg<Func<AppSettings, AppSettings>>()(_settings);
                return Task.CompletedTask;
            });
    }

    private static AppSettings CreateSettings() =>
        new()
        {
            SmartTv = new SmartTvSettings
            {
                IsEnabled = true,
                Platform = TvPlatform.Webos,
                Name = "Living room",
                Ip = Ips.Tv,
                Uuid = Uuid,
            },
            Pairings = System.Collections.Immutable.ImmutableDictionary<PairingKey, Secret>.Empty
                .Add(new PairingKey(TvPlatform.Webos, Ips.Tv), new Secret("client-key")),
        };
}
