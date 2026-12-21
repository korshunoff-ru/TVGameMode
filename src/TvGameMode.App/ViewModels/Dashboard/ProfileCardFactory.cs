using TvGameMode.App.Infrastructure;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.ViewModels.Dashboard;

public sealed class ProfileCardFactory(ModeCoordinator coordinator, IObservableSettingsStore settings, IUiContext ui)
{
    public ProfileCardViewModel Create(Mode mode) => new(mode, coordinator, settings, ui);
}
