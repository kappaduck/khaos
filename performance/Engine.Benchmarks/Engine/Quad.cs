// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Benchmarks.Engine;

internal static class Quad
{
    internal const int Vertices = 6;

    internal static void Write(Rect bounds, Color color, Rect region, Span<Vertex> vertices)
    {
        Vertex topLeft = new(bounds.TopLeft, color, region.TopLeft);
        Vertex topRight = new(bounds.TopRight, color, region.TopRight);
        Vertex bottomRight = new(bounds.BottomRight, color, region.BottomRight);
        Vertex bottomLeft = new(bounds.BottomLeft, color, region.BottomLeft);

        vertices[0] = topLeft;
        vertices[1] = topRight;
        vertices[2] = bottomRight;
        vertices[3] = topLeft;
        vertices[4] = bottomRight;
        vertices[5] = bottomLeft;
    }
}
