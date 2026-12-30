// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Runtime.Intrinsics;

namespace KappaDuck.Khaos.Graphics.Rendering;

[StructLayout(LayoutKind.Sequential)]
internal readonly struct PackedVertex(Vector128<float> positionRedGreen, Vector128<float> blueAlphaTexture)
{
    internal readonly Vector128<float> PositionRedGreen = positionRedGreen;
    internal readonly Vector128<float> BlueAlphaTexture = blueAlphaTexture;

    internal static Span<PackedVertex> From(Span<SDL_Vertex> vertices) => unsafe (MemoryMarshal.Cast<SDL_Vertex, PackedVertex>(vertices));

    internal static ReadOnlySpan<PackedVertex> From(ReadOnlySpan<SDL_Vertex> vertices) => unsafe (MemoryMarshal.Cast<SDL_Vertex, PackedVertex>(vertices));
}
