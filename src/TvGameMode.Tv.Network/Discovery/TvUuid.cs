namespace TvGameMode.Tv.Network.Discovery;

public static class TvUuid
{
    private const string Prefix = "uuid:";
    private const string Dash = "-";

    public static bool AreSame(string? left, string? right) =>
        left is not null && right is not null && Normalize(left) == Normalize(right);

    private static string Normalize(string uuid) =>
        uuid.Trim()
            .Replace(Prefix, string.Empty, StringComparison.OrdinalIgnoreCase)
            .Replace(Dash, string.Empty, StringComparison.Ordinal)
            .ToUpperInvariant();
}
