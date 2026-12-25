// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL.Primitives;

[StructLayout(LayoutKind.Sequential)]
internal readonly struct SDL_GamepadDeviceEvent(SDL_EventType type, uint which)
{
    public readonly SDL_EventType Type = type;
    private readonly uint _reserved;
    private readonly ulong _timestamp;
    public readonly uint Which = which;
}
