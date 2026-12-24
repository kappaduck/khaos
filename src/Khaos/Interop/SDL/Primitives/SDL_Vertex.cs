// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Interop.SDL.Primitives;

[StructLayout(LayoutKind.Sequential)]
internal readonly struct SDL_Vertex(Point position, SDL_FColor color, Point textureCoordinates)
{
    public readonly Point Position = position;
    public readonly SDL_FColor Color = color;
    public readonly Point TextureCoordinates = textureCoordinates;

    internal SDL_Vertex(Point position, SDL_FColor color) : this(position, color, default)
    {
    }
}
