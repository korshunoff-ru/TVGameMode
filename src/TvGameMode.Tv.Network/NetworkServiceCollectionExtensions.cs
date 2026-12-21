using System.Runtime.Versioning;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TvGameMode.Core.Ports;
using TvGameMode.Tv.Network.Arp;
using TvGameMode.Tv.Network.Discovery;
using TvGameMode.Tv.Network.Discovery.Mdns;
using TvGameMode.Tv.Network.Discovery.Ssdp;
using TvGameMode.Tv.Network.Http;
using TvGameMode.Tv.Network.Reachability;
using TvGameMode.Tv.Network.WebSockets;
using TvGameMode.Tv.Network.Wol;

namespace TvGameMode.Tv.Network;

public static class NetworkServiceCollectionExtensions
{
    private const string WindowsVersion = "windows6.0.6000";

    [SupportedOSPlatform(WindowsVersion)]
    public static IServiceCollection AddNetworkTv(this IServiceCollection services) =>
        services
            .AddTransport()
            .AddReachability()
            .AddDiscovery();

    private static IServiceCollection AddTransport(this IServiceCollection services)
    {
        services.TryAddSingleton<HttpClient>();
        return services
            .AddSingleton<ITextHttpClient, HttpTextClient>()
            .AddSingleton<ITvWebSocketConnector, ClientWebSocketConnector>();
    }

    private static IServiceCollection AddReachability(this IServiceCollection services) =>
        services
            .AddSingleton<IUdpSender, UdpSender>()
            .AddSingleton<IBroadcastAddressSource, NetworkInterfaceBroadcastAddressSource>()
            .AddSingleton<WakeOnLanTargets>()
            .AddSingleton<IWakeOnLan, WakeOnLanSender>()
            .AddSingleton<ITcpConnector, TcpConnector>()
            .AddSingleton<ITvReachability, TvReachability>();

    [SupportedOSPlatform(WindowsVersion)]
    private static IServiceCollection AddDiscovery(this IServiceCollection services) =>
        services
            .AddSingleton<IArpTable, WindowsArpTable>()
            .AddSingleton<IHostPinger, IcmpHostPinger>()
            .AddSingleton<ArpMacResolver>()
            .AddSingleton<IDatagramExchange, UdpDatagramExchange>()
            .AddSingleton<SsdpScanner>()
            .AddSingleton<MdnsScanner>()
            .AddSingleton<ITvDiscovery, TvDiscoveryService>()
            .AddSingleton<ITvAddressRelocator, TvAddressRelocator>();
}
