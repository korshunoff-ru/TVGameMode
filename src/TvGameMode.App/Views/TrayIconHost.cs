using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;
using H.NotifyIcon;
using TvGameMode.App.ViewModels.Tray;

namespace TvGameMode.App.Views;

public sealed class TrayIconHost : IDisposable
{
    private static readonly TimeSpan AnimationInterval = TimeSpan.FromMilliseconds(500);

    private readonly TrayViewModel _viewModel;
    private readonly DispatcherTimer _animation = new() { Interval = AnimationInterval };
    private TaskbarIcon? _icon;
    private bool _isDimmed;

    public TrayIconHost(TrayViewModel viewModel)
    {
        _viewModel = viewModel;
        _animation.Tick += OnAnimationTick;
        viewModel.PropertyChanged += OnViewModelChanged;
    }

    public void Show()
    {
        _icon = new TaskbarIcon
        {
            DataContext = _viewModel,
            ContextMenu = (ContextMenu)Application.Current.FindResource("TrayContextMenu"),
            NoLeftClickDelay = true,
            LeftClickCommand = _viewModel.ShowWindowCommand,
            DoubleClickCommand = _viewModel.ShowWindowCommand,
        };
        _icon.SetBinding(TaskbarIcon.ToolTipTextProperty, new Binding(nameof(TrayViewModel.ToolTipText)));
        _icon.SetBinding(UIElement.VisibilityProperty, new Binding(nameof(TrayViewModel.IsVisible)) { Converter = new BooleanToVisibilityConverter() });
        UpdateIcon();
        _icon.ForceCreate(enablesEfficiencyMode: false);
    }

    public void Dispose()
    {
        _animation.Stop();
        _viewModel.PropertyChanged -= OnViewModelChanged;
        _icon?.Dispose();
    }

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(TrayViewModel.Icon) or nameof(TrayViewModel.IsAnimating))
            UpdateIcon();
    }

    private void OnAnimationTick(object? sender, EventArgs e)
    {
        _isDimmed = !_isDimmed;
        UpdateIcon();
    }

    private void UpdateIcon()
    {
        if (_viewModel.IsAnimating)
            _animation.Start();
        else
            StopAnimation();

        ReplaceIcon(TrayIconRenderer.Render(_viewModel.Icon, _isDimmed));
    }

    private void ReplaceIcon(System.Drawing.Icon next)
    {
        if (_icon is null)
        {
            next.Dispose();
            return;
        }

        var previous = _icon.Icon;
        _icon.Icon = next;
        previous?.Dispose();
    }

    private void StopAnimation()
    {
        _animation.Stop();
        _isDimmed = false;
    }
}
