using CommunityToolkit.Mvvm.ComponentModel;
using TvGameMode.App.Resources;
using TvGameMode.App.Services;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Settings;

public sealed class ProfileEditorViewModel : ObservableObject
{
    private static readonly string[] ValueProperties =
    [
        nameof(Topology), nameof(ResolutionId), nameof(Hdr), nameof(IsHdrEnabled), nameof(HdrDisabledReason),
        nameof(IsPrimaryVisible), nameof(TvIsPrimary), nameof(AudioId), nameof(ChangeVolume), nameof(VolumePercent),
        nameof(VolumeLabel), nameof(DisplayDelaySeconds),
    ];

    private readonly CultureCached<IReadOnlyList<ChoiceItem<Topology>>> _topologyOptions = new(() =>
    [
        new(Topology.Internal, Strings.TopologyInternal),
        new(Topology.External, Strings.TopologyExternal),
        new(Topology.Extend, Strings.TopologyExtend),
        new(Topology.Clone, Strings.TopologyClone),
    ]);

    private readonly CultureCached<IReadOnlyList<ChoiceItem<HdrSetting>>> _hdrOptions = new(() =>
    [
        new(HdrSetting.Keep, Strings.HdrKeep),
        new(HdrSetting.On, Strings.HdrOn),
        new(HdrSetting.Off, Strings.HdrOff),
    ]);

    private readonly Mode _mode;
    private readonly SettingsDraftSession _session;
    private readonly DeviceCatalog _catalog;
    private int _rememberedVolume = Defaults.VolumePercent;
    private IReadOnlyList<DeviceOption> _resolutionOptions = [];
    private IReadOnlyList<DeviceOption> _audioOptions = [];

    public ProfileEditorViewModel(Mode mode, SettingsDraftSession session, DeviceCatalog catalog)
    {
        _mode = mode;
        _session = session;
        _catalog = catalog;
        session.Changed += (_, _) => Refresh();
        catalog.Changed += (_, _) => Refresh();
        Refresh();
    }

    public IReadOnlyList<ChoiceItem<Topology>> TopologyOptions => _topologyOptions.Value;

    public IReadOnlyList<ChoiceItem<HdrSetting>> HdrOptions => _hdrOptions.Value;

    public bool IsTv => _mode == Mode.Tv;

    public string Title => IsTv ? Strings.DashboardTvMode : Strings.DashboardPcMode;

    public IReadOnlyList<DeviceOption> ResolutionOptions => _resolutionOptions;

    public IReadOnlyList<DeviceOption> AudioOptions => _audioOptions;

    public Topology Topology
    {
        get => Profile.Topology;
        set => Edit(profile => profile with { Topology = value });
    }

    public string ResolutionId
    {
        get => VideoModeIds.Of(Profile.Resolution, Profile.RefreshHz);
        set => Edit(profile => WithResolution(profile, value));
    }

    public HdrSetting Hdr
    {
        get => Profile.Hdr;
        set => Edit(profile => profile with { Hdr = value });
    }

    public bool IsHdrEnabled => Monitor is not null && _catalog.FindMonitor(Monitor.Id)?.SupportsHdr == true;

    public string? HdrDisabledReason =>
        IsHdrEnabled ? null : Monitor is null ? Strings.HdrChooseDisplayFirst : Strings.HdrNotSupported;

    public bool IsPrimaryVisible => IsTv && Profile.Topology is Topology.Extend or Topology.Clone;

    public bool TvIsPrimary
    {
        get => Profile.TvIsPrimary;
        set => Edit(profile => profile with { TvIsPrimary = value });
    }

    public string? AudioId
    {
        get => Profile.Audio?.Id.Value;
        set => Edit(profile => WithAudio(profile, value));
    }

    public bool ChangeVolume
    {
        get => Profile.Volume is VolumeSetting.Level;
        set => Edit(profile => profile with { Volume = value ? LevelOf(_rememberedVolume) : new VolumeSetting.Unchanged() });
    }

    public double VolumePercent
    {
        get => Profile.Volume is VolumeSetting.Level level ? level.Percent : _rememberedVolume;
        set => SetVolume((int)Math.Round(value));
    }

    public string VolumeLabel => ChangeVolume ? $"{VolumePercent:0}%" : Strings.ValueUnchanged;

    public double DisplayDelaySeconds
    {
        get => Profile.DisplayDelay.TotalSeconds;
        set => Edit(profile => profile with { DisplayDelay = TimeSpan.FromSeconds(value) });
    }

    private ProfileSettings Profile => IsTv ? _session.Current.TvProfile : _session.Current.PcProfile;

    private MonitorSelection? Monitor => IsTv ? _session.Current.Displays.Tv : _session.Current.Displays.Pc;

    private static VolumeSetting.Level LevelOf(int percent) =>
        VolumeSetting.Level.TryCreate(percent, out var level) ? level : throw new ArgumentOutOfRangeException(nameof(percent));

    private static ProfileSettings WithResolution(ProfileSettings profile, string? id) =>
        id == VideoModeIds.Unchanged
            ? profile with { Resolution = null, RefreshHz = null }
            : VideoModeIds.TryParse(id, out var resolution, out var refreshHz)
                ? profile with { Resolution = resolution, RefreshHz = refreshHz }
                : profile;

    private ProfileSettings WithAudio(ProfileSettings profile, string? id)
    {
        var option = _audioOptions.FirstOrDefault(candidate => candidate.Id == id);
        return option is not null && AudioEndpointId.TryCreate(option.Id, out var endpointId)
            ? profile with { Audio = new AudioSelection(endpointId, option.Name) }
            : profile;
    }

    private void SetVolume(int percent)
    {
        if (!VolumeSetting.Level.TryCreate(percent, out var level))
            return;

        _rememberedVolume = percent;
        Edit(profile => profile.Volume is VolumeSetting.Level ? profile with { Volume = level } : profile);
        OnPropertyChanged(nameof(VolumeLabel));
    }

    private void Edit(Func<ProfileSettings, ProfileSettings> change) =>
        _session.Update(settings => IsTv
            ? settings with { TvProfile = change(settings.TvProfile) }
            : settings with { PcProfile = change(settings.PcProfile) });

    private void Refresh()
    {
        if (Profile.Volume is VolumeSetting.Level current)
            _rememberedVolume = current.Percent;

        RebuildOptions();
        foreach (var property in ValueProperties)
            OnPropertyChanged(property);
    }

    private void RebuildOptions()
    {
        var profile = Profile;
        var resolutions = DeviceOptions.Resolutions(_catalog.FindMonitor(Monitor?.Id), profile.Resolution, profile.RefreshHz);
        var audio = DeviceOptions.Audio(_catalog.Endpoints, profile.Audio);
        if (!resolutions.SequenceEqual(_resolutionOptions))
        {
            _resolutionOptions = resolutions;
            OnPropertyChanged(nameof(ResolutionOptions));
        }

        if (!audio.SequenceEqual(_audioOptions))
        {
            _audioOptions = audio;
            OnPropertyChanged(nameof(AudioOptions));
        }
    }
}
