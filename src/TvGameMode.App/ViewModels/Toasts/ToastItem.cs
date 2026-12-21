using CommunityToolkit.Mvvm.Input;

namespace TvGameMode.App.ViewModels.Toasts;

public sealed class ToastItem(ToastMessage message)
{
    public ToastKind Kind => message.Kind;

    public string Title => message.Title;

    public string? Body => message.Body;

    public bool HasBody => !string.IsNullOrEmpty(message.Body);

    public bool HasAction => message.Action is not null;

    public string? ActionLabel => message.Action?.Label;

    public RelayCommand ActionCommand { get; } = new(() => message.Action?.Invoke(), () => message.Action is not null);
}
