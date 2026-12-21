using TvGameMode.App.Services;
using TvGameMode.Core.Domain;

namespace TvGameMode.App.ViewModels.Settings;

public sealed class ProfileEditorFactory(SettingsDraftSession session, DeviceCatalog catalog)
{
    public ProfileEditorViewModel Create(Mode mode) => new(mode, session, catalog);
}
