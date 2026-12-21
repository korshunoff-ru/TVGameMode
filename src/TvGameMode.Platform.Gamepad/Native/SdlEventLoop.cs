using Microsoft.Extensions.Logging;
using SDL;

namespace TvGameMode.Platform.Gamepad.Native;

internal sealed unsafe class SdlEventLoop(SdlDeviceRegistry registry, ILogger<SdlEventLoop> logger) : IDisposable
{
    private const int WaitTimeoutMilliseconds = 200;
    private const string ThreadName = "sdl-gamepad";
    private const string EnabledHintValue = "1";
    private static readonly TimeSpan ShutdownTimeout = TimeSpan.FromSeconds(3);

    private readonly CancellationTokenSource _stop = new();
    private Thread? _thread;

    public void Start()
    {
        _thread = new Thread(Run) { IsBackground = true, Name = ThreadName };
        _thread.Start();
    }

    public void Dispose()
    {
        _stop.Cancel();
        _thread?.Join(ShutdownTimeout);
        _stop.Dispose();
    }

    private void Run()
    {
        if (!Initialize())
            return;

        AddConnectedGamepads();
        while (!_stop.IsCancellationRequested)
            WaitAndDispatch();

        registry.RemoveAll();
        SDL3.SDL_Quit();
    }

    private bool Initialize()
    {
        SDL3.SDL_SetHint(SDL3.SDL_HINT_JOYSTICK_ALLOW_BACKGROUND_EVENTS, EnabledHintValue);
        if (SDL3.SDL_Init(SDL_InitFlags.SDL_INIT_GAMEPAD))
            return true;

        logger.LogError("SDL initialization failed: {Reason}", SDL3.SDL_GetError());
        return false;
    }

    private void AddConnectedGamepads()
    {
        var count = 0;
        var ids = SDL3.SDL_GetGamepads(&count);
        for (var index = 0; index < count; index++)
            registry.Add(ids[index]);

        SDL3.SDL_free(ids);
    }

    private void WaitAndDispatch()
    {
        SDL_Event sdlEvent;
        if (SDL3.SDL_WaitEventTimeout(&sdlEvent, WaitTimeoutMilliseconds))
            Dispatch(sdlEvent);
    }

    private void Dispatch(SDL_Event sdlEvent)
    {
        switch ((SDL_EventType)sdlEvent.type)
        {
            case SDL_EventType.SDL_EVENT_GAMEPAD_ADDED:
                registry.Add(sdlEvent.gdevice.which);
                break;
            case SDL_EventType.SDL_EVENT_GAMEPAD_REMOVED:
                registry.Remove(sdlEvent.gdevice.which);
                break;
            case SDL_EventType.SDL_EVENT_GAMEPAD_BUTTON_DOWN:
            case SDL_EventType.SDL_EVENT_GAMEPAD_BUTTON_UP:
                registry.SetButton(sdlEvent.gbutton.which, (SDL_GamepadButton)sdlEvent.gbutton.button, sdlEvent.gbutton.down);
                break;
            case SDL_EventType.SDL_EVENT_GAMEPAD_AXIS_MOTION:
                registry.SetTrigger(sdlEvent.gaxis.which, (SDL_GamepadAxis)sdlEvent.gaxis.axis, sdlEvent.gaxis.value);
                break;
        }
    }
}
