using System.Globalization;

namespace TvGameMode.Sandbox.Cli;

public static class ListReference
{
    public static T Resolve<T>(IReadOnlyList<T> items, string reference, Func<T, string> keyOf)
    {
        if (int.TryParse(reference, NumberStyles.None, CultureInfo.InvariantCulture, out var number))
            return items.ElementAtOrDefault(number - 1) ?? throw new UsageException($"No item #{number}");

        var matches = items.Where(item => keyOf(item).Contains(reference, StringComparison.OrdinalIgnoreCase)).ToList();
        return matches.Count == 1 ? matches[0] : throw new UsageException($"'{reference}' matches {matches.Count} items");
    }
}
