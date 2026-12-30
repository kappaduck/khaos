// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Allocations.Tests.Graphics.Rendering;

internal sealed class TriangleBufferAllocationTests
{
    private const int Indices = ShapeGeometry.RectangleIndices + ShapeGeometry.RectangleOutlineIndices;
    private const int Vertices = ShapeGeometry.RectangleVertices + ShapeGeometry.RectangleOutlineVertices;

    [Test]
    public async Task AddShouldNotAllocateInWhatReserveMadeRoomFor()
    {
        long reserved = Allocated.By(static () =>
        {
            TriangleBuffer triangles = new();
            triangles.Reserve(Vertices, Indices);
        });

        long filled = Allocated.By(static () =>
        {
            TriangleBuffer triangles = new();
            triangles.Reserve(Vertices, Indices);

            triangles.AddRectangle(new Rect(0f, 0f, 30f, 40f), new SDL_FColor(Color.Teal));
            triangles.AddRectangleOutline(new Rect(0f, 0f, 30f, 40f), 2f, new SDL_FColor(Color.Teal));
        });

        await filled.Should().BeEqualTo(reserved);
    }
}
