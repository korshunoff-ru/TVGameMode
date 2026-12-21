using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Sandbox.Cli;

namespace TvGameMode.Sandbox.Commands;

public static class DisplayRequestParser
{
    private const char RefreshSeparator = '@';

    public static DisplayConfiguration Parse(ArgumentList arguments, IReadOnlyList<MonitorInfo> monitors)
    {
        var pc = ResolveMonitor(arguments.RequiredOption("pc"), monitors);
        var tv = ResolveMonitor(arguments.RequiredOption("tv"), monitors);
        var target = arguments.OptionEnum("target", Mode.Tv);
        var primary = arguments.OptionEnum("primary", target);
        return new DisplayConfiguration
        {
            Topology = arguments.RequiredEnum<Topology>("topology"),
            PcMonitor = pc,
            TvMonitor = tv,
            PrimaryMonitor = primary == Mode.Tv ? tv : pc,
            TargetMonitor = target == Mode.Tv ? tv : pc,
            Mode = arguments.Option("mode") is { } text ? ParseMode(text) : null,
            Hdr = arguments.OptionEnum("hdr", HdrSetting.Keep),
        };
    }

    private static MonitorId ResolveMonitor(string reference, IReadOnlyList<MonitorInfo> monitors) =>
        ListReference.Resolve(monitors, reference, monitor => $"{monitor.Name} {monitor.Id.Value}").Id;

    private static VideoMode ParseMode(string text)
    {
        var parts = text.Split(RefreshSeparator);
        if (parts is [var resolution, var refresh] && DisplayResolution.TryParse(resolution, out var parsed) && int.TryParse(refresh, out var hertz))
            return new VideoMode(parsed, hertz);

        throw new UsageException($"Invalid --mode '{text}', expected WxH@Hz");
    }
}
