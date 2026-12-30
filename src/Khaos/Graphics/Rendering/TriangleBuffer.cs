// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Graphics.Rendering;

internal sealed class TriangleBuffer
{
    private SDL_Vertex[] _vertices = [];
    private int _vertexCount;
    private int[] _indices = [];
    private int _indexCount;
    private SDL_Vertex[] _transformed = [];

    internal ReadOnlySpan<int> Indices => _indices.AsSpan(0, _indexCount);

    internal ReadOnlySpan<SDL_Vertex> Transformed => _transformed.AsSpan(0, _vertexCount);

    internal void AddDisc(Point center, float radius, int segments, SDL_FColor color)
    {
        Reserve(ShapeGeometry.DiscVertices(segments), ShapeGeometry.DiscIndices(segments));

        ShapeGeometry.WriteDisc(center, radius, segments, color, _vertices.AsSpan(_vertexCount), _indices.AsSpan(_indexCount), _vertexCount);
        Keep(ShapeGeometry.DiscVertices(segments), ShapeGeometry.DiscIndices(segments));
    }

    internal void AddImage(Rect destination, Rect textureCoordinates, SDL_FColor color)
    {
        Reserve(ShapeGeometry.ImageVertices, ShapeGeometry.ImageIndices);

        ShapeGeometry.WriteImage(destination, textureCoordinates, color, _vertices.AsSpan(_vertexCount), _indices.AsSpan(_indexCount), _vertexCount);
        Keep(ShapeGeometry.ImageVertices, ShapeGeometry.ImageIndices);
    }

    internal void AddPolygon(ReadOnlySpan<Point> points, ReadOnlySpan<int> triangles, SDL_FColor color)
    {
        Reserve(points.Length, triangles.Length);

        ShapeGeometry.WritePolygon(points, triangles, color, _vertices.AsSpan(_vertexCount), _indices.AsSpan(_indexCount), _vertexCount);
        Keep(points.Length, triangles.Length);
    }

    internal void AddPolygonOutline(ReadOnlySpan<Point> outer, ReadOnlySpan<Point> inner, SDL_FColor color)
    {
        Reserve(ShapeGeometry.PolygonOutlineVertices(outer.Length), ShapeGeometry.PolygonOutlineIndices(outer.Length));

        ShapeGeometry.WritePolygonOutline(outer, inner, color, _vertices.AsSpan(_vertexCount), _indices.AsSpan(_indexCount), _vertexCount);
        Keep(ShapeGeometry.PolygonOutlineVertices(outer.Length), ShapeGeometry.PolygonOutlineIndices(outer.Length));
    }

    internal void AddRectangle(Rect rectangle, SDL_FColor color)
    {
        Reserve(ShapeGeometry.RectangleVertices, ShapeGeometry.RectangleIndices);

        ShapeGeometry.WriteRectangle(rectangle, color, _vertices.AsSpan(_vertexCount), _indices.AsSpan(_indexCount), _vertexCount);
        Keep(ShapeGeometry.RectangleVertices, ShapeGeometry.RectangleIndices);
    }

    internal void AddRectangleOutline(Rect rectangle, float thickness, SDL_FColor color)
    {
        Reserve(ShapeGeometry.RectangleOutlineVertices, ShapeGeometry.RectangleOutlineIndices);

        ShapeGeometry.WriteRectangleOutline(rectangle, thickness, color, _vertices.AsSpan(_vertexCount), _indices.AsSpan(_indexCount), _vertexCount);
        Keep(ShapeGeometry.RectangleOutlineVertices, ShapeGeometry.RectangleOutlineIndices);
    }

    internal void AddRing(Point center, float radius, float thickness, int segments, SDL_FColor color)
    {
        Reserve(ShapeGeometry.RingVertices(segments), ShapeGeometry.RingIndices(segments));

        ShapeGeometry.WriteRing(center, radius, thickness, segments, color, _vertices.AsSpan(_vertexCount), _indices.AsSpan(_indexCount), _vertexCount);
        Keep(ShapeGeometry.RingVertices(segments), ShapeGeometry.RingIndices(segments));
    }

    internal void Clear()
    {
        _indexCount = 0;
        _vertexCount = 0;
    }

    internal void Reserve(int vertices, int indices)
    {
        Grow(ref _vertices, _vertexCount + vertices);
        Grow(ref _indices, _indexCount + indices);

        static void Grow<T>(ref T[] items, int needed)
        {
            if (items.Length < needed)
                Array.Resize(ref items, Math.Max(needed, items.Length * 2));
        }
    }

    internal void StretchImage(Rect bounds, Rect textureCoordinates)
        => ShapeGeometry.StretchImage(_vertices.AsSpan(0, _vertexCount), bounds, textureCoordinates);

    internal void Transform(Matrix3x2 matrix)
    {
        if (_transformed.Length < _vertexCount)
            _transformed = new SDL_Vertex[_vertices.Length];

        ShapeGeometry.Transform(_vertices.AsSpan(0, _vertexCount), matrix, _transformed);
    }

    private void Keep(int vertices, int indices)
    {
        _vertexCount += vertices;
        _indexCount += indices;
    }
}
