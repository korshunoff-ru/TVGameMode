using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Tv;
using TvGameMode.Sandbox.Cli;

namespace TvGameMode.Sandbox.Commands;

public sealed class TvCommands : ICommandGroup
{
    public const string Usage = """
        tv discover
        tv ping <ip> <port>
        tv wake <mac> <ip>
        """;

    private readonly ITvReachability _reachability;
    private readonly IWakeOnLan _wakeOnLan;
    private readonly ITvDiscovery _discovery;
    private readonly SandboxConsole _console;
    private readonly SubcommandTable _table;

    public TvCommands(ITvReachability reachability, IWakeOnLan wakeOnLan, ITvDiscovery discovery, SandboxConsole console)
    {
        _reachability = reachability;
        _wakeOnLan = wakeOnLan;
        _discovery = discovery;
        _console = console;
        _table = new SubcommandTable(console, Usage)
            .Add("discover", DiscoverAsync)
            .Add("ping", PingAsync)
            .Add("wake", WakeAsync);
    }

    public Task<int> RunAsync(ArgumentList arguments, CancellationToken cancellationToken) =>
        _table.RunAsync(arguments, cancellationToken);

    private async Task<int> DiscoverAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        foreach (var tv in await _discovery.DiscoverAsync(cancellationToken))
            _console.Line($"{tv.Name} {tv.Ip.Value} {tv.Platform} online={tv.IsOnline} mac={await FindMacAsync(tv, cancellationToken)}");

        return ExitCodes.Success;
    }

    private async Task<int> PingAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        var endpoint = new TvEndpoint(ParseIp(arguments.RequiredPositional(0, "ip")), ParsePort(arguments.RequiredPositional(1, "port")));
        var isReachable = await _reachability.IsReachableAsync(endpoint, cancellationToken);
        _console.Line($"reachable={isReachable}");
        return isReachable ? ExitCodes.Success : ExitCodes.Failure;
    }

    private async Task<int> WakeAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        var mac = MacAddress.TryCreate(arguments.RequiredPositional(0, "mac"), out var parsedMac) ? parsedMac : throw new UsageException("Invalid <mac>");
        var ip = ParseIp(arguments.RequiredPositional(1, "ip"));
        return _console.Report(await _wakeOnLan.SendAsync(mac, ip, cancellationToken));
    }

    private static IpAddressV4 ParseIp(string text) =>
        IpAddressV4.TryCreate(text, out var ip) ? ip : throw new UsageException("Invalid <ip>");

    private static Port ParsePort(string text) =>
        Port.TryParse(text, out var port) ? port : throw new UsageException("Invalid <port>");

    private async Task<string> FindMacAsync(DiscoveredTv tv, CancellationToken cancellationToken) =>
        (await _discovery.ResolveMacAsync(tv.Ip, cancellationToken))?.Value ?? "unknown";
}
