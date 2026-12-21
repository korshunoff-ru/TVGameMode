using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using SDL;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;

namespace TvGameMode.Platform.Gamepad.Native;

internal sealed unsafe class SdlDeviceRegistry(ILogger<SdlDeviceRegistry> logger)
{
    private readonly ConcurrentDictionary<uint, GamepadDevice> _devices = new();
    private readonly Dictionary<uint, TrackedGamepad> _tracked = [];

    public event EventHandler<GamepadStateChange>? StateChanged;

    public event EventHandler<GamepadDevice>? DeviceConnected;

    public event EventHandler<GamepadDevice>? DeviceDisconnected;

    public IReadOnlyList<GamepadDevice> Snapshot() => [.. _devices.Values];

    public void Add(SDL_JoystickID id)
    {
        if (_tracked.ContainsKey((uint)id))
            return;

        var handle = SDL3.SDL_OpenGamepad(id);
        if (handle is null)
        {
            logger.LogWarning("Gamepad {GamepadId} could not be opened: {Reason}", (uint)id, SDL3.SDL_GetError());
            return;
        }

        var device = SdlDeviceInfo.Describe(id);
        _tracked[(uint)id] = new TrackedGamepad(device, (nint)handle);
        _devices[(uint)id] = device;
        logger.LogInformation("Gamepad {GamepadName} connected", device.Name);
        DeviceConnected?.Invoke(this, device);
    }

    public void Remove(SDL_JoystickID id)
    {
        if (!_tracked.Remove((uint)id, out var tracked))
            return;

        _devices.TryRemove((uint)id, out _);
        Release(tracked);
        logger.LogWarning("Gamepad {GamepadName} disconnected", tracked.Device.Name);
        DeviceDisconnected?.Invoke(this, tracked.Device);
    }

    public void SetButton(SDL_JoystickID id, SDL_GamepadButton button, bool isDown)
    {
        if (_tracked.TryGetValue((uint)id, out var tracked) && SdlButtonMap.TryMap(button, out var mapped))
            Update(tracked, mapped, isDown);
    }

    public void SetTrigger(SDL_JoystickID id, SDL_GamepadAxis axis, short value)
    {
        if (_tracked.TryGetValue((uint)id, out var tracked) && SdlButtonMap.TryMapTrigger(axis, out var mapped))
            Update(tracked, mapped, SdlButtonMap.IsTriggerPressed(value));
    }

    public void RemoveAll()
    {
        foreach (var id in _tracked.Keys.ToList())
            Remove((SDL_JoystickID)id);
    }

    private void Update(TrackedGamepad tracked, GamepadButtons button, bool isDown)
    {
        var updated = isDown ? tracked.Pressed | button : tracked.Pressed & ~button;
        if (updated == tracked.Pressed)
            return;

        tracked.Pressed = updated;
        StateChanged?.Invoke(this, new GamepadStateChange(tracked.Device, updated));
    }

    private void Release(TrackedGamepad tracked)
    {
        if (tracked.Pressed != GamepadButtons.None)
            StateChanged?.Invoke(this, new GamepadStateChange(tracked.Device, GamepadButtons.None));

        SDL3.SDL_CloseGamepad((SDL_Gamepad*)tracked.Handle);
    }
}
