using CommunityToolkit.Mvvm.ComponentModel;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Dashboard;

namespace TvGameMode.App.ViewModels.Setup;

public sealed class WelcomeViewModel(TimeProvider time, IUiContext ui) : ObservableObject, IDisposable
{
    private static readonly TimeSpan ScreenTime = TimeSpan.FromSeconds(2.5);

    private ITimer? _timer;
    private bool _isTvLit;

    public SceneScreen Pc => new(Strings.WizardComputer, null, !_isTvLit, IsTarget: false);

    public SceneScreen Tv => new(Strings.DeviceTv, null, _isTvLit, IsTarget: false);

    public void Enter()
    {
        Leave();
        _isTvLit = false;
        Refresh();
        _timer = time.CreateTimer(_ => ui.Post(MovePicture), null, ScreenTime, ScreenTime);
    }

    public void Leave()
    {
        _timer?.Dispose();
        _timer = null;
    }

    public void Refresh() => OnPropertyChanged(string.Empty);

    public void Dispose() => Leave();

    private void MovePicture()
    {
        _isTvLit = !_isTvLit;
        Refresh();
    }
}
