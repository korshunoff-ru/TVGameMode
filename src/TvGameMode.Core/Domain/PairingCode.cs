namespace TvGameMode.Core.Domain;

public readonly record struct PairingCode
{
    public const int Length = 6;
    private const string MaskedText = "******";

    private PairingCode(string digits) => Digits = digits;

    public string Digits { get; }

    public static bool TryCreate(string? candidate, out PairingCode code)
    {
        code = default;
        if (candidate is not { Length: Length } || !candidate.All(char.IsAsciiDigit))
            return false;

        code = new PairingCode(candidate);
        return true;
    }

    public override string ToString() => MaskedText;
}
