namespace TvGameMode.Core.Security;

public readonly record struct Secret(string Value)
{
    private const string MaskedText = "******";

    public override string ToString() => MaskedText;
}
