namespace TvGameMode.Tv.AndroidAdb.Process;

public sealed record ProcessArgument(string Value, bool IsSecret = false)
{
    private const string MaskedText = "******";

    public static implicit operator ProcessArgument(string value) => new(value);

    public string Displayed => IsSecret ? MaskedText : Value;

    public override string ToString() => Displayed;
}
