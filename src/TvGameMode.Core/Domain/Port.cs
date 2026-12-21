namespace TvGameMode.Core.Domain;

public readonly record struct Port
{
    public const int Min = 1;
    public const int Max = 65535;

    private Port(int value) => Value = value;

    public int Value { get; }

    public static bool TryCreate(int candidate, out Port port)
    {
        port = default;
        if (candidate is < Min or > Max)
            return false;

        port = new Port(candidate);
        return true;
    }
}
