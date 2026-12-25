// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL.Primitives;

[StructLayout(LayoutKind.Sequential)]
internal readonly struct SDL_MouseButtonEvent(SDL_EventType type, uint windowID, byte button, byte clicks, float x, float y)
{
    public readonly SDL_EventType Type = type;
    private readonly uint _reserved;
    private readonly ulong _timestamp;
    public readonly uint WindowID = windowID;
    private readonly uint _which;
    public readonly byte Button = button;
    private readonly byte _down;
    public readonly byte Clicks = clicks;
    private readonly byte _padding;
    public readonly float X = x;
    public readonly float Y = y;
}
