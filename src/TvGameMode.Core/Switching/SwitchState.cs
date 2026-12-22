using TvGameMode.Core.Audio;
using TvGameMode.Core.Display;

namespace TvGameMode.Core.Switching;

public sealed class SwitchState
{
    public bool IsTvReachable { get; set; }

    public bool IsStreamMissing { get; set; }

    public DisplaySnapshot? DisplaySnapshot { get; set; }

    public bool AreDisplaysApplied { get; set; }

    public AudioEndpoint? AudioEndpoint { get; set; }
}
