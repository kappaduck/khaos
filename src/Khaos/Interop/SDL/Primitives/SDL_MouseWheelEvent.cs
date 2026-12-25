// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL.Primitives;

[StructLayout(LayoutKind.Sequential)]
internal readonly struct SDL_MouseWheelEvent(uint windowID, float x, float y, float mouseX, float mouseY, SDL_MouseWheelDirection direction = SDL_MouseWheelDirection.Normal)
{
    public readonly SDL_EventType Type = SDL_EventType.MouseWheel;
    private readonly uint _reserved;
    private readonly ulong _timestamp;
    public readonly uint WindowID = windowID;
    private readonly uint _which;
    public readonly float X = x;
    public readonly float Y = y;
    public readonly SDL_MouseWheelDirection Direction = direction;
    public readonly float MouseX = mouseX;
    public readonly float MouseY = mouseY;
    private readonly int _integerX;
    private readonly int _integerY;
}
