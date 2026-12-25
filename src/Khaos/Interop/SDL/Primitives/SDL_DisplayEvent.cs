// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL.Primitives;

[StructLayout(LayoutKind.Sequential)]
internal readonly struct SDL_DisplayEvent(SDL_EventType type, uint displayID)
{
    public readonly SDL_EventType Type = type;
    private readonly uint _reserved;
    private readonly ulong _timestamp;
    public readonly uint DisplayID = displayID;
    private readonly int _data1;
    private readonly int _data2;
}
