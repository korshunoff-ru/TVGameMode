using TvGameMode.Core.Config.Documents;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config.Mappers;

internal static class SelectionMapper
{
    public static DisplayAssignment ReadDisplays(DisplaysDocument? document) =>
        new() { Pc = ReadMonitor(document?.Pc), Tv = ReadMonitor(document?.Tv) };

    public static DisplaysDocument WriteDisplays(DisplayAssignment displays) =>
        new() { Pc = WriteMonitor(displays.Pc), Tv = WriteMonitor(displays.Tv) };

    public static AudioSelection? ReadAudio(AudioSelectionDocument? document) =>
        AudioEndpointId.TryCreate(document?.Id, out var id)
            ? new AudioSelection(id, document?.Name ?? string.Empty)
            : null;

    public static AudioSelectionDocument? WriteAudio(AudioSelection? audio) =>
        audio is null ? null : new AudioSelectionDocument { Id = audio.Id.Value, Name = audio.Name };

    private static MonitorSelection? ReadMonitor(MonitorDocument? document) =>
        MonitorId.TryCreate(document?.Path, out var id)
            ? new MonitorSelection(id, document?.Name ?? string.Empty, document?.EdidCode)
            : null;

    private static MonitorDocument? WriteMonitor(MonitorSelection? monitor) =>
        monitor is null ? null : new MonitorDocument { Path = monitor.Id.Value, Name = monitor.Name, EdidCode = monitor.EdidCode };
}
