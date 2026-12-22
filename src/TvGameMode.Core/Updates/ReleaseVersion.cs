namespace TvGameMode.Core.Updates;

public sealed record ReleaseVersion(Version Number, string Prerelease) : IComparable<ReleaseVersion>
{
    private const char TagPrefix = 'v';
    private const char MetadataSeparator = '+';
    private const char PrereleaseSeparator = '-';
    private const char IdentifierSeparator = '.';

    public bool IsPrerelease => Prerelease.Length > 0;

    public static ReleaseVersion? Parse(string? text)
    {
        var parts = (text ?? string.Empty).Trim().TrimStart(TagPrefix).Split(MetadataSeparator)[0].Split(PrereleaseSeparator, 2);
        return Version.TryParse(parts[0], out var number)
            ? new ReleaseVersion(number, parts.Length > 1 ? parts[1] : string.Empty)
            : null;
    }

    public int CompareTo(ReleaseVersion? other)
    {
        if (other is null)
            return 1;

        var byNumber = Number.CompareTo(other.Number);
        return byNumber != 0 ? byNumber : ComparePrerelease(other);
    }

    public static bool operator >(ReleaseVersion left, ReleaseVersion right) => left.CompareTo(right) > 0;

    public static bool operator <(ReleaseVersion left, ReleaseVersion right) => left.CompareTo(right) < 0;

    public static bool operator >=(ReleaseVersion left, ReleaseVersion right) => left.CompareTo(right) >= 0;

    public static bool operator <=(ReleaseVersion left, ReleaseVersion right) => left.CompareTo(right) <= 0;

    public override string ToString() => IsPrerelease ? $"{Number}{PrereleaseSeparator}{Prerelease}" : Number.ToString();

    private int ComparePrerelease(ReleaseVersion other)
    {
        if (!IsPrerelease || !other.IsPrerelease)
            return other.IsPrerelease.CompareTo(IsPrerelease);

        var mine = Prerelease.Split(IdentifierSeparator);
        var theirs = other.Prerelease.Split(IdentifierSeparator);
        var difference = mine.Zip(theirs, CompareIdentifiers).FirstOrDefault(result => result != 0);
        return difference != 0 ? difference : mine.Length.CompareTo(theirs.Length);
    }

    private static int CompareIdentifiers(string left, string right) =>
        (int.TryParse(left, out var leftNumber), int.TryParse(right, out var rightNumber)) switch
        {
            (true, true) => leftNumber.CompareTo(rightNumber),
            (true, false) => -1,
            (false, true) => 1,
            _ => string.CompareOrdinal(left, right),
        };
}
