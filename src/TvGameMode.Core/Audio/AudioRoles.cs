namespace TvGameMode.Core.Audio;

[Flags]
public enum AudioRoles
{
    None = 0,
    Console = 1 << 0,
    Multimedia = 1 << 1,
    Communications = 1 << 2,
}
