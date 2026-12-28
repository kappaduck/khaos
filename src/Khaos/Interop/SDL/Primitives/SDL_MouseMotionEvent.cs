// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL.Primitives;

[StructLayout(LayoutKind.Sequential)]
internal readonly struct SDL_MouseMotionEvent(uint windowID, float x, float y)
{
    public readonly SDL_EventType Type = SDL_EventType.MouseMotion;
    private readonly uint _reserved;
    private readonly ulong _timestamp;
    public readonly uint WindowID = windowID;
    public readonly uint Which;
    private readonly uint _state;
    public readonly float X = x;
    public readonly float Y = y;
    public readonly float XRel;
    public readonly float YRel;

    internal SDL_MouseMotionEvent(uint windowID, float x, float y, float xrel, float yrel, uint which = 0) : this(windowID, x, y)
    {
        Which = which;
        XRel = xrel;
        YRel = yrel;
    }
}
