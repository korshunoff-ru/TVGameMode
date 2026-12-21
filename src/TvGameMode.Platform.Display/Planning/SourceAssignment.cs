using TvGameMode.Platform.Display.Native;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Planning;

internal static class SourceAssignment
{
    public static DISPLAYCONFIG_PATH_INFO[]? Distinct(IReadOnlyList<DISPLAYCONFIG_PATH_INFO[]> candidates)
    {
        var usedSources = new HashSet<DeviceKey>();
        var chosen = new List<DISPLAYCONFIG_PATH_INFO>();
        foreach (var paths in candidates)
        {
            var free = paths.Where(path => !usedSources.Contains(PathKeys.Source(path))).ToList();
            if (free.Count == 0)
                return null;

            usedSources.Add(PathKeys.Source(free[0]));
            chosen.Add(free[0]);
        }

        return [.. chosen];
    }

    public static DISPLAYCONFIG_PATH_INFO[]? Shared(IReadOnlyList<DISPLAYCONFIG_PATH_INFO[]> candidates)
    {
        foreach (var first in candidates[0])
        {
            var source = PathKeys.Source(first);
            var matches = candidates.Select(paths => paths.Where(path => PathKeys.Source(path) == source).Cast<DISPLAYCONFIG_PATH_INFO?>().FirstOrDefault()).ToList();
            if (matches.All(match => match is not null))
                return [.. matches.Select(match => match!.Value)];
        }

        return null;
    }
}
