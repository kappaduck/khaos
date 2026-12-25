// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL.Primitives;

[StructLayout(LayoutKind.Sequential)]
internal readonly struct SDL_GamepadAxisEvent(uint which, byte axis, short value)
{
    public readonly SDL_EventType Type = SDL_EventType.GamepadAxisMotion;
    private readonly uint _reserved;
    private readonly ulong _timestamp;
    public readonly uint Which = which;
    public readonly byte Axis = axis;
    private readonly byte _padding1;
    private readonly byte _padding2;
    private readonly byte _padding3;
    public readonly short Value = value;
    private readonly ushort _padding4;
}
