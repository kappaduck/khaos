// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Graphics.Rendering;

internal sealed class TriangleBufferTests
{
    private static readonly SDL_FColor _teal = new(Color.Teal);

    private readonly TriangleBuffer _triangles = new();

    [Test]
    public async Task TransformedShouldBeEmptyAtFirst()
    {
        int count = _triangles.Transformed.Length;

        await count.Should().BeZero();
    }

    [Test]
    public async Task IndicesShouldBeEmptyAtFirst()
    {
        int count = _triangles.Indices.Length;

        await count.Should().BeZero();
    }

    [Test]
    public async Task AddRectangleShouldAddFourVertices()
    {
        _triangles.AddRectangle(new Rect(10f, 20f, 30f, 40f), _teal);
        _triangles.Transform(Matrix3x2.Identity);

        SDL_Vertex[] vertices = _triangles.Transformed.ToArray();

        await vertices.Length.Should().BeEqualTo(4);
        await vertices[0].Position.Should().BeEqualTo(new Point(10f, 20f));
        await vertices[1].Position.Should().BeEqualTo(new Point(40f, 20f));
        await vertices[2].Position.Should().BeEqualTo(new Point(40f, 60f));
        await vertices[3].Position.Should().BeEqualTo(new Point(10f, 60f));
    }

    [Test]
    public async Task AddRectangleShouldAddTwoTriangles()
    {
        _triangles.AddRectangle(new Rect(10f, 20f, 30f, 40f), _teal);

        int[] indices = _triangles.Indices.ToArray();

        await indices.Should().BeEquivalentTo([0, 1, 2, 0, 2, 3], EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task AddRectangleShouldPointTheSecondRectangleAtItsOwnVertices()
    {
        _triangles.AddRectangle(new Rect(10f, 20f, 30f, 40f), _teal);
        _triangles.AddRectangle(new Rect(50f, 60f, 5f, 5f), _teal);

        int[] indices = _triangles.Indices.ToArray();

        await indices[6..].Should().BeEquivalentTo([4, 5, 6, 4, 6, 7], EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task AddRectangleShouldKeepWhatWasAddedBefore()
    {
        _triangles.AddRectangle(new Rect(10f, 20f, 30f, 40f), _teal);
        _triangles.AddRectangle(new Rect(50f, 60f, 5f, 5f), _teal);
        _triangles.Transform(Matrix3x2.Identity);

        SDL_Vertex[] vertices = _triangles.Transformed.ToArray();

        await vertices[0].Position.Should().BeEqualTo(new Point(10f, 20f));
    }

    [Test]
    public async Task AddRectangleOutlineShouldAddEightVerticesAndFourQuads()
    {
        _triangles.AddRectangleOutline(new Rect(10f, 20f, 30f, 40f), 2f, _teal);
        _triangles.Transform(Matrix3x2.Identity);

        await (_triangles.Transformed.Length, _triangles.Indices.Length).Should().BeEqualTo((8, 24));
    }

    [Test]
    public async Task AddDiscShouldAddTheCenterAndOnePointPerSegment()
    {
        _triangles.AddDisc(new Point(50f, 60f), 10f, 16, _teal);
        _triangles.Transform(Matrix3x2.Identity);

        await (_triangles.Transformed.Length, _triangles.Indices.Length).Should().BeEqualTo((17, 48));
    }

    [Test]
    public async Task AddRingShouldAddTwoPointsPerSegment()
    {
        _triangles.AddRing(new Point(50f, 60f), 10f, 3f, 16, _teal);
        _triangles.Transform(Matrix3x2.Identity);

        await (_triangles.Transformed.Length, _triangles.Indices.Length).Should().BeEqualTo((32, 96));
    }

    [Test]
    public async Task AddRingShouldPointAtItsOwnVerticesAfterADisc()
    {
        _triangles.AddDisc(new Point(50f, 60f), 7f, 4, _teal);
        _triangles.AddRing(new Point(50f, 60f), 10f, 3f, 4, _teal);

        await _triangles.Indices.ToArray().Skip(12).Min().Should().BeEqualTo(5);
    }

    [Test]
    public async Task ClearShouldForgetEveryVertex()
    {
        _triangles.AddRectangle(new Rect(10f, 20f, 30f, 40f), _teal);

        _triangles.Clear();

        await (_triangles.Transformed.Length, _triangles.Indices.Length).Should().BeEqualTo((0, 0));
    }

    [Test]
    public async Task ClearShouldLetTheNextShapeStartAtTheFirstVertex()
    {
        _triangles.AddRectangle(new Rect(10f, 20f, 30f, 40f), _teal);
        _triangles.Clear();

        _triangles.AddRectangle(new Rect(50f, 60f, 5f, 5f), _teal);

        int[] indices = _triangles.Indices.ToArray();

        await indices.Should().BeEquivalentTo([0, 1, 2, 0, 2, 3], EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task StretchImageShouldReachEveryVertexAdded()
    {
        _triangles.AddRectangle(new Rect(0f, 0f, 10f, 40f), _teal);
        _triangles.AddRectangle(new Rect(10f, 0f, 10f, 40f), _teal);

        _triangles.StretchImage(new Rect(0f, 0f, 20f, 40f), new Rect(0f, 0f, 1f, 1f));
        _triangles.Transform(Matrix3x2.Identity);

        await _triangles.Transformed[0].TextureCoordinates.Should().BeEqualTo(new Point(0f, 0f));
        await _triangles.Transformed[6].TextureCoordinates.Should().BeEqualTo(new Point(1f, 1f));
    }

    [Test]
    public async Task TransformShouldMoveEveryVertex()
    {
        _triangles.AddRectangle(new Rect(0f, 0f, 30f, 40f), _teal);

        _triangles.Transform(Matrix3x2.CreateTranslation(100f, 200f));

        SDL_Vertex[] vertices = _triangles.Transformed.ToArray();

        await vertices.Length.Should().BeEqualTo(4);
        await vertices[0].Position.Should().BeEqualTo(new Point(100f, 200f));
        await vertices[1].Position.Should().BeEqualTo(new Point(130f, 200f));
        await vertices[2].Position.Should().BeEqualTo(new Point(130f, 240f));
        await vertices[3].Position.Should().BeEqualTo(new Point(100f, 240f));
    }

    [Test]
    public async Task TransformShouldKeepTheColorOfEveryVertex()
    {
        _triangles.AddRectangle(new Rect(0f, 0f, 30f, 40f), _teal);

        _triangles.Transform(Matrix3x2.CreateTranslation(100f, 200f));

        await _triangles.Transformed.ToArray().All(static vertex => (vertex.Color.R, vertex.Color.G, vertex.Color.B, vertex.Color.A) == (_teal.R, _teal.G, _teal.B, _teal.A)).Should().BeTrue();
    }

    [Test]
    public async Task TransformShouldStartAgainFromTheTrianglesAdded()
    {
        _triangles.AddRectangle(new Rect(0f, 0f, 30f, 40f), _teal);
        _triangles.Transform(Matrix3x2.CreateTranslation(100f, 200f));

        _triangles.Transform(Matrix3x2.CreateTranslation(1f, 2f));

        await _triangles.Transformed[0].Position.Should().BeEqualTo(new Point(1f, 2f));
    }

    [Test]
    public async Task AddPolygonShouldPointItsTrianglesAtItsOwnVertices()
    {
        _triangles.AddRectangle(new Rect(10f, 20f, 30f, 40f), _teal);
        _triangles.AddPolygon([new Point(0f, 0f), new Point(10f, 0f), new Point(0f, 10f)], [2, 0, 1], _teal);

        int[] indices = _triangles.Indices.ToArray();

        await indices[6..].Should().BeEquivalentTo([6, 4, 5], EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task AddPolygonOutlineShouldJoinTheTwoPolygonsAllAround()
    {
        _triangles.AddPolygonOutline([new Point(0f, 0f), new Point(30f, 0f), new Point(0f, 30f)], [new Point(5f, 5f), new Point(15f, 5f), new Point(5f, 15f)], _teal);

        int[] indices = _triangles.Indices.ToArray();

        await indices.Should().BeEquivalentTo([0, 2, 3, 0, 3, 1, 2, 4, 5, 2, 5, 3, 4, 0, 1, 4, 1, 5], EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task AddImageShouldAddFourVertices()
    {
        _triangles.AddImage(new Rect(10f, 20f, 30f, 40f), new Rect(0f, 0f, 1f, 1f), _teal);
        _triangles.Transform(Matrix3x2.Identity);

        SDL_Vertex[] vertices = _triangles.Transformed.ToArray();

        await vertices.Length.Should().BeEqualTo(4);
        await vertices[0].Position.Should().BeEqualTo(new Point(10f, 20f));
        await vertices[1].Position.Should().BeEqualTo(new Point(40f, 20f));
        await vertices[2].Position.Should().BeEqualTo(new Point(40f, 60f));
        await vertices[3].Position.Should().BeEqualTo(new Point(10f, 60f));
    }

    [Test]
    public async Task AddImageShouldAddTwoTriangles()
    {
        _triangles.AddImage(new Rect(10f, 20f, 30f, 40f), new Rect(0f, 0f, 1f, 1f), _teal);

        int[] indices = _triangles.Indices.ToArray();

        await indices.Should().BeEquivalentTo([0, 1, 2, 0, 2, 3], EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task TransformShouldKeepTheTextureCoordinatesOfEveryVertex()
    {
        _triangles.AddImage(new Rect(0f, 0f, 30f, 40f), new Rect(0f, 0f, 1f, 1f), _teal);

        _triangles.Transform(Matrix3x2.CreateTranslation(100f, 200f));

        SDL_Vertex[] vertices = _triangles.Transformed.ToArray();

        await vertices.Length.Should().BeEqualTo(4);
        await vertices[0].TextureCoordinates.Should().BeEqualTo(new Point(0f, 0f));
        await vertices[1].TextureCoordinates.Should().BeEqualTo(new Point(1f, 0f));
        await vertices[2].TextureCoordinates.Should().BeEqualTo(new Point(1f, 1f));
        await vertices[3].TextureCoordinates.Should().BeEqualTo(new Point(0f, 1f));
    }
}
