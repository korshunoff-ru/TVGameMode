using System.Text.RegularExpressions;

namespace TvGameMode.Core.Domain;

public readonly partial record struct MacAddress
{
    private const char CanonicalSeparator = ':';
    private const char AlternativeSeparator = '-';

    private MacAddress(string value) => Value = value;

    public string Value { get; }

    public static bool TryCreate(string? candidate, out MacAddress address)
    {
        address = default;
        var text = candidate?.Trim();
        if (text is null || !Pattern().IsMatch(text))
            return false;

        var canonical = text.Replace(AlternativeSeparator, CanonicalSeparator).ToUpperInvariant();
        address = new MacAddress(canonical);
        return true;
    }

    [GeneratedRegex("""^[0-9A-Fa-f]{2}([:-])[0-9A-Fa-f]{2}(\1[0-9A-Fa-f]{2}){4}$""")]
    private static partial Regex Pattern();
}
