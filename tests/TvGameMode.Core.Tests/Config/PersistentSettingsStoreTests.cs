using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using TvGameMode.Core.Config;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Config;

public sealed class PersistentSettingsStoreTests : IDisposable
{
    private readonly TempDirectory _directory = new();
    private readonly ConfigPaths _paths;

    public PersistentSettingsStoreTests() => _paths = new ConfigPaths(_directory.Path);

    public void Dispose() => _directory.Dispose();

    [Fact]
    public async Task Update_persists_the_change_and_raises_the_event()
    {
        using var store = CreateStore();
        await store.LoadAsync(CancellationToken.None);
        AppSettings? raised = null;
        store.SettingsChanged += (_, settings) => raised = settings;

        await store.UpdateAsync(current => current with { LastMode = Mode.Tv }, CancellationToken.None);

        store.Current.LastMode.ShouldBe(Mode.Tv);
        raised.ShouldBe(store.Current);
        File.Exists(_paths.Config).ShouldBeTrue();
    }

    [Fact]
    public async Task Update_without_changes_writes_nothing_and_raises_nothing()
    {
        using var store = CreateStore();
        await store.LoadAsync(CancellationToken.None);
        var raised = false;
        store.SettingsChanged += (_, _) => raised = true;

        await store.UpdateAsync(current => current, CancellationToken.None);

        raised.ShouldBeFalse();
        File.Exists(_paths.Config).ShouldBeFalse();
    }

    [Fact]
    public async Task Load_restores_previously_saved_settings()
    {
        using (var writer = CreateStore())
        {
            await writer.LoadAsync(CancellationToken.None);
            await writer.UpdateAsync(current => current with { LastMode = Mode.Pc }, CancellationToken.None);
        }

        using var reader = CreateStore();
        await reader.LoadAsync(CancellationToken.None);

        reader.Current.LastMode.ShouldBe(Mode.Pc);
        reader.LastLoad!.Outcome.ShouldBe(ConfigLoadOutcome.Loaded);
    }

    private PersistentSettingsStore CreateStore() =>
        new(new ConfigStore(
            new ConfigFiles(_paths, TimeProvider.System, NullLogger<ConfigFiles>.Instance),
            new ConfigCodec(new ConfigMigrator([]), new FakeSecretProtector()),
            NullLogger<ConfigStore>.Instance));
}
