using TvGameMode.Core.Audio;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Switching;

public sealed class SwitchContext(AppSettings settings, Mode target)
{
    public AppSettings Settings { get; private set; } = settings;

    public Mode Target { get; } = target;

    public SwitchState State { get; } = new();

    public ProfileSettings Profile => Target == Mode.Tv ? Settings.TvProfile : Settings.PcProfile;

    public AudioRoles AudioRoles =>
        Settings.Audio.AlsoSetCommunications
            ? AudioRoles.Console | AudioRoles.Multimedia | AudioRoles.Communications
            : AudioRoles.Console | AudioRoles.Multimedia;

    public void UseSettings(AppSettings updated) => Settings = updated;
}
