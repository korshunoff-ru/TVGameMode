namespace TvGameMode.Core.Domain;

public abstract record VolumeSetting
{
    private VolumeSetting()
    {
    }

    public sealed record Unchanged : VolumeSetting;

    public sealed record Level : VolumeSetting
    {
        public const int MinPercent = 0;
        public const int MaxPercent = 100;

        private Level(int percent) => Percent = percent;

        public int Percent { get; }

        public static bool TryCreate(int candidate, out Level level)
        {
            level = null!;
            if (candidate is < MinPercent or > MaxPercent)
                return false;

            level = new Level(candidate);
            return true;
        }
    }
}
