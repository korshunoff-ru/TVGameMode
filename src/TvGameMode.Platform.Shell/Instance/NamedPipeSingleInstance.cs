using System.IO.Pipes;
using Microsoft.Extensions.Logging;

namespace TvGameMode.Platform.Shell.Instance;

internal sealed class NamedPipeSingleInstance(TimeProvider time, ILogger<NamedPipeSingleInstance> logger) : ISingleInstance
{
    private const string MutexName = @"Local\TVGameMode";
    private const string ActivateCommand = "activate";
    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan ShutdownTimeout = TimeSpan.FromSeconds(2);

    private readonly string _pipeName = $"TVGameMode.{Environment.UserName}";
    private readonly CancellationTokenSource _stop = new();
    private Mutex? _mutex;
    private Task? _server;

    public event EventHandler? ActivationRequested;

    public bool TryBecomePrimary()
    {
        _mutex = new Mutex(initiallyOwned: true, MutexName, out var isNew);
        if (!isNew)
        {
            _mutex.Dispose();
            _mutex = null;
            return false;
        }

        _server = Task.Run(() => ServeAsync(_stop.Token));
        return true;
    }

    public async Task<bool> SignalPrimaryAsync(CancellationToken cancellationToken)
    {
        using var timeout = new CancellationTokenSource(ConnectTimeout, time);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeout.Token);
        try
        {
            await SendActivateAsync(linked.Token).ConfigureAwait(false);
            return true;
        }
        catch (Exception exception) when (exception is IOException or OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("Primary instance did not accept activation: {Reason}", exception.Message);
            return false;
        }
    }

    public void Dispose()
    {
        _stop.Cancel();
        _server?.Wait(ShutdownTimeout);
        _mutex?.Dispose();
        _stop.Dispose();
    }

    private async Task SendActivateAsync(CancellationToken cancellationToken)
    {
        await using var client = new NamedPipeClientStream(".", _pipeName, PipeDirection.Out, PipeOptions.Asynchronous);
        await client.ConnectAsync(cancellationToken).ConfigureAwait(false);
        await using var writer = new StreamWriter(client) { AutoFlush = true };
        await writer.WriteLineAsync(ActivateCommand.AsMemory(), cancellationToken).ConfigureAwait(false);
    }

    private async Task ServeAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await ReceiveOnceAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (IOException exception)
            {
                logger.LogWarning("Activation pipe failed: {Reason}", exception.Message);
            }
        }
    }

    private async Task ReceiveOnceAsync(CancellationToken cancellationToken)
    {
        await using var server = new NamedPipeServerStream(_pipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
        await server.WaitForConnectionAsync(cancellationToken).ConfigureAwait(false);
        using var reader = new StreamReader(server);
        if (await reader.ReadLineAsync(cancellationToken).ConfigureAwait(false) == ActivateCommand)
            ActivationRequested?.Invoke(this, EventArgs.Empty);
    }
}
