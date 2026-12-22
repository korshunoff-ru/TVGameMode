using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Resources;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed partial class AdbToolsViewModel : ObservableObject
{
    private readonly TvDraft _draft;
    private readonly IAdbToolchain _toolchain;
    private readonly TvReporter _reporter;
    private readonly ILinkOpener _links;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(DownloadCommand))]
    [NotifyPropertyChangedFor(nameof(DownloadText))]
    private bool _isDownloading;

    [ObservableProperty]
    private string? _failureText;

    public AdbToolsViewModel(TvDraft draft, IAdbToolchain toolchain, TvReporter reporter, ILinkOpener links)
    {
        _draft = draft;
        _toolchain = toolchain;
        _reporter = reporter;
        _links = links;
        draft.Changed += (_, _) => OnPropertyChanged(nameof(IsMissing));
    }

    public event EventHandler? Installed;

    public bool IsMissing => !_toolchain.IsInstalled(_draft.Tv.Adb.Path);

    public string DownloadText => IsDownloading ? Strings.AdbDownloading : Strings.AdbDownload;

    [RelayCommand]
    private void OpenLicense() => _links.Open(_toolchain.LicenseAddress);

    [RelayCommand(CanExecute = nameof(CanDownload))]
    private async Task DownloadAsync(CancellationToken cancellationToken)
    {
        IsDownloading = true;
        FailureText = null;
        try
        {
            var result = await _toolchain.InstallAsync(cancellationToken);
            _reporter.AdbInstallFinished(result);
            FailureText = result.IsSuccess ? null : Strings.ToastAdbDownloadFailedBody;
        }
        finally
        {
            IsDownloading = false;
            OnPropertyChanged(nameof(IsMissing));
        }

        if (!IsMissing)
            Installed?.Invoke(this, EventArgs.Empty);
    }

    private bool CanDownload() => !IsDownloading;
}
