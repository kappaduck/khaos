// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL.Primitives;

[StructLayout(LayoutKind.Sequential)]
internal readonly struct SDL_GamepadButtonEvent(SDL_EventType type, uint which, byte button)
{
    public readonly SDL_EventType Type = type;
    private readonly uint _reserved;
    private readonly ulong _timestamp;
    public readonly uint Which = which;
    public readonly byte Button = button;
    private readonly byte _down;
    private readonly byte _padding1;
    private readonly byte _padding2;
}
