// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL.Primitives;

[StructLayout(LayoutKind.Explicit, Size = 128)]
internal readonly struct SDL_Event
{
    [FieldOffset(0)]
    public readonly safe SDL_EventType Type;

    [FieldOffset(0)]
    public readonly safe SDL_DisplayEvent Display;

    [FieldOffset(0)]
    public readonly safe SDL_WindowEvent Window;

    [FieldOffset(0)]
    public readonly safe SDL_KeyboardEvent Key;

    [FieldOffset(0)]
    public readonly safe SDL_MouseMotionEvent Motion;

    [FieldOffset(0)]
    public readonly safe SDL_MouseButtonEvent Button;

    [FieldOffset(0)]
    public readonly safe SDL_MouseWheelEvent Wheel;

    [FieldOffset(0)]
    public readonly safe SDL_GamepadDeviceEvent GamepadDevice;

    [FieldOffset(0)]
    public readonly safe SDL_GamepadButtonEvent GamepadButton;

    [FieldOffset(0)]
    public readonly safe SDL_GamepadAxisEvent GamepadAxis;

    [FieldOffset(0)]
    public readonly safe SDL_UserEvent User;

    internal SDL_Event(SDL_EventType type) => Type = type;

    internal SDL_Event(SDL_DisplayEvent display) => Display = display;

    internal SDL_Event(SDL_WindowEvent window) => Window = window;

    internal SDL_Event(SDL_KeyboardEvent key) => Key = key;

    internal SDL_Event(SDL_MouseMotionEvent motion) => Motion = motion;

    internal SDL_Event(SDL_MouseButtonEvent button) => Button = button;

    internal SDL_Event(SDL_MouseWheelEvent wheel) => Wheel = wheel;

    internal SDL_Event(SDL_GamepadDeviceEvent gamepadDevice) => GamepadDevice = gamepadDevice;

    internal SDL_Event(SDL_GamepadButtonEvent gamepadButton) => GamepadButton = gamepadButton;

    internal SDL_Event(SDL_GamepadAxisEvent gamepadAxis) => GamepadAxis = gamepadAxis;

    internal SDL_Event(SDL_UserEvent user) => User = user;
}
