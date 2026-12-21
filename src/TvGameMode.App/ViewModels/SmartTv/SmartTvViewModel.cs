using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed class SmartTvViewModel : ObservableObject
{
    private const int FirstHdmiInput = 1;
    private const int HdmiInputCount = 4;

    private readonly TvDraft _draft;

    public SmartTvViewModel(TvDraft draft, SmartTvParts parts)
    {
        _draft = draft;
        Discovery = parts.Discovery;
        Pairing = parts.Pairing;
        Tests = parts.Tests;
        AdbTools = parts.AdbTools;
        draft.Changed += (_, _) => OnPropertyChanged(string.Empty);
    }

    public TvDiscoveryViewModel Discovery { get; }

    public TvPairingViewModel Pairing { get; }

    public TvTestsViewModel Tests { get; }

    public AdbToolsViewModel AdbTools { get; }

    public IReadOnlyList<ChoiceItem<TvPlatform>> PlatformOptions { get; } =
    [
        new(TvPlatform.Webos, Strings.PlatformWebOs),
        new(TvPlatform.Android, Strings.PlatformAndroid),
        new(TvPlatform.Tizen, Strings.PlatformTizen),
    ];

    public IReadOnlyList<DeviceOption> HdmiOptions { get; } =
        [.. Enumerable.Range(FirstHdmiInput, HdmiInputCount).Select(HdmiOptionOf)];

    public bool IsEnabled
    {
        get => _draft.Tv.IsEnabled;
        set => _draft.Edit(tv => tv with { IsEnabled = value });
    }

    public string Ip
    {
        get => _draft.Input.Ip ?? string.Empty;
        set => _draft.SetIp(value);
    }

    public string? IpError => _draft.ErrorOf(SettingsField.TvIp);

    public string Mac
    {
        get => _draft.Input.Mac ?? string.Empty;
        set => _draft.SetMac(value);
    }

    public string? MacError => _draft.ErrorOf(SettingsField.TvMac);

    public bool WakeOnLan
    {
        get => _draft.Tv.WakeOnLan;
        set => _draft.Edit(tv => tv with { WakeOnLan = value });
    }

    public double BootWaitSeconds
    {
        get => _draft.Tv.BootWait.TotalSeconds;
        set => _draft.Edit(tv => tv with { BootWait = TimeSpan.FromSeconds(value) });
    }

    public string HdmiInputId
    {
        get => _draft.Tv.HdmiInput.ToString(CultureInfo.InvariantCulture);
        set
        {
            if (int.TryParse(value, CultureInfo.InvariantCulture, out var input))
                _draft.Edit(tv => tv with { HdmiInput = input });
        }
    }

    public bool TurnOffOnPc
    {
        get => _draft.Tv.TurnOffOnPc;
        set => _draft.Edit(tv => tv with { TurnOffOnPc = value });
    }

    public TvPlatform Platform
    {
        get => _draft.Tv.Platform;
        set => _draft.Edit(tv => tv with { Platform = value });
    }

    private static DeviceOption HdmiOptionOf(int input) =>
        new(
            input.ToString(CultureInfo.InvariantCulture),
            string.Format(CultureInfo.CurrentCulture, Strings.HdmiInputName, input));
}
