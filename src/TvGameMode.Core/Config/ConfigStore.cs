using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config;

public sealed class ConfigStore(ConfigFiles files, ConfigCodec codec, ILogger<ConfigStore> logger) : IDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private JsonObject _loadedRoot = [];

    public async Task<ConfigLoadResult> LoadAsync(CancellationToken cancellationToken)
    {
        var mainExists = files.MainExists;
        var main = await ReadParsedAsync(files.ReadMainAsync, cancellationToken).ConfigureAwait(false);
        if (main is not null)
            return Accept(main, ConfigLoadOutcome.Loaded);

        var backup = await ReadParsedAsync(files.ReadBackupAsync, cancellationToken).ConfigureAwait(false);
        return backup is not null ? RestoreFromBackup(mainExists, backup) : StartFresh(mainExists);
    }

    public async Task SaveAsync(AppSettings settings, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            _loadedRoot = await Task.Run(() => PersistAsync(settings, cancellationToken), cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<JsonObject> PersistAsync(AppSettings settings, CancellationToken cancellationToken)
    {
        var root = codec.BuildRoot(settings, _loadedRoot);
        await files.WriteAtomicallyAsync(ConfigCodec.ToText(root), cancellationToken).ConfigureAwait(false);
        return root;
    }

    public void Dispose() => _gate.Dispose();

    private async Task<ParsedConfig?> ReadParsedAsync(Func<CancellationToken, Task<string?>> read, CancellationToken cancellationToken)
    {
        var text = await read(cancellationToken).ConfigureAwait(false);
        return text is not null && codec.TryParse(text, out var parsed) ? parsed : null;
    }

    private ConfigLoadResult Accept(ParsedConfig parsed, ConfigLoadOutcome outcome)
    {
        _loadedRoot = parsed.Root;
        if (parsed.WereSecretsReset)
            logger.LogWarning("Pairing secrets could not be decrypted and were reset");

        return new ConfigLoadResult(parsed.Settings, outcome, parsed.WereSecretsReset);
    }

    private ConfigLoadResult RestoreFromBackup(bool mainExists, ParsedConfig restored)
    {
        if (mainExists)
            files.QuarantineMain();

        files.RestoreMainFromBackup();
        return Accept(restored, ConfigLoadOutcome.RestoredFromBackup);
    }

    private ConfigLoadResult StartFresh(bool mainExists)
    {
        _loadedRoot = [];
        if (!mainExists)
            return new ConfigLoadResult(new AppSettings(), ConfigLoadOutcome.FirstRun, false);

        logger.LogWarning("Config and its backup are unreadable, starting with defaults");
        files.QuarantineMain();
        return new ConfigLoadResult(new AppSettings(), ConfigLoadOutcome.ResetAfterCorruption, false);
    }
}
