// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Tests.Graphics.Rendering;

internal sealed class VertexTests
{
    [Test]
    public async Task TextureCoordinatesShouldBeTheCornerOfTheImageByDefault()
    {
        Vertex vertex = new(new Point(10f, 20f), Color.Teal);

        await vertex.TextureCoordinates.Should().BeEqualTo(Point.Zero);
    }

    [Test]
    public async Task ConstructorShouldTakeAPlaceInTheImage()
    {
        Vertex vertex = new(new Point(10f, 20f), Color.Teal, new Point(32f, 64f));

        await vertex.Position.Should().BeEqualTo(new Point(10f, 20f));
        await vertex.Color.Should().BeEqualTo(Color.Teal);
        await vertex.TextureCoordinates.Should().BeEqualTo(new Point(32f, 64f));
    }
}
