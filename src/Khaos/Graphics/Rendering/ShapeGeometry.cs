// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Graphics.Rendering;

internal static class ShapeGeometry
{
    private const int QuadIndices = 6;
    private const int QuadVertices = 4;
    private const int TriangleIndices = 3;

    internal const int ImageIndices = QuadIndices;
    internal const int ImageVertices = QuadVertices;
    internal const int LineIndices = QuadIndices;
    internal const int LineVertices = QuadVertices;
    internal const int RectangleIndices = QuadIndices;
    internal const int RectangleOutlineIndices = QuadVertices * QuadIndices;
    internal const int RectangleOutlineVertices = 2 * QuadVertices;
    internal const int RectangleVertices = QuadVertices;

    internal static bool CanBeSeen(float length) => length > 0f;

    internal static bool CanBeSeen(Rect rectangle) => CanBeSeen(rectangle.Width) && CanBeSeen(rectangle.Height);

    internal static int DiscIndices(int segments) => segments * TriangleIndices;

    internal static int DiscVertices(int segments) => segments + 1;

    internal static Rect Inset(Rect rectangle, float thickness)
    {
        float inset = MathF.Min(thickness, MathF.Min(rectangle.Width, rectangle.Height) * 0.5f);

        return new Rect(rectangle.X + inset, rectangle.Y + inset, rectangle.Width - (2f * inset), rectangle.Height - (2f * inset));
    }

    internal static void Place(ReadOnlySpan<SDL_Vertex> vertices, Matrix3x2 matrix, Span<SDL_Vertex> placed)
    {
        for (int i = 0; i < vertices.Length; i++)
        {
            SDL_Vertex vertex = vertices[i];
            Point moved = (Point)Vector2.Transform((Vector2)vertex.Position, matrix);

            placed[i] = new SDL_Vertex(moved, vertex.Color, vertex.TextureCoordinates);
        }
    }

    internal static int RingIndices(int segments) => segments * QuadIndices;

    internal static int RingVertices(int segments) => segments * 2;

    internal static Rect TextureCoordinates(RectI region, SizeI image)
        => new((float)region.X / image.Width, (float)region.Y / image.Height, (float)region.Width / image.Width, (float)region.Height / image.Height);

    internal static void WriteDisc(Point center, float radius, int segments, SDL_FColor color, Span<SDL_Vertex> vertices, Span<int> indices, int firstVertex = 0)
    {
        ReadOnlySpan<Vector2> directions = UnitCircle.DirectionsOf(segments);
        vertices[0] = new SDL_Vertex(center, color);

        for (int segment = 0; segment < directions.Length; segment++)
        {
            int next = segment + 1 == directions.Length ? 0 : segment + 1;
            Span<int> triangle = indices[(segment * TriangleIndices)..];

            vertices[segment + 1] = new SDL_Vertex(center + (directions[segment] * radius), color);

            triangle[0] = firstVertex;
            triangle[1] = firstVertex + segment + 1;
            triangle[2] = firstVertex + next + 1;
        }
    }

    internal static void WriteImage(Rect destination, Rect textureCoordinates, SDL_FColor color, Span<SDL_Vertex> vertices, Span<int> indices, int firstVertex = 0)
    {
        vertices[0] = new SDL_Vertex(destination.TopLeft, color, textureCoordinates.TopLeft);
        vertices[1] = new SDL_Vertex(destination.TopRight, color, textureCoordinates.TopRight);
        vertices[2] = new SDL_Vertex(destination.BottomRight, color, textureCoordinates.BottomRight);
        vertices[3] = new SDL_Vertex(destination.BottomLeft, color, textureCoordinates.BottomLeft);

        WriteQuad(indices, firstVertex, firstVertex + 1, firstVertex + 2, firstVertex + 3);
    }

    internal static void WriteLine(Point from, Point to, float thickness, SDL_FColor color, Span<SDL_Vertex> vertices, Span<int> indices, int firstVertex = 0)
    {
        Vector2 along = to - from;
        Vector2 side = Vector2.Normalize(new Vector2(-along.Y, along.X)) * (thickness * 0.5f);

        vertices[0] = new SDL_Vertex(from - side, color);
        vertices[1] = new SDL_Vertex(to - side, color);
        vertices[2] = new SDL_Vertex(to + side, color);
        vertices[3] = new SDL_Vertex(from + side, color);

        WriteQuad(indices, firstVertex, firstVertex + 1, firstVertex + 2, firstVertex + 3);
    }

    internal static void WriteRectangle(Rect rectangle, SDL_FColor color, Span<SDL_Vertex> vertices, Span<int> indices, int firstVertex = 0)
    {
        WriteCorners(rectangle, color, vertices);
        WriteQuad(indices, firstVertex, firstVertex + 1, firstVertex + 2, firstVertex + 3);
    }

    internal static void WriteRectangleOutline(Rect rectangle, float thickness, SDL_FColor color, Span<SDL_Vertex> vertices, Span<int> indices, int firstVertex = 0)
    {
        WriteCorners(rectangle, color, vertices);
        WriteCorners(Inset(rectangle, thickness), color, vertices[QuadVertices..]);

        for (int side = 0; side < QuadVertices; side++)
        {
            int outer = firstVertex + side;
            int nextOuter = firstVertex + ((side + 1) % QuadVertices);

            WriteQuad(indices[(side * QuadIndices)..], outer, nextOuter, nextOuter + QuadVertices, outer + QuadVertices);
        }
    }

    internal static void WriteRing(Point center, float radius, float thickness, int segments, SDL_FColor color, Span<SDL_Vertex> vertices, Span<int> indices, int firstVertex = 0)
    {
        ReadOnlySpan<Vector2> directions = UnitCircle.DirectionsOf(segments);
        float innerRadius = MathF.Max(radius - thickness, 0f);

        for (int segment = 0; segment < directions.Length; segment++)
        {
            Vector2 direction = directions[segment];
            int next = segment + 1 == directions.Length ? 0 : segment + 1;
            int outer = firstVertex + (segment * 2);
            int nextOuter = firstVertex + (next * 2);

            vertices[segment * 2] = new SDL_Vertex(center + (direction * radius), color);
            vertices[(segment * 2) + 1] = new SDL_Vertex(center + (direction * innerRadius), color);

            WriteQuad(indices[(segment * QuadIndices)..], outer, nextOuter, nextOuter + 1, outer + 1);
        }
    }

    private static void WriteCorners(Rect rectangle, SDL_FColor color, Span<SDL_Vertex> vertices)
    {
        vertices[0] = new SDL_Vertex(rectangle.TopLeft, color);
        vertices[1] = new SDL_Vertex(rectangle.TopRight, color);
        vertices[2] = new SDL_Vertex(rectangle.BottomRight, color);
        vertices[3] = new SDL_Vertex(rectangle.BottomLeft, color);
    }

    private static void WriteQuad(Span<int> indices, int first, int second, int third, int fourth)
    {
        indices[0] = first;
        indices[1] = second;
        indices[2] = third;
        indices[3] = first;
        indices[4] = third;
        indices[5] = fourth;
    }
}
