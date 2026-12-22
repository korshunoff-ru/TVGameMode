using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Switching;

namespace TvGameMode.Core.Modes;

public static class ModeDetector
{
    private static readonly Mode[] Candidates = [Mode.Pc, Mode.Tv];

    public static Mode Detect(AppSettings settings, DisplayState state)
    {
        if (settings.SmartTv.IsStreaming)
            return settings.LastMode ?? Mode.Pc;

        var matches = Candidates.Where(mode => Matches(settings, mode, state)).ToList();
        return matches is [var only] ? only : settings.LastMode ?? Guess(settings, state);
    }

    private static Mode Guess(AppSettings settings, DisplayState state) =>
        state.PrimaryMonitor is { } primary && primary == settings.Displays.Tv?.Id ? Mode.Tv : Mode.Pc;

    private static bool Matches(AppSettings settings, Mode mode, DisplayState state)
    {
        if (!DisplayConfigurationFactory.TryCreate(settings, mode, out var expected))
            return false;

        var expectedActive = ExpectedActive(expected);
        return expectedActive.SetEquals(state.ActiveMonitors)
            && state.PrimaryMonitor == expected.PrimaryMonitor
            && state.IsCloned == (expected.Topology == Topology.Clone);
    }

    private static HashSet<MonitorId> ExpectedActive(DisplayConfiguration expected) =>
        expected.Topology switch
        {
            Topology.Internal => [expected.PcMonitor],
            Topology.External => [expected.TvMonitor],
            _ => [expected.PcMonitor, expected.TvMonitor],
        };
}
