// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;

namespace KappaDuck.Khaos.Interop.SDL.Primitives;

[StructLayout(LayoutKind.Sequential)]
internal readonly struct SDL_FColor(float r, float g, float b, float a)
{
    private const float Opaque = byte.MaxValue;

    public readonly float R = r;
    public readonly float G = g;
    public readonly float B = b;
    public readonly float A = a;

    internal SDL_FColor(Color color) : this(color.R / Opaque, color.G / Opaque, color.B / Opaque, color.A / Opaque)
    {
    }
}
