using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Resources;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed partial class AdbToolsViewModel : ObservableObject
{
    private readonly TvDraft _draft;
    private readonly IAdbToolchain _toolchain;
    private readonly TvReporter _reporter;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(DownloadCommand))]
    private bool _isDownloading;

    public AdbToolsViewModel(TvDraft draft, IAdbToolchain toolchain, TvReporter reporter)
    {
        _draft = draft;
        _toolchain = toolchain;
        _reporter = reporter;
        draft.Changed += (_, _) => OnPropertyChanged(nameof(IsMissing));
    }

    public bool IsMissing => _draft.Tv.Platform == TvPlatform.Android && !_toolchain.IsInstalled(_draft.Tv.Adb.Path);

    public string LicenseText => string.Format(CultureInfo.CurrentCulture, Strings.AdbLicenseText, _toolchain.LicenseAddress);

    [RelayCommand(CanExecute = nameof(CanDownload))]
    private async Task DownloadAsync(CancellationToken cancellationToken)
    {
        IsDownloading = true;
        try
        {
            var result = await _toolchain.InstallAsync(cancellationToken);
            _reporter.AdbInstallFinished(result);
            if (result.IsSuccess && _toolchain.FindDownloaded() is { } path)
                _draft.SetAdbPath(path);
        }
        finally
        {
            IsDownloading = false;
            OnPropertyChanged(nameof(IsMissing));
        }
    }

    private bool CanDownload() => !IsDownloading;
}
