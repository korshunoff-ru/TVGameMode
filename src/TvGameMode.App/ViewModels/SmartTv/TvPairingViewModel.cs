using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed partial class TvPairingViewModel : ObservableObject
{
    private const int MaxPortDigits = 5;
    private const int MaxCodeDigits = PairingCode.Length;

    private readonly TvDraft _draft;
    private readonly TvPairingService _service;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PairCommand))]
    private bool _isBusy;

    public TvPairingViewModel(TvDraft draft, TvPairingService service)
    {
        _draft = draft;
        _service = service;
        draft.Changed += (_, _) => OnPropertyChanged(string.Empty);
    }

    public PairingTexts Texts => PairingTexts.For(_draft.Tv.Platform);

    public bool IsAndroid => _draft.Tv.Platform == TvPlatform.Android;

    public bool IsPaired => _draft.IsPaired;

    public string StatusText => IsPaired ? Texts.PairedStatus : Texts.UnpairedStatus;

    public string AdbConnectPort
    {
        get => _draft.Input.AdbConnectPort ?? string.Empty;
        set => _draft.SetAdbConnectPort(DigitsOnly(value, MaxPortDigits));
    }

    public string AdbPairPort
    {
        get => _draft.Input.AdbPairPort ?? string.Empty;
        set => _draft.SetAdbPairPort(DigitsOnly(value, MaxPortDigits));
    }

    public string AdbPairingCode
    {
        get => _draft.Input.AdbPairingCode ?? string.Empty;
        set => _draft.SetAdbPairingCode(DigitsOnly(value, MaxCodeDigits));
    }

    public string? AdbConnectPortError => _draft.ErrorOf(SettingsField.AdbConnectPort);

    public string? AdbPairPortError => _draft.ErrorOf(SettingsField.AdbPairPort);

    public string? AdbPairingCodeError => _draft.ErrorOf(SettingsField.AdbPairingCode);

    [RelayCommand(CanExecute = nameof(CanPair))]
    private async Task PairAsync(CancellationToken cancellationToken)
    {
        IsBusy = true;
        try
        {
            if (await _service.PairAsync(cancellationToken) && IsAndroid)
                _draft.ClearAdbPairingInput();
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(string.Empty);
        }
    }

    private bool CanPair() => !IsBusy;

    private static string DigitsOnly(string text, int maxLength) =>
        new([.. text.Where(char.IsAsciiDigit).Take(maxLength)]);
}
