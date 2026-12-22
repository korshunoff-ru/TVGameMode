using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed partial class TvPairingViewModel : ObservableObject
{
    private const int MaxPortDigits = 5;
    private const int MaxCodeDigits = PairingCode.Length;

    private readonly TvDraft _draft;
    private readonly TvPairingService _service;
    private readonly IFilePicker _picker;
    private string _typedAdbPath = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PairCommand), nameof(PairWithoutCodeCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _failureText;

    public TvPairingViewModel(TvDraft draft, TvPairingService service, IFilePicker picker)
    {
        _draft = draft;
        _service = service;
        _picker = picker;
        draft.Changed += (_, _) => OnPropertyChanged(string.Empty);
    }

    public string AdbPath
    {
        get => AdbPathError is null ? _draft.Tv.Adb.Path ?? string.Empty : _typedAdbPath;
        set
        {
            _typedAdbPath = value;
            _draft.SetAdbPath(value);
        }
    }

    public string? AdbPathError => _draft.ErrorOf(SettingsField.AdbPath);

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
    private Task PairAsync(CancellationToken cancellationToken) => RunAsync(usesCode: true, cancellationToken);

    [RelayCommand(CanExecute = nameof(CanPair))]
    private Task PairWithoutCodeAsync(CancellationToken cancellationToken) => RunAsync(usesCode: false, cancellationToken);

    [RelayCommand]
    private void BrowseAdb()
    {
        if (_picker.PickAdbExecutable(_draft.Tv.Adb.Path) is { } path)
            AdbPath = path;
    }

    public async Task CheckAccessAsync(CancellationToken cancellationToken)
    {
        IsBusy = true;
        FailureText = null;
        try
        {
            await _service.CheckAccessAsync(cancellationToken);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanPair() => !IsBusy;

    private async Task RunAsync(bool usesCode, CancellationToken cancellationToken)
    {
        IsBusy = true;
        FailureText = null;
        try
        {
            var result = await _service.PairAsync(usesCode, cancellationToken);
            FailureText = result is { IsFailed: true } ? TvFailureTexts.Of(result.Failure) : null;
            if (result is { IsSuccess: true })
                _draft.ClearAdbPairingInput();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static string DigitsOnly(string text, int maxLength) =>
        new([.. text.Where(char.IsAsciiDigit).Take(maxLength)]);
}
